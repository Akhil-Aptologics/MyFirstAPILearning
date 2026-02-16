var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();
//Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.UseHttpsRedirection();   // Redirect HTTP to HTTPS => only use this redirection only in Production app not in any developement things
}

// Configure middleware pipeline
//app.UseHttpsRedirection();    // Redirect HTTP to HTTPS
app.UseAuthorization();       // Check permissions
app.MapControllers();         // Map routes to controllers-- Find all my Controller classes and map their methods to URLs.

app.Run();
