namespace StudyCatalog.MinWebService.Domain;

public sealed record CreateTaskRequest(string Text, DateTime Date, string? Discription);
