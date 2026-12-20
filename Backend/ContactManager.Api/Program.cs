using System.Text.Json.Serialization;
using ContactManager.Api.Middlewares;
using ContactManager.Core.Interfaces.Services;
using ContactManager.Core.Services;
using ContactManager.Core.Validators;
using ContactManager.Infra;
using ContactManager.Infra.Data;
using FluentValidation;

var builder = WebApplication.CreateBuilder(args);

// Add Infrastructure (DbContext, Repositories, UnitOfWork)
builder.Services.AddInfrastructureServices(builder.Configuration);

// Add Application Services
builder.Services.AddScoped<IContactService, ContactService>();
builder.Services.AddScoped<IGroupService, GroupService>();

// Add FluentValidation Validators
builder.Services.AddValidatorsFromAssemblyContaining<CreateContactDtoValidator>();

// Add Controllers with JsonStringEnumConverter
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

// Add CORS for Angular (http://localhost:4200)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AngularCorsPolicy", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// Add Swagger / OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Global Exception Handling Middleware
app.UseMiddleware<GlobalExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("AngularCorsPolicy");

app.UseAuthorization();

app.MapControllers();

// Seed database on startup
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    await DbSeeder.SeedAsync(dbContext);
}

app.Run();
