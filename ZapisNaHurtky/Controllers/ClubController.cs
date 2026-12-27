using System.Security.Claims;
using AutoMapper;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ZapisNaHurtky.Models;
using ZapisNaHurtky.Models.DTO;
using ZapisNaHurtky.Models.Validation;
using ZapisNaHurtky.Services;

namespace ZapisNaHurtky.Controllers;

[ApiController]
[Route("api/clubs")]
public class ClubController(IClubService service,
    IMapper mapper,
    IValidator<ClubDto> validator,
    IValidator<EnrollmentAddDto> evalidator,
    IEnrollmentService eservice) :  ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetClubs(
        [FromQuery] string? category,
        [FromQuery] DayOfWeek? day,
        [FromQuery] bool onlyFree = false,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        if (page < 1 || pageSize < 1 || pageSize > 100)
            return Problem(detail: "page must be at least 1, pageSize from 1 to 100", statusCode: 400);

        var clubs = await service.GetClubs(category, day, onlyFree, page, pageSize);
        return Ok(mapper.Map<List<ClubResponseDto>>(clubs));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetClub([FromRoute]int id)
    {
        var club = await service.GetClub(id);
        if (club == null) return NotFound();
        var result = mapper.Map<ClubDetailsDto>(club);
        result.FreePlaces = club.Capacity - await eservice.CountEnrollments(id);
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> CreateClub([FromBody] ClubDto clubDto)
    {
        var validationResult = await validator.ValidateAsync(clubDto);
        if (!validationResult.IsValid)
        {
            return ValidationProblem(new ValidationProblemDetails(validationResult.ToDictionary()));
        }
        var club = await service.AddClub(clubDto);
        return CreatedAtAction(nameof(GetClub), new { id = club.Id }, mapper.Map<ClubResponseDto>(club));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateClub([FromRoute] int id, [FromBody] ClubDto clubDto)
    {
        var validationResult = await validator.ValidateAsync(clubDto);
        if (!validationResult.IsValid)
        {
            return ValidationProblem(new ValidationProblemDetails(validationResult.ToDictionary()));
        }
        try
        {
            var club = await service.UpdateClub(clubDto, id);
            if (club == null) return NotFound();
            return Ok(mapper.Map<ClubResponseDto>(club));
        }
        catch (InvalidOperationException ex)
        {
            return Problem(detail: ex.Message, statusCode: StatusCodes.Status409Conflict);
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteClub([FromRoute] int id)
    {
        var result = await service.DeleteClub(id);
        if (result == false) return NotFound();
        return NoContent();
    }

    [Authorize]
    [HttpPost("{id}/enrollments")]
    public async Task<IActionResult> CreateEnrollment([FromRoute] int id, [FromBody] EnrollmentAddDto enrollmentDto)
    {
        var studentName = User.FindFirst("student_name")?.Value;
        if (string.IsNullOrWhiteSpace(studentName)) return Unauthorized();
        var validationResult = await evalidator.ValidateAsync(enrollmentDto);
        if (!validationResult.IsValid)
        {
            return ValidationProblem(new ValidationProblemDetails(validationResult.ToDictionary()));
        }
        try
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var enrollment = await eservice.AddEnrollment(enrollmentDto, id, studentName, userId);
            if (enrollment == null) return NotFound();
            return StatusCode(201, mapper.Map<EnrollmentDtoUI>(enrollment));
        }
        catch (InvalidOperationException ex)
        {
            return Problem(detail: ex.Message, statusCode: StatusCodes.Status409Conflict);
        }
    }

    [HttpGet("{id}/enrollments/")]
    public async Task<IActionResult> GetEnrollments([FromRoute] int id)
    {
        try
        {
            var enrollments = await eservice.GetEnrollments(id);
            if (enrollments == null)
            {
                return NotFound();
            }
            return Ok(enrollments);
        }
        catch (InvalidOperationException)
        {
            return Conflict();
        }
    }
    [HttpGet("popular")]
    public async Task<IActionResult> GetPopularClubs()
    {
        var clubs = await service.GetPopularClubs();
        return Ok(mapper.Map<List<ClubResponseDto>>(clubs));
    }
}