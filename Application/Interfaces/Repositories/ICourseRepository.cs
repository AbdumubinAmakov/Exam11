using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface ICourseRepository
{
    IQueryable<Course> GetQueryable();
    Task<Course?> GetByIdAsync(Guid id);
    Task<Course?> GetByIdWithDetailsAsync(Guid id);
    Task<bool> CategoryExistsAsync(Guid categoryId);
    Task AddAsync(Course course);
    void Update(Course course);
    void Delete(Course course);
    Task SaveChangesAsync();
}