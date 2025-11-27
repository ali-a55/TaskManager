using TaskManager.Infrastructure;
using TaskManager.Application.Interfaces;
using TaskManager.Application.Services;

var builder = WebApplication.CreateBuilder(args);

// -----------------------------
// Services
// -----------------------------

// Application Services (فعلاً تا زمانی که CQRS جایگزین شود)
builder.Services.AddScoped<ITaskService, TaskService>();

// Infrastructure (DbContext + Repository + UnitOfWork)
builder.Services.AddInfrastructure(
    builder.Configuration.GetConnectionString("DefaultConnection"));

// Controllers
builder.Services.AddControllers();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// -----------------------------
// Middleware
// -----------------------------

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
