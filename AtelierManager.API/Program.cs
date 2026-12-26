using AtelierManager.API.Data;
using AtelierManager.API.Repositories;
using AtelierManager.API.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    var xmlFile = $"{typeof(Program).Assembly.GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    options.IncludeXmlComments(xmlPath);
});

builder.Services.AddSingleton<DatabaseConnection>();
builder.Services.AddScoped<ModelRepository>();
builder.Services.AddScoped<ModelService>();
builder.Services.AddScoped<ClientRepository>();
builder.Services.AddScoped<ClientService>();
builder.Services.AddScoped<ApplicationRepository>();
builder.Services.AddScoped<ApplicationService>();
builder.Services.AddScoped<OrderRepository>();
builder.Services.AddScoped<OrderService>();
builder.Services.AddScoped<PaymentRepository>();
builder.Services.AddScoped<PaymentService>();
builder.Services.AddScoped<ProductionRepository>();
builder.Services.AddScoped<ProductionService>();
builder.Services.AddScoped<CancellationRepository>();
builder.Services.AddScoped<CancellationService>();
builder.Services.AddScoped<AnalyticsRepository>();
builder.Services.AddScoped<AnalyticsService>();
builder.Services.AddScoped<CategoryRepository>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();