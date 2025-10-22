namespace EscolaAPI.DTOs;

public class GradeCreateDto
{
    public int StudentId { get; set; }
    public int SubjectId { get; set; }
    public decimal Score { get; set; }
}

public class GradeReadDto
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public int SubjectId { get; set; }
    public decimal Score { get; set; }
}
