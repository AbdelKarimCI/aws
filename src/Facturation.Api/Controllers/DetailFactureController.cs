using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Facturation.Api.Models;
using Facturation.Data;
using Facturation.Domain;
using Facturation.Infrastructure.Audit;
using Facturation.Infrastructure.Messaging;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Facturation.Api.Controllers
{
    [Authorize]
    [Route("api/factures/{factureNumero}/details")]
    public class DetailFactureController : Controller
    {
        private readonly DetailFactureRepository _repository;
        private readonly IQueueDispatcher _queueDispatcher;
        private readonly IEventPublisher _eventPublisher;
        private readonly IAuditWriter _auditWriter;

        public DetailFactureController(DetailFactureRepository repository, IQueueDispatcher queueDispatcher, IEventPublisher eventPublisher, IAuditWriter auditWriter)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            _queueDispatcher = queueDispatcher ?? throw new ArgumentNullException(nameof(queueDispatcher));
            _eventPublisher = eventPublisher ?? throw new ArgumentNullException(nameof(eventPublisher));
            _auditWriter = auditWriter ?? throw new ArgumentNullException(nameof(auditWriter));
        }

        [HttpGet]
        [ResponseCache(CacheProfileName = "Default30")]
        public IActionResult Get(string factureNumero)
        {
            if (string.IsNullOrEmpty(factureNumero))
            {
                return BadRequest("Numero de facture requis.");
            }

            IList<DetailFacture> details = _repository.GetByFacture(factureNumero);
            IEnumerable<DetailFactureDto> dtos = details.Select(DtoMapper.ToDto);
            return Ok(dtos);
        }

        [HttpGet("{reference}")]
        [ResponseCache(CacheProfileName = "Default30")]
        public IActionResult Get(string factureNumero, string reference)
        {
            if (string.IsNullOrEmpty(factureNumero))
            {
                return BadRequest("Numero de facture requis.");
            }

            if (string.IsNullOrEmpty(reference))
            {
                return BadRequest("Reference du produit requise.");
            }

            DetailFacture detail = _repository.GetByFacture(factureNumero)
                .FirstOrDefault(d => string.Equals(d.Produit.Reference, reference, StringComparison.OrdinalIgnoreCase));

            if (detail == null)
            {
                return NotFound();
            }

            return Ok(DtoMapper.ToDto(detail));
        }

        [HttpPost]
        public async Task<IActionResult> Post(string factureNumero, [FromBody] DetailFactureDto dto)
        {
            if (string.IsNullOrEmpty(factureNumero))
            {
                return BadRequest("Numero de facture requis.");
            }

            if (dto == null)
            {
                return BadRequest("Detail requis.");
            }

            try
            {
                DetailFacture detail = DtoMapper.ToDomain(dto);
                _repository.AddDetail(factureNumero, detail);

                await PublishDetailEventAsync("InvoiceDetailCreated", factureNumero, detail);
                await QueueDetailCommandAsync("recalculate-total", factureNumero);

                DetailFactureDto created = DtoMapper.ToDto(detail);
                return CreatedAtAction(nameof(Get), new { factureNumero, reference = created.Produit.Reference }, created);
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

        [HttpPut("{reference}")]
        public async Task<IActionResult> Put(string factureNumero, string reference, [FromBody] DetailFactureDto dto)
        {
            if (string.IsNullOrEmpty(factureNumero))
            {
                return BadRequest("Numero de facture requis.");
            }

            if (dto == null)
            {
                return BadRequest("Detail requis.");
            }

            if (!string.IsNullOrEmpty(reference) && dto.Produit != null && !string.Equals(dto.Produit.Reference, reference, StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest("La reference de l'URL ne correspond pas au corps de la requete.");
            }

            if (dto.Produit == null || string.IsNullOrEmpty(dto.Produit.Reference))
            {
                return BadRequest("Reference du produit requise.");
            }

            try
            {
                DetailFacture detail = DtoMapper.ToDomain(dto);
                _repository.UpdateDetail(factureNumero, detail);
                await PublishDetailEventAsync("InvoiceDetailUpdated", factureNumero, detail);
                await QueueDetailCommandAsync("recalculate-total", factureNumero);
                return Ok(DtoMapper.ToDto(detail));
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

        [HttpDelete("{reference}")]
        public async Task<IActionResult> Delete(string factureNumero, string reference)
        {
            if (string.IsNullOrEmpty(factureNumero))
            {
                return BadRequest("Numero de facture requis.");
            }

            if (string.IsNullOrEmpty(reference))
            {
                return BadRequest("Reference du produit requise.");
            }

            _repository.DeleteDetail(factureNumero, reference);
            await PublishDetailEventAsync("InvoiceDetailDeleted", factureNumero, new DetailFacture(new Produit(reference, string.Empty, 0), 0, 0));
            await QueueDetailCommandAsync("recalculate-total", factureNumero);
            return NoContent();
        }

        private async Task PublishDetailEventAsync(string eventName, string factureNumero, DetailFacture detail)
        {
            var envelope = new
            {
                type = eventName,
                factureNumero,
                produitReference = detail.Produit.Reference,
                detail.Produit.Designation,
                detail.Quantite,
                detail.PrixUnitaire,
                detail.TotalLigne
            };

            string payload = JsonConvert.SerializeObject(envelope);
            await _eventPublisher.PublishAsync(eventName, payload).ConfigureAwait(false);
            await _auditWriter.WriteAsync("facture-details", envelope).ConfigureAwait(false);
        }

        private Task QueueDetailCommandAsync(string command, string factureNumero)
        {
            string message = JsonConvert.SerializeObject(new
            {
                type = command,
                factureNumero
            });

            return _queueDispatcher.EnqueueAsync(message);
        }
    }
}
