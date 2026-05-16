var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.MapGet("/", () => {
  return "Bienvenido a mi primera Api";
});

app.MapGet("/hola-mundo", () => "Hola Mundo");

// Tu endpoint aquí

app.Run();