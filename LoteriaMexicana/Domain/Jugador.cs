namespace LoteriaMexicana.Domain;

/// <summary>
/// Representa a un jugador participante en la partida.
/// </summary>
public class Jugador
{
    public string Nombre { get; }
    public Tabla Tabla { get; private set; }
    public int Victorias { get; private set; }
    public bool EsGriton { get; set; }

   
    private readonly HashSet<int> _cartasMarcadas = new();
    public IReadOnlySet<int> CartasMarcadas => _cartasMarcadas;

    public Jugador(string nombre)
    {
        Nombre = nombre;
        Tabla = Tabla.Vacia();
    }

    public void AsignarTabla(Tabla tabla) => Tabla = tabla;

    public void MarcarCarta(int numeroCarta) => _cartasMarcadas.Add(numeroCarta);

    public void DesmarcarCarta(int numeroCarta) => _cartasMarcadas.Remove(numeroCarta);

    public void LimpiarMarcas() => _cartasMarcadas.Clear();

    public void RegistrarVictoria() => Victorias++;

    public override string ToString() => Nombre;
}
