namespace StudyCatalog.MinWebService.Domain;

public sealed record StudyTask(Guid Id, string Text, DateTime Date, string? Discription);
