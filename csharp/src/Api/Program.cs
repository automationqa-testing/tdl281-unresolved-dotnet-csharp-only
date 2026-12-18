using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;

namespace OrderKit.Api
{
    /// <summary>
    /// ASP.NET Core 8 minimal API. The TypeScript client (typescript/packages/pricing-client)
    /// calls these routes over REST. GET /health, POST /quote, POST /quote/batch.
    /// 400 = body is not JSON; 422 = JSON but invalid, with { problems: [...] }.
    /// </summary>
    public static class ApiHost
    {
        private static readonly JsonSerializerOptions Json = new JsonSerializerOptions(JsonSerializerDefaults.Web);

        public static WebApplication Build(string[] args)
        {
            WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
            WebApplication app = builder.Build();

            app.MapGet("/health", () => Results.Json(new { status = "ok", service = "orderkit-api" }, Json));

            app.MapPost("/quote", async (HttpRequest http) =>
            {
                (QuoteRequestDto body, IResult error) = await Read<QuoteRequestDto>(http);
                if (error != null) return error;
                List<string> problems = QuoteValidator.Validate(body);
                if (problems.Count > 0) return Unprocessable(problems);
                return Results.Json(QuoteHandlers.Quote(body), Json);
            });

            app.MapPost("/quote/batch", async (HttpRequest http) =>
            {
                (BatchRequestDto body, IResult error) = await Read<BatchRequestDto>(http);
                if (error != null) return error;
                if (body?.Quotes == null || body.Quotes.Count == 0) return Unprocessable(new List<string> { "quotes must not be empty" });
                var problems = new List<string>();
                for (int i = 0; i < body.Quotes.Count; i++)
                    foreach (string p in QuoteValidator.Validate(body.Quotes[i])) problems.Add($"quotes[{i}]: {p}");
                if (problems.Count > 0) return Unprocessable(problems);
                return Results.Json(new { results = QuoteHandlers.Batch(body.Quotes) }, Json);
            });

            return app;
        }

        private static async Task<(T, IResult)> Read<T>(HttpRequest http) where T : class
        {
            try
            {
                T value = await JsonSerializer.DeserializeAsync<T>(http.Body, Json);
                return (value, null);
            }
            catch (JsonException)
            {
                return (null, Results.Json(new { error = "body is not valid JSON" }, Json, statusCode: 400));
            }
        }

        private static IResult Unprocessable(List<string> problems) =>
            Results.Json(new { error = "validation failed", problems }, Json, statusCode: 422);
    }

    public static class Program
    {
        public static void Main(string[] args)
        {
            WebApplication app = ApiHost.Build(args);
            // The integration test starts this as a child process and waits for the ready line.
            app.Lifetime.ApplicationStarted.Register(() =>
                Console.WriteLine("READY " + string.Join(",", app.Urls)));
            app.Run();
        }
    }
}
