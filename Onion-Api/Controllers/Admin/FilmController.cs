using Microsoft.AspNetCore.Mvc;
using Service.Helpers.DTOs.Actor;
using Service.Helpers.DTOs.Film;
using Service.Services.Interfaces;

namespace Onion_Api.Controllers.Admin
{
    public class FilmController : BaseController
    {
        private readonly IFilmService _service;

        public FilmController(IFilmService filmService)
        {
            _service = filmService;
        }

        [ProducesResponseType(typeof(FilmDto), StatusCodes.Status200OK)]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _service.GetAllAsync());
        }
        [ProducesResponseType(typeof(FilmDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(FilmDto), StatusCodes.Status404NotFound)]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            return Ok(await _service.GetByIdAsync(id));
        }
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpPost]
        public async Task<IActionResult> Create(FilmCreateDto request)
        {
            await _service.CreateAsync(request);
            return CreatedAtAction(nameof(Create), "Successfully Created");
        }
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [HttpPut("{id}")]
        public async Task<IActionResult> Edit([FromRoute] int id, FilmEditDto request)
        {
            await _service.EditAsync(id, request);
            return Ok("Successfully Edited Data");
        }
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            await _service.DeleteAsync(id);
            return Ok("Successfully Deleted Data");
        }
    }
}
