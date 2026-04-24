using Application.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class CourseRepository(AppDbContext context) : ICourseRepository
{
    public IQueryable<Course> GetQueryable()
    {
        return context.Courses
            .Include(c => c.Category)
            .Include(c => c.Instructor)
            .Include(c => c.Lessons)
            .Include(c => c.Enrollments)
                .ThenInclude(e => e.Student)
            .Include(c => c.Reviews)
            .AsQueryable();
    }

    public async Task<Course?> GetByIdAsync(Guid id)
    {
        return await context.Courses
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<Course?> GetByIdWithDetailsAsync(Guid id)
    {
        return await context.Courses
            .Include(c => c.Category)
            .Include(c => c.Instructor)
            .Include(c => c.Lessons)
            .Include(c => c.Enrollments)
                .ThenInclude(e => e.Student)
            .Include(c => c.Reviews)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<bool> CategoryExistsAsync(Guid categoryId)
    {
        return await context.Categories
            .AnyAsync(c => c.Id == categoryId);
    }

    public async Task AddAsync(Course course)
    {
        await context.Courses.AddAsync(course);
    }

    public void Update(Course course)
    {
        context.Courses.Update(course);
    }

    public void Delete(Course course)
    {
        context.Courses.Remove(course);
    }

    public async Task SaveChangesAsync()
    {
        await context.SaveChangesAsync();
    }
}