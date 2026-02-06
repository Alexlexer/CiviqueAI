var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Add Custom Services
builder.Services.AddControllers();
builder.Services.AddHttpClient<CiviqueAI.API.Services.LLMService>();

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp",
        pool => pool.WithOrigins("http://localhost:5173", "http://localhost:5096", "http://localhost:5174")
                    .AllowAnyHeader()
                    .AllowAnyMethod());
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowReactApp");
app.MapControllers();
app.UseHttpsRedirection();

app.Run();
