using CQRSRecordDemo.Models;

namespace CQRSRecordDemo.Data;

public interface ITaskRepository
{
    Task<TaskItem> CreateAsync(TaskItem item);
    Task<IEnumerable<TaskItem>> GetAllAsync();
    Task<TaskItem?> GetByIdAsync(Guid id);
    Task<bool> UpdateAsync(TaskItem item);
    Task<bool> DeleteAsync(Guid id);
}
