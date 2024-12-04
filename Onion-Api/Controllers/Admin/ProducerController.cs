using Microsoft.AspNetCore.Mvc;
using Service.Helpers.DTOs.Producer;
using Service.Services.Interfaces;

namespace Onion_Api.Controllers.Admin
{
    public class ProducerController : BaseController
    {
        private readonly IProducerService _producerService;

        public ProducerController(IProducerService producerService)
        {
            _producerService = producerService;
        }

        [ProducesResponseType(typeof(ProducerDto), StatusCodes.Status200OK)]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _producerService.GetAllAsync());
        }

        [ProducesResponseType(typeof(ProducerDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProducerDto), StatusCodes.Status404NotFound)]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            return Ok(await _producerService.GetByIdAsync(id));
        }

        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost]
        public async Task<IActionResult> Create(ProducerCreateDto request)
        {
            await _producerService.CreateAsync(request);
            return CreatedAtAction(nameof(Create), "Successfully Created");
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [HttpPut("{id}")]
        public async Task<IActionResult> Edit([FromRoute] int id, ProducerEditDto request)
        {
            await _producerService.EditAsync(id, request);
            return Ok("Successfully Edited Data");
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            await _producerService.DeleteAsync(id);
            return Ok("Successfully Deleted Data");
        }
    }
}
