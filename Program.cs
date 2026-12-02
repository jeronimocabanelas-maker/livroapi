using Microsoft.Extensions.Options;

var builder =
WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndPoint(
            "/openapi/v1.json",
            "Minha API v1"
        );
    });
}

var livros = new List<Livro>
{
    new(1, "Dom Casmurro", "Machado de Assis"),
    new(2, "O Cortiço", "Aluisio Azevedo")
};

var proximoId = 3;


app.MapGet("/livros", () => Results.Ok(livros));

app.MapGet("/livros/{id}", (int id) =>
{
    var livro = livros.FirstOrDefault(i => 1.Id == id);
    return livro is null
     ? Results.NotFound()
     : Results.Ok(livro);
});


app.Run();