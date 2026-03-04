using System.Collections.Concurrent;
using StudyCatalog.MinWebService.Domain;

namespace StudyCatalog.MinWebService.Services;

public sealed class InMemoryStudyTaskRepository : IStudyTaskRepository
{
    private readonly ConcurrentDictionary<Guid, StudyTask> _StudyTasks = new();

    public IReadOnlyCollection<StudyTask> GetAll()
        => _StudyTasks.Values
            .OrderBy(x => x.Name, StringComparer.OrdinalIgnoreCase)
            .ToArray();

    public StudyTask? GetById(Guid id)
        => _StudyTasks.TryGetValue(id, out var StudyTask) ? StudyTask : null;

    public StudyTask Create(string name, decimal price)
    {
        var id = Guid.NewGuid();
        var StudyTask = new StudyTask(id, name, price);

        _StudyTasks[id] = StudyTask;
        return StudyTask;
    }
}
