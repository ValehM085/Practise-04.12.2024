using Microsoft.AspNetCore.Mvc;
using Service.Helpers.DTOs.Actor;
using Service.Services.Interfaces;

namespace Onion_Api.Controllers.Admin
{
    public class ActorController : BaseController
    {
        private readonly IActorService _actorService;

        public ActorController(IActorService actorService)
        {
            _actorService = actorService;
        }

        [ProducesResponseType(typeof(ActorDto),StatusCodes.Status200OK)]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _actorService.GetAllAsync());
        }
        [ProducesResponseType(typeof(ActorDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ActorDto), StatusCodes.Status404NotFound)]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById([FromRoute]int id)
        {
            return Ok(await _actorService.GetByIdAsync(id));
        }
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpPost]
        public async Task<IActionResult> Create(ActorCreateDto request)
        {
            await _actorService.CreateAsync(request);
            return CreatedAtAction(nameof(Create), "Successfully Created");
        }
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [HttpPut("{id}")]
        public async Task<IActionResult> Edit([FromRoute]int id,ActorEditDto request)
        {
            await _actorService.EditAsync(id, request);
            return Ok("Successfully Edited Data");
        }
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete([FromRoute]int id)
        {
            await _actorService.DeleteAsync(id);
            return Ok("Successfully Deleted Data");
        }

    }
}
