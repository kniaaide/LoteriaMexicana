using LoteriaMexicana.Domain;
using LoteriaMexicana.Domain.Enums;

namespace LoteriaMexicana.Services;


public interface IJuegoService
{
  
    bool JuegoActivo { get; }
    FormatoGanador Formato { get; }
    Carta? UltimaCarta { get; }
    IReadOnlyList<Jugador> Jugadores { get; }
    IReadOnlyList<Carta> CartasCantadas { get; }
    Jugador? Griton { get; }
    int CartasRestantes { get; }

    void AgregarJugador(string nombre);
    void AsignarGriton(Jugador jugador);
    void ConfigurarFormato(FormatoGanador formato);


    void IniciarPartida();
    Carta? CantarCarta();
    void GenerarTablaParaJugador(Jugador jugador);
    void GenerarTodasLasTablas();

    void MarcarCarta(Jugador jugador, int numeroCarta);
    void DesmarcarCarta(Jugador jugador, int numeroCarta);

    ResultadoValidacion ValidarVictoria(Jugador jugador);

    void TerminarPartida(Jugador ganador);
}
