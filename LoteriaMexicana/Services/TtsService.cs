using System.Speech.Synthesis;

namespace LoteriaMexicana.Services;


public sealed class TtsService : IDisposable
{
    private readonly SpeechSynthesizer _synthesizer;
    private bool _disposed;

    public bool Habilitado { get; set; } = true;

    public TtsService()
    {
        _synthesizer = new SpeechSynthesizer();
        _synthesizer.SetOutputToDefaultAudioDevice();
        _synthesizer.Rate = -1;  

        
        var vozEspanol = _synthesizer.GetInstalledVoices()
            .FirstOrDefault(v => v.VoiceInfo.Culture.Name.StartsWith("es", StringComparison.OrdinalIgnoreCase));

        if (vozEspanol != null)
            _synthesizer.SelectVoice(vozEspanol.VoiceInfo.Name);
    }


    public void Hablar(string texto)
    {
        if (!Habilitado || string.IsNullOrWhiteSpace(texto)) return;

        _synthesizer.SpeakAsyncCancelAll();
        _synthesizer.SpeakAsync(texto);
    }

    public void CantarCarta(string frase, string nombre)
        => Hablar($"{frase}... {nombre}");

    public void Dispose()
    {
        if (_disposed) return;
        _synthesizer.SpeakAsyncCancelAll();
        _synthesizer.Dispose();
        _disposed = true;
    }
}
