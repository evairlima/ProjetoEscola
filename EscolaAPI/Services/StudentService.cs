using AutoMapper;
using EscolaAPI.DTOs;
using EscolaAPI.Models;
using EscolaAPI.Repositories;

namespace EscolaAPI.Services;

public class StudentService : IStudentService
{
    private readonly IGenericRepository<Student> _repo;
    private readonly IMapper _mapper;

    public StudentService(IGenericRepository<Student> repo, IMapper mapper)
    {
        _repo = repo;
        _mapper = mapper;
    }

    public async Task<StudentReadDto> CreateAsync(StudentCreateDto dto)
    {
        var entity = _mapper.Map<Student>(dto);
        await _repo.AddAsync(entity);
        await _repo.SaveChangesAsync();
        return _mapper.Map<StudentReadDto>(entity);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var existing = await _repo.GetByIdAsync(id);
        if (existing == null) return false;
        _repo.Remove(existing);
        await _repo.SaveChangesAsync();
        return true;
    }

    public async Task<List<StudentReadDto>> GetAllAsync()
    {
        var list = await _repo.GetAllAsync();
        return _mapper.Map<List<StudentReadDto>>(list);
    }

    public async Task<StudentReadDto?> GetByIdAsync(int id)
    {
        var entity = await _repo.GetByIdAsync(id);
        if (entity == null) return null;
        return _mapper.Map<StudentReadDto>(entity);
    }

    public async Task<bool> UpdateAsync(int id, StudentCreateDto dto)
    {
        var existing = await _repo.GetByIdAsync(id);
        if (existing == null) return false;
        _mapper.Map(dto, existing);
        _repo.Update(existing);
        await _repo.SaveChangesAsync();
        return true;
    }
}
