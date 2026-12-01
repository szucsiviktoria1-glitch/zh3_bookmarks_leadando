var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();

var app = builder.Build();

app.UseDefaultFiles();   // előbb, mint a UseStaticFiles
app.UseStaticFiles();    // a wwwroot tartalmát kiszolgálja
app.MapControllers();

app.Run();
