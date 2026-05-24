using LoteriaMexicana.Domain;
using LoteriaMexicana.Domain.Enums;

namespace LoteriaMexicana.Services;


public static class VictoriaValidador
{
   
    public static bool EsVictoria(Tabla tabla, IReadOnlySet<int> marcadas, FormatoGanador formato)
    {
        var indices = ObtenerIndicesMarcados(tabla, marcadas);

        return formato switch
        {
            FormatoGanador.LineaHorizontal => TieneLineaHorizontal(indices),
            FormatoGanador.LineaVertical   => TieneLineaVertical(indices),
            FormatoGanador.Diagonal        => TieneDiagonal(indices),
            FormatoGanador.Cruz            => TieneCruz(indices),
            FormatoGanador.Cruzita         => TieneCruzita(indices),
            FormatoGanador.TablaLlena      => TieneTablaLlena(indices),
            _                              => false
        };
    }

   
    public static IEnumerable<int> DetectarTrampa(IReadOnlySet<int> marcadas, IEnumerable<Carta> cantadas)
    {
        var cantadasSet = cantadas.Select(c => c.Numero).ToHashSet();
        return marcadas.Where(n => !cantadasSet.Contains(n));
    }


    private static bool TieneLineaHorizontal(HashSet<int> indices)
    {
        for (int fila = 0; fila < Tabla.Filas; fila++)
        {
            bool lineaCompleta = Enumerable
                .Range(0, Tabla.Columnas)
                .Select(col => Tabla.IndiceDe(fila, col))
                .All(indices.Contains);

            if (lineaCompleta) return true;
        }
        return false;
    }

    private static bool TieneLineaVertical(HashSet<int> indices)
    {
        for (int col = 0; col < Tabla.Columnas; col++)
        {
            bool columnaCompleta = Enumerable
                .Range(0, Tabla.Filas)
                .Select(fila => Tabla.IndiceDe(fila, col))
                .All(indices.Contains);

            if (columnaCompleta) return true;
        }
        return false;
    }

    private static bool TieneDiagonal(HashSet<int> indices)
    {
        bool diagonal1 = Enumerable.Range(0, Tabla.Filas)
            .Select(i => Tabla.IndiceDe(i, i))
            .All(indices.Contains);

        bool diagonal2 = Enumerable.Range(0, Tabla.Filas)
            .Select(i => Tabla.IndiceDe(i, Tabla.Columnas - 1 - i))
            .All(indices.Contains);

        return diagonal1 || diagonal2;
    }

    private static bool TieneCruz(HashSet<int> indices)
    {
        int centro = Tabla.Filas / 2;

        bool filaCentral = Enumerable.Range(0, Tabla.Columnas)
            .Select(col => Tabla.IndiceDe(centro, col))
            .All(indices.Contains);

        bool colCentral = Enumerable.Range(0, Tabla.Filas)
            .Select(fila => Tabla.IndiceDe(fila, centro))
            .All(indices.Contains);

        return filaCentral && colCentral;
    }

    private static bool TieneCruzita(HashSet<int> indices)
    {
        // Busca cualquier "+" de 5 casillas (centro + 4 adyacentes)
        for (int f = 1; f < Tabla.Filas - 1; f++)
        {
            for (int c = 1; c < Tabla.Columnas - 1; c++)
            {
                var plus = new[]
                {
                    Tabla.IndiceDe(f,     c),     // centro
                    Tabla.IndiceDe(f - 1, c),     // arriba
                    Tabla.IndiceDe(f + 1, c),     // abajo
                    Tabla.IndiceDe(f,     c - 1), // izquierda
                    Tabla.IndiceDe(f,     c + 1), // derecha
                };

                if (plus.All(indices.Contains)) return true;
            }
        }
        return false;
    }

    private static bool TieneTablaLlena(HashSet<int> indices)
        => indices.Count == Tabla.TotalCasillas;


    private static HashSet<int> ObtenerIndicesMarcados(Tabla tabla, IReadOnlySet<int> marcadas)
    {
        var resultado = new HashSet<int>();

        for (int f = 0; f < Tabla.Filas; f++)
            for (int c = 0; c < Tabla.Columnas; c++)
                if (tabla.Casillas[f, c] != null && marcadas.Contains(tabla.Casillas[f, c].Numero))
                    resultado.Add(Tabla.IndiceDe(f, c));

        return resultado;
    }
}
