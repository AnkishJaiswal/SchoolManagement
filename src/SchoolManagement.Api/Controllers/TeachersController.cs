using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolManagement.Application.Abstractions;
using SchoolManagement.Application.Common;
using SchoolManagement.Application.DTOs.Teachers;

namespace SchoolManagement.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
public class TeachersController : ControllerBase
{
    private readonly ITeacherService _teacherService;

    public TeachersController(ITeacherService teacherService)
    {
        _teacherService = teacherService;
    }

    [HttpGet]
    [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.Teacher}")]
    [ProducesResponseType(typeof(IReadOnlyList<TeacherDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<TeacherDto>>> GetAll(CancellationToken cancellationToken)
    {
        return Ok(await _teacherService.GetAllAsync(cancellationToken));
    }

    [HttpGet("{id:int}")]
    [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.Teacher}")]
    [ProducesResponseType(typeof(TeacherDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<TeacherDto>> GetById(int id, CancellationToken cancellationToken)
    {
        return Ok(await _teacherService.GetByIdAsync(id, cancellationToken));
    }

    [HttpPost]
    [Authorize(Roles = AppRoles.Admin)]
    [ProducesResponseType(typeof(TeacherDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<TeacherDto>> Create([FromBody] CreateTeacherRequest request, CancellationToken cancellationToken)
    {
        var created = await _teacherService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = AppRoles.Admin)]
    [ProducesResponseType(typeof(TeacherDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<TeacherDto>> Update(int id, [FromBody] UpdateTeacherRequest request, CancellationToken cancellationToken)
    {
        return Ok(await _teacherService.UpdateAsync(id, request, cancellationToken));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = AppRoles.Admin)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await _teacherService.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
