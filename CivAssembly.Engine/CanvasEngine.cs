using Microsoft.JSInterop;

namespace CivAssembly.Engine;

public sealed class CanvasEngine(IJSRuntime js) : IAsyncDisposable
{
    private readonly IJSRuntime _js = js;
    private IJSObjectReference? _module;

    public async ValueTask InitializeAsync(string canvasId)
    {
        _module ??= await _js.InvokeAsync<IJSObjectReference>(
            "import",
            "./_content/CivAssembly.Engine/js/engine.js");

        await _module.InvokeVoidAsync("init", canvasId);
    }

    public async ValueTask RenderAsync(object frame)
    {
        if (_module is null)
            throw new InvalidOperationException("CanvasEnigine not initialized");

        await _module.InvokeVoidAsync("render", frame);
    }

    public async ValueTask DisposeAsync()
    {
        if (_module is not null)
        {
            await _module.DisposeAsync();
        }
    }
}