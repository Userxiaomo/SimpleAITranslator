using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpClient();
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod());
});

var app = builder.Build();

app.UseCors();
app.UseDefaultFiles();
app.UseStaticFiles();

app.MapPost("/api/translate", async (
    TranslateRequest? request,
    IHttpClientFactory httpClientFactory,
    CancellationToken cancellationToken) =>
{
    if (request is null ||
        string.IsNullOrWhiteSpace(request.Text) ||
        string.IsNullOrWhiteSpace(request.TargetLanguage))
    {
        return Results.BadRequest(new { error = "Text and targetLanguage are required." });
    }

    var systemPrompt =
        $"You are a professional translator. Translate the user's text to {request.TargetLanguage}. ONLY return the translated text without any explanation or quotes.";

    var payload = new
    {
        model = "openai",
        messages = new object[]
        {
            new { role = "system", content = systemPrompt },
            new { role = "user", content = request.Text }
        }
    };

    var client = httpClientFactory.CreateClient();
    client.Timeout = TimeSpan.FromSeconds(60);

    using var httpRequest = new HttpRequestMessage(
        HttpMethod.Post,
        "https://text.pollinations.ai/openai/chat/completions");

    httpRequest.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
    httpRequest.Content = new StringContent(
        JsonSerializer.Serialize(payload),
        Encoding.UTF8,
        "application/json");

    try
    {
        using var response = await client.SendAsync(httpRequest, cancellationToken);
        var responseText = await response.Content.ReadAsStringAsync(cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            return Results.Problem(
                detail: responseText,
                title: "Upstream AI API error",
                statusCode: (int)response.StatusCode);
        }

        var aiResponse = JsonSerializer.Deserialize<OpenAiResponse>(
            responseText,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        var translatedText = aiResponse?.Choices?.FirstOrDefault()?.Message?.Content?.Trim();

        if (string.IsNullOrWhiteSpace(translatedText))
        {
            return Results.Problem(
                detail: "AI response did not contain translated text.",
                title: "Invalid AI response",
                statusCode: 502);
        }

        return Results.Ok(new { translatedText });
    }
    catch (TaskCanceledException)
    {
        return Results.Problem(
            detail: "The translation request timed out.",
            title: "Request timeout",
            statusCode: 504);
    }
    catch (Exception ex)
    {
        return Results.Problem(
            detail: ex.Message,
            title: "Translation failed",
            statusCode: 500);
    }
});

app.MapFallbackToFile("index.html");

app.Run();

record TranslateRequest(string Text, string TargetLanguage);

record OpenAiResponse(List<Choice>? Choices);

record Choice(Message? Message);

record Message(string? Content);
