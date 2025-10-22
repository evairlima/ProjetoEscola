using EscolaAPI.Models;

namespace EscolaAPI.Data;

public static class DataSeeder
{
    public static void Seed(AppDbContext db)
    {
        db.Database.EnsureCreated();

        if (!db.Subjects.Any())
        {
            var subjects = new[] {
                new Subject { Name = "Matemática" },
                new Subject { Name = "Português" },
                new Subject { Name = "História" },
                new Subject { Name = "Ciências" },
                new Subject { Name = "Inglês" }
            };
            db.Subjects.AddRange(subjects);
            db.SaveChanges();
        }

        if (!db.Students.Any())
        {
            var students = new[] {
                new Student { FirstName = "Lucas", LastName = "Almeida", Email = "lucas.almeida@example.com" },
                new Student { FirstName = "Mariana", LastName = "Souza", Email = "mariana.souza@example.com" },
                new Student { FirstName = "Pedro", LastName = "Gomes", Email = "pedro.gomes@example.com" },
                new Student { FirstName = "Ana", LastName = "Lima", Email = "ana.lima@example.com" },
                new Student { FirstName = "Rafael", LastName = "Ferreira", Email = "rafael.ferreira@example.com" }
            };
            db.Students.AddRange(students);
            db.SaveChanges();

            // mensalidades (tuitions)
            var tuitions = new[] {
                new Tuition { StudentId = students[0].Id, DueDate = DateTime.UtcNow.AddMonths(-1), Amount = 500m, Paid = true },
                new Tuition { StudentId = students[0].Id, DueDate = DateTime.UtcNow, Amount = 500m, Paid = false },
                new Tuition { StudentId = students[1].Id, DueDate = DateTime.UtcNow, Amount = 450m, Paid = true },
                new Tuition { StudentId = students[2].Id, DueDate = DateTime.UtcNow, Amount = 480m, Paid = false }
            };
            db.Tuitions.AddRange(tuitions);
            db.SaveChanges();

            // notas
            var subjectIds = db.Subjects.Select(s => s.Id).ToList();
            var grades = new List<Grade>();
            var rnd = new Random();
            foreach (var st in db.Students)
            {
                foreach (var subjId in subjectIds)
                {
                    grades.Add(new Grade { StudentId = st.Id, SubjectId = subjId, Score = Math.Round((decimal)(rnd.NextDouble() * 4.0 + 6.0), 2) });
                }
            }
            db.Grades.AddRange(grades);
            db.SaveChanges();
        }
    }
}
