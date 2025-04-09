using Microsoft.Azure.Cosmos;
using CosmosCrudDemo.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// Register Cosmos Client
builder.Services.AddSingleton(s =>
{
    var connectionString = "AccountEndpoint=https://localhost:8081/;AccountKey=C2y6yDjf5/R+ob0N8A7Cgv30VRDJIWEHLM+4QDU5DE2nQ9nDuVTqobD4b8mGGyPMbIZnqyMsEcaGQy67XIw/Jw==";
    return new CosmosClient(connectionString);
});

// Register your custom service
builder.Services.AddSingleton<StudentService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
