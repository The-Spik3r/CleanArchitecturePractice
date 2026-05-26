
using Application.Services.Pokemon;
using Infrastructure.External.PokemonApi;
namespace pokemon
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();

            // Configure Swagger/OpenAPI
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            // inyections
            builder.Services.AddScoped<IPokemonService, PokemonService>();

            // Configurar HttpClient para IPokemonExternalClient
            builder.Services.AddHttpClient("pokeHttpClient",
            client =>
            {
                client.BaseAddress = new Uri("https://pokeapi.co/api/v2");
                client.DefaultRequestHeaders.Add("Accept", "application/json");
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI(options =>
                {
                    options.SwaggerEndpoint("/swagger/v1/swagger.json", "Pokemon API v1");
                    options.RoutePrefix = string.Empty; // Swagger UI en la raíz (https://localhost:xxxx/)
                });
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
