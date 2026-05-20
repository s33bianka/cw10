using cw10.DTOs;
using cw10.Services;
using Microsoft.AspNetCore.Mvc;

namespace cw10.Controllers;

[Microsoft.AspNetCore.Components.Route("api/[controller]")]
    [ApiController]
    public class PcsController : ControllerBase
    {
        private readonly IPCService _pcsService;

        public PcsController(IPCService pcsService)
        {
            _pcsService = pcsService;
        }
        
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<PCReturnDto>))]
        public async Task<IActionResult> GetAll()
        {
            var pcs = await _pcsService.GetAllPCsAsync();
            return Ok(pcs);
        }

        [HttpGet("{id}/components")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(PCWithComponentsDto))]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetWithComponents(int id)
        {
            var pcDto = await _pcsService.GetPCWithComponentsAsync(id);
            if (pcDto == null)
            {
                return NotFound($"PC with ID {id} not found."); // 404 Not Found
            }
            return Ok(pcDto);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(PCReturnDto))]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Create([FromBody] CreateUpdateDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState); // 400 Bad Request

            var createdPc = await _pcsService.CreatePCAsync(dto);
            
            return CreatedAtAction(nameof(GetWithComponents), new { id = createdPc.Id }, createdPc);
        }

        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(int id, [FromBody] CreateUpdateDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState); // 400 Bad Request

            var result = await _pcsService.UpdatePCAsync(id, dto);
            if (!result)
            {
                return NotFound($"PC with ID {id} not found."); // 404 Not Found
            }

            return Ok();
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _pcsService.DeletePCAsync(id);
            if (!result)
            {
                return NotFound($"PC with ID {id} not found."); // 404 Not Found
            }

            return NoContent(); // 204 No Content
        }
    }