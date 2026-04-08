using Microsoft.Extensions.AI;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// 1. 註冊 Ollama 聊天客戶端
// 這裡指向地端預設的 11434 埠，並指定使用 llama3.2 模型
builder.Services.AddChatClient(new OllamaChatClient(new Uri("http://localhost:11434"), "llama3.2"));

var app = builder.Build();

// 2. 建立測試用的 API Endpoint
app.MapPost("/api/chat", async (IChatClient client, ChatRequest request) =>
{
    if (string.IsNullOrWhiteSpace(request.Message))
    {
        return Results.BadRequest("訊息不能為空");
    }

    try
    {
        // 發送請求給地端 Llama 3.2
        var response = await client.GetResponseAsync(request.Message);

        // 回傳 AI 的回覆內容
        return Results.Ok(new
        {
            model = "llama3.2",
            answer = response.Text,
            timestamp = DateTime.Now
        });
    }
    catch (Exception ex)
    {
        return Results.Problem($"呼叫地端模型失敗: {ex.Message}");
    }
});

app.Run();

// 定義 Request 格式
public record ChatRequest(string Message);