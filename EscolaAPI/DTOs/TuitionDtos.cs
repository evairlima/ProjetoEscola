namespace EscolaAPI.DTOs;

public class TuitionCreateDto
{
    public int StudentId { get; set; }
    public DateTime DueDate { get; set; }
    public decimal Amount { get; set; }
}

public class TuitionReadDto
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public DateTime DueDate { get; set; }
    public decimal Amount { get; set; }
    public bool Paid { get; set; }
}
