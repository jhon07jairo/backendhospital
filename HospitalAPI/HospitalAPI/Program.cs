using HospitalAPI.Data;
using HospitalAPI.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Swagger
builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen();

// CORS para Angular en http://localhost:4200 
builder.Services.AddCors(o => {
	o.AddPolicy("ng", p => p
		.AllowAnyHeader()
		.AllowAnyMethod()
		.WithOrigins("http://localhost:4200"));
});

builder.Services.AddControllers();

builder.Services.AddSingleton<ISqlConnectionFactory, SqlConnectionFactory>();
builder.Services.AddScoped<IPacienteRepositorio, PacienteRepositorio>();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
	app.MapOpenApi();
	//app.UseSwagger();
	//app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.UseCors("ng");
app.MapControllers();

app.Run();
