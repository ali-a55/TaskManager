using System.Threading.Tasks;

namespace TaskManager.Application.Interfaces
{
    public interface IUnitOfWork
    {
        ITaskRepository Tasks { get; }

        Task<int> SaveChangesAsync();
    }
}
