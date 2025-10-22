namespace EscolaAPI.Models;

public class Subject
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public List<Grade> Grades { get; set; } = new();
}
