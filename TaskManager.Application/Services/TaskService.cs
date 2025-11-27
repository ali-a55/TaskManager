using TaskManager.Application.Interfaces;
using TaskManager.Application.DTOs;
using TaskManager.Domain.Entities;

namespace TaskManager.Application.Services;

public class TaskService : ITaskService
{
    private readonly IUnitOfWork _unitOfWork;

    public TaskService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    // ------------------------------
    // CREATE
    // ------------------------------
    public async Task<TaskReadDto> CreateAsync(TaskCreateDto dto)
    {
        var task = new TaskItem
        {
            Title = dto.Title,
            IsDone = false
        };

        await _unitOfWork.Tasks.AddAsync(task);
        await _unitOfWork.SaveChangesAsync();

        return new TaskReadDto
        {
            Id = task.Id,
            Title = task.Title,
            IsDone = task.IsDone
        };
    }

    // ------------------------------
    // READ (GET BY ID)
    // ------------------------------
    public async Task<TaskReadDto?> GetByIdAsync(int id)
    {
        var task = await _unitOfWork.Tasks.GetByIdAsync(id);
        if (task == null)
            return null;

        return new TaskReadDto
        {
            Id = task.Id,
            Title = task.Title,
            IsDone = task.IsDone
        };
    }

    // ------------------------------
    // READ (GET ALL)
    // ------------------------------
    public async Task<IEnumerable<TaskReadDto>> GetAllAsync()
    {
        var items = await _unitOfWork.Tasks.GetAllAsync();

        return items.Select(t => new TaskReadDto
        {
            Id = t.Id,
            Title = t.Title,
            IsDone = t.IsDone
        });
    }

    // ------------------------------
    // UPDATE
    // ------------------------------
    public async Task<bool> UpdateAsync(int id, TaskUpdateDto dto)
    {
        var task = await _unitOfWork.Tasks.GetByIdAsync(id);
        if (task == null)
            return false;

        task.Title = dto.Title;
        task.IsDone = dto.IsDone;

        _unitOfWork.Tasks.Update(task);
        await _unitOfWork.SaveChangesAsync();

        return true;
    }

    // ------------------------------
    // DELETE
    // ------------------------------
    public async Task<bool> DeleteAsync(int id)
    {
        var task = await _unitOfWork.Tasks.GetByIdAsync(id);
        if (task == null)
            return false;

        _unitOfWork.Tasks.Delete(task);
        await _unitOfWork.SaveChangesAsync();

        return true;
    }
}
