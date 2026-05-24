namespace LoteriaMexicana.Domain;


public class Tabla
{
    public const int Filas = 5;
    public const int Columnas = 5;
    public const int TotalCasillas = Filas * Columnas;


    public Carta[,] Casillas { get; }

    private Tabla(Carta[,] casillas)
    {
        Casillas = casillas;
    }


    public static Tabla Vacia()
    {
        return new Tabla(new Carta[Filas, Columnas]);
    }

 
    public static Tabla GenerarAleatoria(IEnumerable<Carta> todasLasCartas)
    {
        var seleccionadas = todasLasCartas
            .OrderBy(_ => Random.Shared.Next())
            .Take(TotalCasillas)
            .ToArray();

        var casillas = new Carta[Filas, Columnas];
        for (int i = 0; i < TotalCasillas; i++)
            casillas[i / Columnas, i % Columnas] = seleccionadas[i];

        return new Tabla(casillas);
    }

    public static int IndiceDe(int fila, int columna) => fila * Columnas + columna;

    public IEnumerable<int> TodosLosNumeros()
    {
        for (int f = 0; f < Filas; f++)
            for (int c = 0; c < Columnas; c++)
                if (Casillas[f, c] != null)
                    yield return Casillas[f, c].Numero;
    }
}
