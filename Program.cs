using Microsoft.AspNetCore.Http.Json;
using System.Text.Json.Serialization;
using StudyCatalog.MinWebService.Domain;
using StudyCatalog.MinWebService.Errors;
using StudyCatalog.MinWebService.Middlewares;
using StudyCatalog.MinWebService.Services;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Настройка сериализации, чтобы ответы были компактнее
builder.Services.Configure<JsonOptions>(options =>
{
    options.SerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
});

builder.Services.AddSingleton<ITaskRepository, InMemoryTaskRepository>();

var app = builder.Build();

// Конвейер обработки запросов
app.UseMiddleware<RequestIdMiddleware>();
app.UseMiddleware<ErrorHandlingMiddleware>();
app.UseMiddleware<TimingAndLogMiddleware>();

// Точка доступа для чтения списка
app.MapGet("/api/StudyTasks", (ITaskRepository repo) =>
{
    return Results.Ok(repo.GetAll());
});

// Точка доступа для чтения по идентификатору
app.MapGet("/api/StudyTasks/{id:guid}", (Guid id, ITaskRepository repo) =>
{
    var StudyTask = repo.GetById(id);
    if (StudyTask is null)
        throw new NotFoundException("Элемент не найден");

    return Results.Ok(StudyTask);
});

// ВРЕМЕННАЯ ДИАГНОСТИКА - добавить перед app.Run()
app.MapPost("/api/StudyTasks/diagnostic", async (HttpContext ctx) =>
{
    var logger = ctx.RequestServices.GetRequiredService<ILogger<Program>>();
    
    logger.LogWarning("========== ДИАГНОСТИКА ==========");
    
    // Читаем сырой body
    using var reader = new StreamReader(ctx.Request.Body);
    var bodyString = await reader.ReadToEndAsync();
    logger.LogWarning($"Сырой JSON: {bodyString}");
    
    // Пробуем десериализовать в Dictionary
    try 
    {
        var dict = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, object>>(bodyString);
        if (dict != null)
        {
            foreach (var kv in dict)
            {
                logger.LogWarning($"Поле из JSON: '{kv.Key}' = {kv.Value}");
            }
        }
    } 
    catch (Exception ex) 
    {
        logger.LogError($"Ошибка десериализации в Dictionary: {ex.Message}");
    }
    
    // Пробуем десериализовать в ваш record
    try 
    {
        var options = new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var request = System.Text.Json.JsonSerializer.Deserialize<CreateTaskRequest>(bodyString, options);
        if (request != null)
        {
            logger.LogWarning($"После десериализации в record:");
            logger.LogWarning($"  Text: '{request.Text}'");
            logger.LogWarning($"  Date: {request.Date}");
            logger.LogWarning($"  Discription: '{request.Discription}'");
        }
    } 
    catch (Exception ex) 
    {
        logger.LogError($"Ошибка десериализации в record: {ex.Message}");
    }
    
    logger.LogWarning("==================================");
    
    return Results.Ok(new { message = "Диагностика завершена, смотрите логи" });
});
// Точка доступа для создания
app.MapPost("/api/StudyTasks", (HttpContext ctx, CreateTaskRequest request, ITaskRepository repo) =>
{
    if (string.IsNullOrWhiteSpace(request.Text))
        throw new ValidationException("Поле text не должно быть пустым");

    if (request.Date < DateTime.Now)
        throw new ValidationException("Поле date не может быть позже сегодняшнего дня");

    var created = repo.Create(request.Text.Trim(), request.Date, request.Discription ?? "");

    // Адрес созданного ресурса без привязки к конкретному хосту
    var location = $"/api/StudyTasks/{created.Id}";
    ctx.Response.Headers.Location = location;

    return Results.Created(location, created);
});

app.Run();

// Нужен для проекта с испытаниями
public partial class Program { }