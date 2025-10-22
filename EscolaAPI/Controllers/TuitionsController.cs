using Microsoft.AspNetCore.Mvc;
using EscolaAPI.Data;
using EscolaAPI.DTOs;
using EscolaAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace EscolaAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TuitionsController : ControllerBase
{
    private readonly AppDbContext _db;
    public TuitionsController(AppDbContext db) => _db = db;

    [HttpGet("student/{studentId}")]
    public async Task<IActionResult> GetByStudent(int studentId)
    {
        var t = await _db.Tuitions.Where(x => x.StudentId == studentId).ToListAsync();
        return Ok(t);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] TuitionCreateDto dto)
    {
        var student = await _db.Students.FindAsync(dto.StudentId);
        if (student == null) return BadRequest("Aluno não encontrado");
        var t = new Tuition { StudentId = dto.StudentId, DueDate = dto.DueDate, Amount = dto.Amount, Paid = false };
        await _db.Tuitions.AddAsync(t);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetByStudent), new { studentId = dto.StudentId }, t);
    }

    [HttpPut("pay/{id}")]
    public async Task<IActionResult> Pay(int id)
    {
        var t = await _db.Tuitions.FindAsync(id);
        if (t == null) return NotFound();
        t.Paid = true;
        _db.Tuitions.Update(t);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
