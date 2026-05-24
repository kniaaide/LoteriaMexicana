namespace LoteriaMexicana.Services;


public sealed class ImagenService : IDisposable
{
    private readonly string _carpetaCartas;
    private readonly Dictionary<int, Image> _cache = new();
    private bool _disposed;

    public ImagenService(string carpetaCartas)
    {
        _carpetaCartas = carpetaCartas;
    }


    public Image? ObtenerImagenCarta(int numero)
    {
        if (_cache.TryGetValue(numero, out var cached))
            return cached;

        var ruta = Path.Combine(_carpetaCartas, $"{numero}.jpg");
        if (!File.Exists(ruta)) return null;

        var imagen = Image.FromFile(ruta);
        _cache[numero] = imagen;
        return imagen;
    }


    public void PrecargarTodas(int totalCartas = 54)
    {
        for (int i = 1; i <= totalCartas; i++)
            ObtenerImagenCarta(i);
    }

    public void Dispose()
    {
        if (_disposed) return;
        foreach (var img in _cache.Values)
            img.Dispose();
        _cache.Clear();
        _disposed = true;
    }
}
