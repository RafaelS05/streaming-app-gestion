using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using streaming_app_Gestion.Statuses.DTO;
using streaming_app_Gestion.Statuses.Service;

namespace streaming_app_Gestion.Statuses.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class StatusesController : ControllerBase // ControllerBase: API REST, sin soporte de vistas MVC
    {
        private readonly IStatusService _statusService;

        public StatusesController(IStatusService statusService)
        {
            _statusService = statusService;
        }

        // GET: api/v1/Statuses
        [HttpGet]
        public async Task<ActionResult<List<StatusResponseDto>>> StatusesList(CancellationToken ct)
        {
            // Una lista vacía también es una respuesta válida, por eso siempre es 200
            return Ok(await _statusService.GetAllStatusesAsync(ct));
        }

        // GET: api/v1/Statuses/5
        [HttpGet("{id}")]
        public async Task<ActionResult<StatusResponseDto>> StatusesID(int id, CancellationToken ct)
        {
            var status = await _statusService.GetStatusByIdAsync(id, ct);

            return status is null ? NotFound() : Ok(status);
        }

        // POST: api/v1/Statuses
        [HttpPost]
        public async Task<ActionResult<StatusResponseDto>> CreateStatus([FromBody] StatusCreateDto statusCreateDto, CancellationToken ct)
        {
            try
            {
                var status = await _statusService.CreateStatusAsync(statusCreateDto, ct);

                return CreatedAtAction(nameof(StatusesID), new { id = status.StatusId }, status);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "Error creating new status" });
            }
        }

        // PUT: api/v1/Statuses/5
        [HttpPut("{id}")]
        public async Task<ActionResult<StatusResponseDto>> UpdateStatus(int id, [FromBody] StatusUpdateDto statusUpdateDto, CancellationToken ct)
        {
            try
            {
                var status = await _statusService.UpdateStatusAsync(id, statusUpdateDto, ct);

                return status is null ? NotFound() : Ok(status);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "Error updating status" });
            }
        }

        // DELETE: api/v1/Statuses/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStatus(int id, CancellationToken ct)
        {
            try
            {
                return await _statusService.DeleteStatusAsync(id, ct) ? NoContent() : NotFound();
            }
            // Las FKs hacia Status usan DeleteBehavior.Restrict: si una categoría o película
            // usa este estado, SQL Server rechaza el borrado.
            catch (DbUpdateException)
            {
                return Conflict(new { message = "The status is in use and cannot be deleted" });
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "Error deleting status" });
            }
        }
    }
}
