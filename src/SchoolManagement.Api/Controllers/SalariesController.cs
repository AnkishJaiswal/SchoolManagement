using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolManagement.Application.Abstractions;
using SchoolManagement.Application.Common;
using SchoolManagement.Application.DTOs.Salaries;

namespace SchoolManagement.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
public class SalariesController : ControllerBase
{
    private readonly ISalaryService _salaryService;

    public SalariesController(ISalaryService salaryService)
    {
        _salaryService = salaryService;
    }

    [HttpGet]
    [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.Teacher}")]
    [ProducesResponseType(typeof(IReadOnlyList<SalaryDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<SalaryDto>>> GetAll(CancellationToken cancellationToken)
    {
        return Ok(await _salaryService.GetAllAsync(cancellationToken));
    }

    [HttpGet("teacher/{teacherId:int}")]
    [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.Teacher}")]
    [ProducesResponseType(typeof(IReadOnlyList<SalaryDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<SalaryDto>>> GetByTeacher(int teacherId, CancellationToken cancellationToken)
    {
        return Ok(await _salaryService.GetByTeacherAsync(teacherId, cancellationToken));
    }

    [HttpGet("{id:int}")]
    [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.Teacher}")]
    [ProducesResponseType(typeof(SalaryDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<SalaryDto>> GetById(int id, CancellationToken cancellationToken)
    {
        return Ok(await _salaryService.GetByIdAsync(id, cancellationToken));
    }

    [HttpPost]
    [Authorize(Roles = AppRoles.Admin)]
    [ProducesResponseType(typeof(SalaryDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<SalaryDto>> Create([FromBody] CreateSalaryRequest request, CancellationToken cancellationToken)
    {
        var created = await _salaryService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = AppRoles.Admin)]
    [ProducesResponseType(typeof(SalaryDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<SalaryDto>> Update(int id, [FromBody] UpdateSalaryRequest request, CancellationToken cancellationToken)
    {
        return Ok(await _salaryService.UpdateAsync(id, request, cancellationToken));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = AppRoles.Admin)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await _salaryService.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
