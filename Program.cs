using Week_13.Interfaces;
using Week_13.Models;

var builder = WebApplication.CreateBuilder(args);

// IoC Container’a servisleri ekliyoruz
builder.Services.AddScoped<ITeacher, Teacher>();
builder.Services.AddScoped<ClassRoom>();

var app = builder.Build();

// Endpoint: DI ile ClassRoom nesnesi geliyor
app.MapGet("/", (ClassRoom classRoom) =>
{
    return classRoom.GetTeacherInfo();
});

app.Run();