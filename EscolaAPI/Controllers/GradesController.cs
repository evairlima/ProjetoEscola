using Microsoft.AspNetCore.Mvc;
using EscolaAPI.Data;
using EscolaAPI.DTOs;
using Microsoft.EntityFrameworkCore;

namespace EscolaAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GradesController : ControllerBase
{
    private readonly AppDbContext _db;
    public GradesController(AppDbContext db) => _db = db;

    [HttpGet("student/{studentId}")]
    public async Task<IActionResult> GetByStudent(int studentId)
    {
        var grades = await _db.Grades.Include(g => g.Subject).Where(g => g.StudentId == studentId).ToListAsync();
        return Ok(grades.Select(g => new { g.Id, g.SubjectId, SubjectName = g.Subject?.Name, g.Score }));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] GradeCreateDto dto)
    {
        var student = await _db.Students.FindAsync(dto.StudentId);
        var subject = await _db.Subjects.FindAsync(dto.SubjectId);
        if (student == null || subject == null) return BadRequest("Aluno ou disciplina inválida");
        var g = new EscolaAPI.Models.Grade { StudentId = dto.StudentId, SubjectId = dto.SubjectId, Score = dto.Score };
        await _db.Grades.AddAsync(g);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetByStudent), new { studentId = dto.StudentId }, g);
    }
}
