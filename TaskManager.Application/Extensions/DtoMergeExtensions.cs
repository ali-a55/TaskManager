using TaskManager.Application.DTOs;
using TaskManager.Domain.Entities;

namespace TaskManager.Application.Extensions;
{
    public static class DtoMergeExtensions
    {
       public static void Merge(this TaskItem task, TaskUpdateDto dto)
        {
            if (dto.Title != null)
                task.Title = dto.Title;

            if (dto.IsDone.HasValue)
                task.IsDone = dto.IsDone.Value;
         }

    }
}
