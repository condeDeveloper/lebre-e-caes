namespace Conde.LebreECaes;

/// <summary>
/// O tabuleiro de 11 pontos do jogo militar frances (lebre e caes): uma grade 3 por 3
/// com uma ponta a esquerda e outra a direita. Coordenadas: x de -2 a 2 (esquerda para a
/// direita), y de -1 a 1 (cima para baixo).
///
///          1 --- 4 --- 7
///        / |  \  |  /  |  \
///      0 - 2 --- 5 --- 8 - 10
///        \ |  /  |  \  |  /
///          3 --- 6 --- 9
///
/// As diagonais ficam so no X do centro (1-5-9 e 3-5-7) e nas quatro ligacoes das pontas.
/// </summary>
public static class Tabuleiro
{
    public const int Pontos = 11;

    public static readonly (int x, int y)[] Coord =
    {
        (-2, 0),
        (-1, -1), (-1, 0), (-1, 1),
        (0, -1), (0, 0), (0, 1),
        (1, -1), (1, 0), (1, 1),
        (2, 0),
    };

    /// <summary>As 22 ligacoes, uma vez cada.</summary>
    public static readonly (int a, int b)[] Ligacoes =
    {
        // a linha do meio, de ponta a ponta
        (0, 2), (2, 5), (5, 8), (8, 10),
        // linhas de cima e de baixo
        (1, 4), (4, 7), (3, 6), (6, 9),
        // as tres colunas
        (1, 2), (2, 3), (4, 5), (5, 6), (7, 8), (8, 9),
        // o X do centro
        (1, 5), (5, 9), (3, 5), (5, 7),
        // as pontas
        (0, 1), (0, 3), (10, 7), (10, 9),
    };

    public static readonly int[][] Vizinhos = MontaVizinhos();

    static int[][] MontaVizinhos()
    {
        var v = Enumerable.Range(0, Pontos).Select(_ => new List<int>()).ToArray();
        foreach (var (a, b) in Ligacoes) { v[a].Add(b); v[b].Add(a); }
        return v.Select(l => l.OrderBy(x => x).ToArray()).ToArray();
    }

    public static int Indice(int x, int y) => Array.IndexOf(Coord, (x, y));
}
