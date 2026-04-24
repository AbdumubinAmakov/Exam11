namespace Application.Interfaces.Repositories;

using Domain.Entities;

public interface ILessonRepository
{
    IQueryable<Lesson> GetQueryable();
    Task<Lesson?> GetByIdAsync(Guid id);
    Task AddAsync(Lesson lesson);
    void Update(Lesson lesson);
    void Delete(Lesson lesson);
    Task SaveChangesAsync();
}