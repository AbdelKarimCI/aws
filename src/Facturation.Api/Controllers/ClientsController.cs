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
    [Route("api/[controller]")]
    public class ClientsController : Controller
    {
        private readonly ClientRepository _repository;
        private readonly IEventPublisher _eventPublisher;
        private readonly IAuditWriter _auditWriter;

        public ClientsController(ClientRepository repository, IEventPublisher eventPublisher, IAuditWriter auditWriter)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            _eventPublisher = eventPublisher ?? throw new ArgumentNullException(nameof(eventPublisher));
            _auditWriter = auditWriter ?? throw new ArgumentNullException(nameof(auditWriter));
        }

        [HttpGet]
        [ResponseCache(CacheProfileName = "Default30")]
        public IActionResult Get()
        {
            IList<Client> clients = _repository.GetAll();
            IEnumerable<ClientDto> dtos = clients.Select(DtoMapper.ToDto);
            return Ok(dtos);
        }

        [HttpGet("{id}")]
        [ResponseCache(CacheProfileName = "Default30")]
        public IActionResult Get(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return BadRequest("Identifiant requis.");
            }

            Client client = _repository.GetByIdentifiant(id);
            if (client == null)
            {
                return NotFound();
            }

            return Ok(DtoMapper.ToDto(client));
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] ClientDto dto)
        {
            if (dto == null)
            {
                return BadRequest("Client requis.");
            }

            try
            {
                Client client = DtoMapper.ToDomain(dto);
                _repository.Create(client);
                await PublishEventAsync("ClientCreated", client);
                ClientDto created = DtoMapper.ToDto(client);
                return CreatedAtAction(nameof(Get), new { id = created.Identifiant }, created);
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

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(string id, [FromBody] ClientDto dto)
        {
            if (dto == null)
            {
                return BadRequest("Client requis.");
            }

            if (!string.IsNullOrEmpty(dto.Identifiant) && !string.Equals(dto.Identifiant, id, StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest("L'identifiant de l'URL ne correspond pas au corps de la requete.");
            }

            dto.Identifiant = string.IsNullOrEmpty(id) ? dto.Identifiant : id;
            if (string.IsNullOrEmpty(dto.Identifiant))
            {
                return BadRequest("Identifiant requis.");
            }

            try
            {
                Client client = DtoMapper.ToDomain(dto);
                _repository.Update(client);
                await PublishEventAsync("ClientUpdated", client);
                return Ok(DtoMapper.ToDto(client));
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

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return BadRequest("Identifiant requis.");
            }

            _repository.Delete(id);
            await PublishEventAsync("ClientDeleted", new Client(id, string.Empty, string.Empty));
            return NoContent();
        }

        private async Task PublishEventAsync(string eventName, Client client)
        {
            var envelope = new
            {
                type = eventName,
                client.Identifiant,
                client.Nom,
                client.Email
            };

            string payload = JsonConvert.SerializeObject(envelope);
            await _eventPublisher.PublishAsync(eventName, payload).ConfigureAwait(false);
            await _auditWriter.WriteAsync("clients", envelope).ConfigureAwait(false);
        }
    }
}
