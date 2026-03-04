namespace StudyCatalog.MinWebService.Domain;
public sealed record ErrorResponse(string Code, string Message, string RequestId);
