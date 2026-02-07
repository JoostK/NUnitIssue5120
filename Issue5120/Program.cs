var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
app.MapGet("/", () => Console.WriteLine("======[ Logged from request handler ]======"));
app.Run();
