using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolManagement.Application.Abstractions;
using SchoolManagement.Application.Common;
using SchoolManagement.Application.DTOs.Attendance;

namespace SchoolManagement.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize(Roles = $"{AppRoles.Admin},{AppRoles.Teacher}")]
public class AttendanceController : ControllerBase
{
    private readonly IAttendanceService _attendanceService;

    public AttendanceController(IAttendanceService attendanceService)
    {
        _attendanceService = attendanceService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<AttendanceDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<AttendanceDto>>> GetAll(CancellationToken cancellationToken)
    {
        return Ok(await _attendanceService.GetAllAsync(cancellationToken));
    }

    [HttpGet("student/{studentId:int}")]
    [ProducesResponseType(typeof(IReadOnlyList<AttendanceDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<AttendanceDto>>> GetByStudent(int studentId, CancellationToken cancellationToken)
    {
        return Ok(await _attendanceService.GetByStudentAsync(studentId, cancellationToken));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(AttendanceDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<AttendanceDto>> GetById(int id, CancellationToken cancellationToken)
    {
        return Ok(await _attendanceService.GetByIdAsync(id, cancellationToken));
    }

    [HttpPost]
    [ProducesResponseType(typeof(AttendanceDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<AttendanceDto>> Create([FromBody] CreateAttendanceRequest request, CancellationToken cancellationToken)
    {
        var created = await _attendanceService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(AttendanceDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<AttendanceDto>> Update(int id, [FromBody] UpdateAttendanceRequest request, CancellationToken cancellationToken)
    {
        return Ok(await _attendanceService.UpdateAsync(id, request, cancellationToken));
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await _attendanceService.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
