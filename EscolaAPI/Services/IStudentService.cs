using EscolaAPI.DTOs;

namespace EscolaAPI.Services;

public interface IStudentService
{
    Task<List<StudentReadDto>> GetAllAsync();
    Task<StudentReadDto?> GetByIdAsync(int id);
    Task<StudentReadDto> CreateAsync(StudentCreateDto dto);
    Task<bool> UpdateAsync(int id, StudentCreateDto dto);
    Task<bool> DeleteAsync(int id);
}
