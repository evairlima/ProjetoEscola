namespace EscolaAPI.Models;

public class Student
{
    public int Id { get; set; }
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string Email { get; set; } = null!;

    public List<Tuition> Tuitions { get; set; } = new();
    public List<Grade> Grades { get; set; } = new();
}
