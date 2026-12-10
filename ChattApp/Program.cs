using ChattApp.Hubs;
using ChattApp.Repository;
using DotNetEnv;
using MongoDB.Driver;

// env file
Env.Load();

var builder = WebApplication.CreateBuilder(args);

// Configure CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy
            .WithOrigins("http://127.0.0.1:5500")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

var mongoConnection = Environment.GetEnvironmentVariable("MONGODB_URI");

// MongoDB Client
builder.Services.AddSingleton<IMongoClient>(sp =>
{
    var connectionString = Environment.GetEnvironmentVariable("MONGODB_URI");
    return new MongoClient(connectionString);
});

// MongoDB Database
builder.Services.AddSingleton<IMongoDatabase>(sp =>
{
    var client = sp.GetRequiredService<IMongoClient>();
    return client.GetDatabase("ChattApp");
});

// Repository
builder.Services.AddScoped<IChatRepository, ChatRepository>();

// SignalR
builder.Services.AddSignalR();

// Controllers
builder.Services.AddControllers();

var app = builder.Build();

// Middleware
app.UseRouting();

// Apply CORS policy
app.UseCors("AllowFrontend");

// Routes
app.MapControllers();
app.MapGet("/", () => "My API Server is Running!");
app.MapHub<ChatBotHub>("/chathub");

app.Run();