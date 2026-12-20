using Althes.Inference;

namespace Althes.Inference.Tests;

public sealed class ProviderPayloadTests
{
    [Fact]
    public void LlamaCppPayload_IncludesJsonSchemaAndThinkingFlag()
    {
        var req = new LlmChatRequest
        {
            Model = "gemma-4-12b",
            Messages =
            [
                new LlmMessage(LlmRole.System, "You are a narrator."),
                new LlmMessage(LlmRole.User, "Open the door.")
            ],
            Temperature = 0.2,
            MaxTokens = 256,
            JsonSchema = """{"type":"object","properties":{"ok":{"type":"boolean"}},"required":["ok"]}""",
            JsonSchemaName = "test_schema",
            EnableThinking = false
        };

        var payload = LlamaCppProvider.BuildPayload(req, stream: true);

        Assert.Equal("gemma-4-12b", payload["model"]?.GetValue<string>());
        Assert.True(payload["stream"]?.GetValue<bool>());
        Assert.True(payload["cache_prompt"]?.GetValue<bool>());
        Assert.Equal("json_schema", payload["response_format"]?["type"]?.GetValue<string>());
        Assert.Equal("test_schema", payload["response_format"]?["json_schema"]?["name"]?.GetValue<string>());
        Assert.False(payload["chat_template_kwargs"]?["enable_thinking"]?.GetValue<bool>());
        Assert.False(payload.ContainsKey("repeat_penalty"));
    }

    [Fact]
    public void LlamaCppPayload_SerializesRepeatPenaltyWhenSpecified()
    {
        var req = new LlmChatRequest
        {
            Model = "qwen4-35b-a3b-uncensored",
            Messages = [new LlmMessage(LlmRole.User, "Continue the scene.")],
            RepeatPenalty = 1.05
        };

        var payload = LlamaCppProvider.BuildPayload(req, stream: true);

        Assert.Equal(1.05, payload["repeat_penalty"]?.GetValue<double>());
    }

    [Fact]
    public void OllamaPayload_IncludesNumCtxFormatAndKeepAlive()
    {
        var req = new LlmChatRequest
        {
            Model = "gemma4:12b",
            Messages = [new LlmMessage(LlmRole.User, "Hello")],
            NumCtx = 16384,
            JsonSchema = """{"type":"object"}""",
            EnableThinking = false,
            KeepAlive = "5m"
        };

        var payload = OllamaProvider.BuildPayload(req, stream: true);

        Assert.Equal("gemma4:12b", payload["model"]?.GetValue<string>());
        Assert.Equal(16384, payload["options"]?["num_ctx"]?.GetValue<int>());
        Assert.Equal("object", payload["format"]?["type"]?.GetValue<string>());
        Assert.False(payload["think"]?.GetValue<bool>());
        Assert.Equal("5m", payload["keep_alive"]?.GetValue<string>());
    }
}
