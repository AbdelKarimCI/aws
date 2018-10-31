using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Facturation.Api.Models;
using Facturation.Data;
using Facturation.Domain;
using Facturation.Infrastructure.Audit;
using Facturation.Infrastructure.Messaging;
using Facturation.Infrastructure.Search;
using Facturation.Infrastructure.Storage;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Facturation.Api.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    public class FacturesController : Controller
    {
        private readonly FactureRepository _repository;
        private readonly ISearchIndexer _searchIndexer;
        private readonly IEventPublisher _eventPublisher;
        private readonly IQueueDispatcher _queueDispatcher;
        private readonly IAttachmentStorage _attachmentStorage;
        private readonly IAuditWriter _auditWriter;

        public FacturesController(
            FactureRepository repository,
            ISearchIndexer searchIndexer,
            IEventPublisher eventPublisher,
            IQueueDispatcher queueDispatcher,
            IAttachmentStorage attachmentStorage,
            IAuditWriter auditWriter)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            _searchIndexer = searchIndexer ?? throw new ArgumentNullException(nameof(searchIndexer));
            _eventPublisher = eventPublisher ?? throw new ArgumentNullException(nameof(eventPublisher));
            _queueDispatcher = queueDispatcher ?? throw new ArgumentNullException(nameof(queueDispatcher));
            _attachmentStorage = attachmentStorage ?? throw new ArgumentNullException(nameof(attachmentStorage));
            _auditWriter = auditWriter ?? throw new ArgumentNullException(nameof(auditWriter));
        }

        [HttpGet]
        [ResponseCache(CacheProfileName = "Default30")]
        public IActionResult Get()
        {
            IList<Facture> factures = _repository.GetAll();
            IEnumerable<FactureDto> dtos = factures.Select(DtoMapper.ToDto);
            return Ok(dtos);
        }

        [HttpGet("{numero}")]
        [ResponseCache(CacheProfileName = "Default30")]
        public IActionResult Get(string numero)
        {
            if (string.IsNullOrEmpty(numero))
            {
                return BadRequest("Numero requis.");
            }

            Facture facture = _repository.GetByNumero(numero);
            if (facture == null)
            {
                return NotFound();
            }

            return Ok(DtoMapper.ToDto(facture));
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] FactureDto dto)
        {
            if (dto == null)
            {
                return BadRequest("Facture requise.");
            }

            try
            {
                Facture facture = DtoMapper.ToDomain(dto);
                _repository.Create(facture);
                await FanOutFactureAsync("InvoiceCreated", facture);
                FactureDto created = DtoMapper.ToDto(facture);
                return CreatedAtAction(nameof(Get), new { numero = created.Numero }, created);
            }
            catch (ArgumentNullException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (ArgumentOutOfRangeException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{numero}")]
        public async Task<IActionResult> Put(string numero, [FromBody] FactureDto dto)
        {
            if (dto == null)
            {
                return BadRequest("Facture requise.");
            }

            if (!string.IsNullOrEmpty(dto.Numero) && !string.Equals(dto.Numero, numero, StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest("Le numero de l'URL ne correspond pas au corps de la requete.");
            }

            dto.Numero = string.IsNullOrEmpty(numero) ? dto.Numero : numero;
            if (string.IsNullOrEmpty(dto.Numero))
            {
                return BadRequest("Numero requis.");
            }

            try
            {
                Facture facture = DtoMapper.ToDomain(dto);
                _repository.Update(facture);
                await FanOutFactureAsync("InvoiceUpdated", facture);
                return Ok(DtoMapper.ToDto(facture));
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(ex.Message);
            }
            catch (ArgumentNullException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (ArgumentOutOfRangeException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{numero}")]
        public async Task<IActionResult> Delete(string numero)
        {
            if (string.IsNullOrEmpty(numero))
            {
                return BadRequest("Numero requis.");
            }

            _repository.Delete(numero);
            await _searchIndexer.DeleteFactureAsync(numero);
            await PublishEventAsync("InvoiceDeleted", new { numero });
            await _queueDispatcher.EnqueueAsync(JsonConvert.SerializeObject(new
            {
                type = "facture-deleted",
                factureNumero = numero
            }));
            await _auditWriter.WriteAsync("factures", new { type = "InvoiceDeleted", numero }).ConfigureAwait(false);

            return NoContent();
        }

        [HttpPost("{numero}/attachments")]
        public async Task<IActionResult> UploadAttachment(string numero, IFormFile fichier)
        {
            if (string.IsNullOrEmpty(numero))
            {
                return BadRequest("Numero requis.");
            }

            if (fichier == null || fichier.Length == 0)
            {
                return BadRequest("Fichier requis.");
            }

            try
            {
                using (Stream stream = fichier.OpenReadStream())
                {
                    string uri = await _attachmentStorage.UploadAsync(numero, fichier.FileName, stream);
                    await _queueDispatcher.EnqueueAsync(JsonConvert.SerializeObject(new
                    {
                        type = "invoice-attachment-uploaded",
                        factureNumero = numero,
                        fichier.FileName,
                        uri
                    }));

                    await _auditWriter.WriteAsync("factures-attachments", new
                    {
                        factureNumero = numero,
                        fichier = fichier.FileName,
                        uri
                    }).ConfigureAwait(false);

                    return Accepted(new { uri });
                }
            }
            catch (NotSupportedException)
            {
                return StatusCode(StatusCodes.Status501NotImplemented, "Stockage Amazon S3 non configure.");
            }
            catch (Exception)
            {
                return NotFound();
            }
        }

        [HttpGet("{numero}/attachments/{fichier}")]
        public async Task<IActionResult> DownloadAttachment(string numero, string fichier)
        {
            if (string.IsNullOrEmpty(numero) || string.IsNullOrEmpty(fichier))
            {
                return BadRequest("Numero et nom de fichier requis.");
            }

            try
            {
                Stream content = await _attachmentStorage.DownloadAsync(numero, fichier);
                return File(content, "application/octet-stream", fichier);
            }
            catch (NotSupportedException)
            {
                return StatusCode(StatusCodes.Status501NotImplemented, "Stockage Amazon S3 non configure.");
            }
        }

        private async Task FanOutFactureAsync(string eventName, Facture facture)
        {
            Task indexTask = _searchIndexer.IndexFactureAsync(facture);
            Task publishTask = PublishEventAsync(eventName, new
            {
                type = eventName,
                facture.Numero,
                facture.DateEmission,
                client = facture.Client.Identifiant,
                total = facture.TotalHT
            });
            Task queueTask = _queueDispatcher.EnqueueAsync(JsonConvert.SerializeObject(new
            {
                type = "facture-changed",
                eventName,
                factureNumero = facture.Numero
            }));

            await Task.WhenAll(indexTask, publishTask, queueTask);
        }

        private async Task PublishEventAsync(string eventName, object payload)
        {
            string json = JsonConvert.SerializeObject(payload);
            await _eventPublisher.PublishAsync(eventName, json).ConfigureAwait(false);
            await _auditWriter.WriteAsync("factures", payload).ConfigureAwait(false);
        }
    }
}
