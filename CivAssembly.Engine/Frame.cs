using System.Text.Json.Serialization;

namespace CivAssembly.Engine;

public sealed class Frame
{
    [JsonPropertyName("clearColor")]
    public string? ClearColor { get; set; }

    [JsonPropertyName("rectangles")]
    public List<RectangleCommand> Rectangles { get; } = [];
}

public sealed class RectangleCommand
{
    [JsonPropertyName("x")]
    public double X { get; set; }

    [JsonPropertyName("y")]
    public double Y { get; set; }

    [JsonPropertyName("width")]
    public double Width { get; set; }

    [JsonPropertyName("height")]
    public double Height { get; set; }

    [JsonPropertyName("fill")]
    public string Fill { get; set; } = "#ffffff";
}