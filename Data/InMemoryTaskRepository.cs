using System.Collections.Concurrent;
using CQRSRecordDemo.Models;

namespace CQRSRecordDemo.Data;

public class InMemoryTaskRepository : ITaskRepository
{
    private readonly ConcurrentDictionary<Guid, TaskItem> _store = new();

    public Task<TaskItem> CreateAsync(TaskItem item)
    {
        _store[item.Id] = item;
        return Task.FromResult(item);
    }

    public Task<IEnumerable<TaskItem>> GetAllAsync()
    {
        return Task.FromResult(_store.Values.AsEnumerable());
    }

    public Task<TaskItem?> GetByIdAsync(Guid id)
    {
        _store.TryGetValue(id, out var item);
        return Task.FromResult(item);
    }

    public Task<bool> UpdateAsync(TaskItem item)
    {
        if (!_store.ContainsKey(item.Id)) return Task.FromResult(false);
        _store[item.Id] = item;
        return Task.FromResult(true);
    }

    public Task<bool> DeleteAsync(Guid id)
    {
        return Task.FromResult(_store.TryRemove(id, out _));
    }
}
