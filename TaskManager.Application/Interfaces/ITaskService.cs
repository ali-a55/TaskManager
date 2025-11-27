using System.Collections.Generic;
using System.Threading.Tasks;
using TaskManager.Application.DTOs;

namespace TaskManager.Application.Interfaces
{
    public interface ITaskService
    {
        Task<TaskReadDto> CreateAsync(TaskCreateDto dto);
        Task<TaskReadDto?> GetByIdAsync(int id);
        Task<IEnumerable<TaskReadDto>> GetAllAsync();
        Task<bool> UpdateAsync(int id, TaskUpdateDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
