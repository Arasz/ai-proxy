using System.Text.RegularExpressions;

namespace AiProxy.Core.Content.Ccr;

/// <summary>A large tool result shortened to original lines, with each hidden run named by its line range.</summary>
/// <param name="Id">The first 16 hex characters of the original's UTF-8 SHA-256.</param>
/// <param name="Text">The preview shown in place of the original.</param>
/// <param name="ShownLines">The count of shown original lines, including a cut first line.</param>
/// <param name="TotalLines">The original's line count.</param>
public sealed partial record CcrPreview(string Id, string Text, int ShownLines, int TotalLines)
{
    /// <summary>The text every preview header starts with.</summary>
    public const string Marker = "[proxy preview ";

    /// <summary>The instruction a preview header ends with, which names how to ask for each mode.</summary>
    public const string RetrievalHint = "Call proxy_retrieve with this id for a line range, a pattern, or the whole text.";

    /// <summary>True when the text holds a preview header, so it is never previewed again.</summary>
    public static bool IsIn(string text) => Header().IsMatch(text);

    [GeneratedRegex(@"\[proxy preview [0-9a-f]{16}: [0-9]+ of [0-9]+ lines shown\.", RegexOptions.CultureInvariant)]
    private static partial Regex Header();
}

/// <summary>The decision for one region: a preview to send, or none.</summary>
public readonly union CcrPreviewResult(CcrPreview, NoCcrPreview);

/// <summary>The region goes out as its reducers left it.</summary>
public sealed record NoCcrPreview
{
    private NoCcrPreview()
    {
    }

    /// <summary>The single value.</summary>
    public static NoCcrPreview Instance { get; } = new();
}
