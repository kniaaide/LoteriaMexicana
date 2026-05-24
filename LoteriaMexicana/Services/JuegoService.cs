using LoteriaMexicana.Domain;
using LoteriaMexicana.Domain.Enums;

namespace LoteriaMexicana.Services;

public class JuegoService : IJuegoService
{
    private readonly Baraja _baraja;
    private readonly List<Jugador> _jugadores = new();

    public bool JuegoActivo { get; private set; }
    public FormatoGanador Formato { get; private set; } = FormatoGanador.Ninguno;
    public Carta? UltimaCarta { get; private set; }
    public Jugador? Griton { get; private set; }
    public IReadOnlyList<Jugador> Jugadores => _jugadores.AsReadOnly();
    public IReadOnlyList<Carta> CartasCantadas => _baraja.CartasCantadas;
    public int CartasRestantes => _baraja.CartasRestantes;

    public JuegoService()
    {
        _baraja = new Baraja();
    }


    public void AgregarJugador(string nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre del jugador no puede estar vacío.", nameof(nombre));

        _jugadores.Add(new Jugador(nombre.Trim()));
    }

    public void AsignarGriton(Jugador jugador)
    {
        if (!_jugadores.Contains(jugador))
            throw new InvalidOperationException("El jugador no pertenece a esta partida.");

       
        if (Griton != null) Griton.EsGriton = false;

        jugador.EsGriton = true;
        Griton = jugador;
    }

    public void ConfigurarFormato(FormatoGanador formato)
    {
        Formato = formato;
    }



    public void IniciarPartida()
    {
        ValidarConfiguracionPrevia();

        _baraja.Barajear();
        UltimaCarta = null;
        JuegoActivo = true;

        foreach (var jugador in _jugadores)
            jugador.LimpiarMarcas();
    }

    public Carta? CantarCarta()
    {
        if (!JuegoActivo) return null;

        UltimaCarta = _baraja.SacarCarta();
        return UltimaCarta;
    }

    public void GenerarTablaParaJugador(Jugador jugador)
    {
        var tabla = Tabla.GenerarAleatoria(_baraja.ObtenerTodasLasCartas());
        jugador.AsignarTabla(tabla);
    }

    public void GenerarTodasLasTablas()
    {
        foreach (var jugador in _jugadores)
            GenerarTablaParaJugador(jugador);
    }


    public void MarcarCarta(Jugador jugador, int numeroCarta)
        => jugador.MarcarCarta(numeroCarta);

    public void DesmarcarCarta(Jugador jugador, int numeroCarta)
        => jugador.DesmarcarCarta(numeroCarta);


    public ResultadoValidacion ValidarVictoria(Jugador jugador)
    {
        var trampas = VictoriaValidador
            .DetectarTrampa(jugador.CartasMarcadas, _baraja.CartasCantadas)
            .ToList();

        if (trampas.Count > 0)
            return ResultadoValidacion.Trampa(trampas);

        bool gano = VictoriaValidador.EsVictoria(jugador.Tabla, jugador.CartasMarcadas, Formato);

        return gano
            ? ResultadoValidacion.Victoria()
            : ResultadoValidacion.FallaLimpia();
    }

    public void TerminarPartida(Jugador ganador)
    {
        ganador.RegistrarVictoria();
        JuegoActivo = false;
    }



    private void ValidarConfiguracionPrevia()
    {
        if (_jugadores.Count == 0)
            throw new InvalidOperationException("Debe haber al menos un jugador.");

        if (Griton == null)
            throw new InvalidOperationException("Debe asignarse un Gritón antes de iniciar.");

        if (Formato == FormatoGanador.Ninguno)
            throw new InvalidOperationException("Debe elegirse un formato ganador.");
    }
}
