using System.Runtime.CompilerServices;
using Althes.Domain;
using Althes.Inference;
using Althes.Memory;
using Althes.Session;

namespace Althes.Session.Tests;

public class VisualPromptBuilderTests
{
    [Fact]
    public void BuildUserPrompt_OmitsFacialAppearanceWhenPortraitExists_AndIncludesWhenMissing()
    {
        var story = new Story { Id = "st-1", Title = "Solaria", Tone = "noir", VisualStyle = "realistic" };
        var ana = new CastMember
        {
            Id = "cm-ana",
            StoryId = "st-1",
            SourceCharacterId = "char-ana",
            Name = "Ana",
            Role = CastRole.Protagonist,
            Status = CastStatus.Present,
            ShortDescription = "Archivista costera",
            PhysicalAppearance = "ojos verdes, pecas y pelo castaño ondulado"
        };
        var marcos = new CastMember
        {
            Id = "cm-marcos",
            StoryId = "st-1",
            SourceCharacterId = "char-marcos",
            Name = "Marcos",
            Role = CastRole.Npc,
            Status = CastStatus.Present,
            ShortDescription = "Faro viejo",
            PhysicalAppearance = "barba gris espesa y cicatriz en la ceja"
        };

        var portraits = new Dictionary<string, Portrait>(StringComparer.Ordinal)
        {
            ["char-ana"] = new Portrait
            {
                Id = "p-1",
                CharacterId = "char-ana",
                VisualStyle = "realistic",
                FilePath = "images/portraits/char-ana/p-1.png",
                IsPrimary = true
            }
        };

        var ctx = new VisualPromptContext
        {
            Story = story,
            TargetTurn = new Turn { Id = "t-1", ChapterId = "ch-1", TurnNumber = 1, PlayerText = "", NarratorText = "Ana mira por la ventana." },
            Cast = [ana, marcos],
            Locations = [new StoryLocation { Id = "loc-1", StoryId = "st-1", Name = "Estudio azul", ReferenceImagePath = "images/stories/st-1/locations/loc-1.jpg" }],
            PrimaryPortraitsByCharacterId = portraits
        };

        var userPrompt = VisualPromptBuilder.BuildUserPrompt(ctx);

        Assert.Contains("hasPortrait=true", userPrompt);
        Assert.DoesNotContain("ojos verdes", userPrompt); // Omitted because portrait exists (Phase 0 A/B rule)
        Assert.Contains("hasPortrait=false", userPrompt);
        Assert.Contains("barba gris espesa", userPrompt); // Included because no portrait
        Assert.Contains("hasReferencePhoto=true", userPrompt);
    }

    [Fact]
    public async Task BuildAsync_ParsesJsonCapsReferencesAndOrdersCharactersBeforeLocation()
    {
        var story = new Story { Id = "st-1", Title = "Solaria", VisualStyle = "realistic" };
        var c1 = new CastMember { Id = "cm-1", StoryId = "st-1", SourceCharacterId = "char-1", Name = "Ana", Status = CastStatus.Present };
        var c2 = new CastMember { Id = "cm-2", StoryId = "st-1", SourceCharacterId = "char-2", Name = "Blanca", Status = CastStatus.Present };
        var c3 = new CastMember { Id = "cm-3", StoryId = "st-1", SourceCharacterId = "char-3", Name = "Eva", Status = CastStatus.Present };
        var loc = new StoryLocation { Id = "loc-1", StoryId = "st-1", Name = "Estudio", ReferenceImagePath = "images/stories/st-1/locations/loc-1.jpg" };

        var portraits = new Dictionary<string, Portrait>
        {
            ["char-1"] = new Portrait { Id = "p1", CharacterId = "char-1", VisualStyle = "realistic", FilePath = "images/portraits/char-1/p1.png", IsPrimary = true },
            ["char-2"] = new Portrait { Id = "p2", CharacterId = "char-2", VisualStyle = "realistic", FilePath = "images/portraits/char-2/p2.png", IsPrimary = true },
            ["char-3"] = new Portrait { Id = "p3", CharacterId = "char-3", VisualStyle = "realistic", FilePath = "images/portraits/char-3/p3.png", IsPrimary = true }
        };

        var llm = new StaticJsonLlmProvider("""
            {
              "englishPrompt": "Cinematic medium shot of the exact same person from the first reference image talking with the exact same person from the second reference image in the exact setting from the reference location image.",
              "selectedCastMemberIds": ["cm-1", "cm-2", "cm-3", "non-existent"],
              "selectedLocationId": "loc-1",
              "useNsfwLora": false,
              "aspectRatio": "landscape",
              "reasoning": "Two characters conversing in the study."
            }
            """);

        var builder = new VisualPromptBuilder();
        var result = await builder.BuildAsync(
            llm,
            new VisualPromptContext
            {
                Story = story,
                TargetTurn = new Turn { Id = "t-2", ChapterId = "ch-1", TurnNumber = 2, PlayerText = "", NarratorText = "Ana y Blanca conversan." },
                Cast = [c1, c2, c3],
                Locations = [loc],
                PrimaryPortraitsByCharacterId = portraits
            },
            model: "qwen4");

        Assert.Equal(1152, result.Width);
        Assert.Equal(768, result.Height);
        Assert.False(result.UseNsfwLora);
        Assert.Equal(["cm-1", "cm-2"], result.SelectedCastMemberIds); // Capped at 2 characters
        Assert.Equal("loc-1", result.SelectedLocationId);

        Assert.Equal(3, result.ResolvedReferences.Count);
        Assert.Equal(ImageReferenceRole.CharacterPortrait, result.ResolvedReferences[0].Role);
        Assert.Equal(1.0, result.ResolvedReferences[0].Megapixels);
        Assert.Equal(ImageReferenceRole.CharacterPortrait, result.ResolvedReferences[1].Role);
        Assert.Equal(1.0, result.ResolvedReferences[1].Megapixels);
        Assert.Equal(ImageReferenceRole.LocationReference, result.ResolvedReferences[2].Role);
        Assert.Equal(0.5, result.ResolvedReferences[2].Megapixels);
    }

    [Fact]
    public async Task ChapterExtractor_TruncatedJson_ThrowsDescriptiveErrorWithFinishReason()
    {
        var llm = new StaticJsonLlmProvider("{\"chapterSummary\":\"cortado...", finishReason: "length");
        var extractor = new ChapterExtractor(llm);

        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            extractor.ExtractAsync(
                new Story { Id = "st-1", Title = "Solaria" },
                new Chapter { Id = "ch-2", StoryId = "st-1", Number = 2, Title = "Cap 2" },
                [new Turn { Id = "t-1", ChapterId = "ch-2", TurnNumber = 1, PlayerText = "", NarratorText = "Escena" }],
                [],
                [],
                [],
                [],
                model: "qwen4"));

        Assert.Contains("finish_reason=length", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    private sealed class StaticJsonLlmProvider(string responseJson, string finishReason = "stop") : ILlmProvider
    {
        public string Name => "static";
        public Task<bool> IsHealthyAsync(CancellationToken ct = default) => Task.FromResult(true);
        public Task<LlmChatResponse> CompleteAsync(LlmChatRequest request, CancellationToken ct = default)
            => Task.FromResult(new LlmChatResponse
            {
                Content = responseJson,
                FinishReason = finishReason,
                Metrics = new LlmMetrics { PromptTokens = 120, CompletionTokens = 80, TotalDurationMs = 250 }
            });

        public async IAsyncEnumerable<LlmStreamChunk> StreamAsync(
            LlmChatRequest request,
            [EnumeratorCancellation] CancellationToken ct = default)
        {
            await Task.CompletedTask;
            yield return new LlmStreamChunk { ContentDelta = responseJson, IsDone = true, FinishReason = finishReason, Metrics = new LlmMetrics() };
        }

        public Task UnloadAsync(string? model = null, CancellationToken ct = default) => Task.CompletedTask;
    }
}
