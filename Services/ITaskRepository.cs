using StudyCatalog.MinWebService.Domain;

namespace StudyCatalog.MinWebService.Services;

public interface IStudyTaskRepository
{
    IReadOnlyCollection<StudyTask> GetAll();

    StudyTask? GetById(Guid id);

    StudyTask Create(string text, DateTime date, string? description);
}
