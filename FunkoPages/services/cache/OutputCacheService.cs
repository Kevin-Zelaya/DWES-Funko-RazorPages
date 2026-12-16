using Microsoft.AspNetCore.OutputCaching;

namespace FunkoPages.Shared.Infrastructures;

public class OutputCacheService(
    IOutputCacheStore outputCacheStore)
{
    public async Task InvalidarCacheAsync(
        string etiqueta,
        CancellationToken ct = default)    
    {
    Console.WriteLine($"[OUTPUT CACHE] Invalidando etiqueta: {etiqueta}");
        await outputCacheStore.EvictByTagAsync(
            etiqueta,
            ct);
     Console.WriteLine($"[OUTPUT CACHE] Etiqueta '{etiqueta}' invalidada correctamente");

    }
}