using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ZapisNaHurtky.Services;

namespace ZapisNaHurtky.Controllers;

[ApiController]
[Authorize]
[Route("api/enrollments")]
public class EnrollmentController(IEnrollmentService service) : ControllerBase
{
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId == null) return Unauthorized();

        var result = await service.DeleteEnrollment(id, userId);
        if (result == null) return NotFound();
        if (result == false) return Forbid();
        return NoContent();
    }
}