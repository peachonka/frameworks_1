using System.Collections.Concurrent;
using StudyCatalog.MinWebService.Domain;

namespace StudyCatalog.MinWebService.Services;

public sealed class InMemoryTaskRepository : ITaskRepository
{
    private readonly ConcurrentDictionary<Guid, StudyTask> _StudyTasks = new();

    public IReadOnlyCollection<StudyTask> GetAll()
        => _StudyTasks.Values
            .OrderBy(x => x.Date)
            .ThenBy(x => x.Text)
            .ToArray();

    public StudyTask? GetById(Guid id)
        => _StudyTasks.TryGetValue(id, out var StudyTask) ? StudyTask : null;

    public StudyTask Create(string text, DateTime date, string? discription)
    {
        var id = Guid.NewGuid();
        var StudyTask = new StudyTask(id, text, date, discription);

        _StudyTasks[id] = StudyTask;
        return StudyTask;
    }
}
