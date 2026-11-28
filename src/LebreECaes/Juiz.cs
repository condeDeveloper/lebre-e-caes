namespace Conde.LebreECaes;

/// <summary>
/// O juiz nao usa <see cref="Tabuleiro"/>, <see cref="Jogo"/> nem <see cref="Retrograda"/>.
/// O tabuleiro dele sai do proprio desenho publicado (o caminho SVG de
/// commons.wikimedia.org/wiki/File:Hare_and_hounds.svg), quebrado em ligacoes nos pontos da
/// grade; o jogo e resolvido por minimax com memoria, de cima para baixo. So funciona com
/// limite de verticais (sem limite o jogo pode girar e a recursao nao termina).
/// </summary>
public sealed class Juiz
{
    /// <summary>O atributo d do caminho do tabuleiro, copiado do arquivo SVG.</summary>
    public const string CaminhoSvg =
        "M -400,0 L -200,-200 L 200,200 L 400,0 L 200,-200 L -200,200 Z H 400 " +
        "M 0,-200 H 200 V 0 V 200 H 0 H -200 V 0 V -200 Z V 0 V 200";

    public readonly List<(int x, int y)> Pontos = new();
    public readonly HashSet<(int, int)> Ligacoes = new();   // pares de indices, menor primeiro
    readonly List<int>[] _viz;
    readonly int _limite;
    readonly Dictionary<(int lebre, int caes, bool vezCaes, int vert), (bool caesGanham, int lances)> _memo = new();

    public Juiz(int limiteVertical)
    {
        if (limiteVertical <= 0) throw new ArgumentException("o juiz precisa de limite");
        _limite = limiteVertical;
        LeCaminho();
        _viz = Pontos.Select(_ => new List<int>()).ToArray();
        foreach (var (a, b) in Ligacoes) { _viz[a].Add(b); _viz[b].Add(a); }
    }

    void LeCaminho()
    {
        var t = CaminhoSvg.Replace(",", " ").Split(' ', StringSplitOptions.RemoveEmptyEntries);
        (int x, int y) atual = (0, 0), inicio = (0, 0);
        var segmentos = new List<((int, int) de, (int, int) ate)>();
        for (int i = 0; i < t.Length;)
        {
            string c = t[i++];
            switch (c)
            {
                case "M": atual = inicio = (int.Parse(t[i]), int.Parse(t[i + 1])); i += 2; break;
                case "L": { var p = (int.Parse(t[i]), int.Parse(t[i + 1])); i += 2; segmentos.Add((atual, p)); atual = p; break; }
                case "H": { var p = (int.Parse(t[i++]), atual.y); segmentos.Add((atual, p)); atual = p; break; }
                case "V": { var p = (atual.x, int.Parse(t[i++])); segmentos.Add((atual, p)); atual = p; break; }
                case "Z": segmentos.Add((atual, inicio)); atual = inicio; break;
                default: throw new FormatException(c);
            }
        }
        // os pontos do tabuleiro sao as pontas dos segmentos; cada segmento liga, em ordem,
        // os pontos do tabuleiro que estao sobre ele
        var pontos = segmentos.SelectMany(s => new[] { s.de, s.ate }).Distinct().OrderBy(p => p.Item1).ThenBy(p => p.Item2).ToList();
        Pontos.AddRange(pontos);
        foreach (var (de, ate) in segmentos)
        {
            var sobre = pontos.Where(p => NoSegmento(p, de, ate))
                              .OrderBy(p => Math.Abs(p.Item1 - de.Item1) + Math.Abs(p.Item2 - de.Item2)).ToList();
            for (int k = 0; k + 1 < sobre.Count; k++)
            {
                int a = pontos.IndexOf(sobre[k]), b = pontos.IndexOf(sobre[k + 1]);
                if (a != b) Ligacoes.Add((Math.Min(a, b), Math.Max(a, b)));
            }
        }
    }

    static bool NoSegmento((int x, int y) p, (int x, int y) a, (int x, int y) b)
    {
        long cruz = (long)(b.x - a.x) * (p.y - a.y) - (long)(b.y - a.y) * (p.x - a.x);
        return cruz == 0 && Math.Min(a.x, b.x) <= p.x && p.x <= Math.Max(a.x, b.x)
                         && Math.Min(a.y, b.y) <= p.y && p.y <= Math.Max(a.y, b.y);
    }

    public int Ponto(int x, int y) => Pontos.IndexOf((x * 200, y * 200));

    /// <summary>Quem ganha (true = caes) e em quantos meios-lances, com jogo perfeito.</summary>
    public (bool caesGanham, int lances) Resolve(int lebre, int caes, bool vezCaes, int vert)
    {
        var chave = (lebre, caes, vezCaes, vert);
        if (_memo.TryGetValue(chave, out var r)) return r;

        // a lebre atras de todos os caes: escapou
        if (Enumerable.Range(0, Pontos.Count).Where(i => (caes >> i & 1) == 1).All(i => Pontos[i].x > Pontos[lebre].x))
            return _memo[chave] = (false, 0);
        if (vert >= _limite) return _memo[chave] = (false, 0);

        var filhos = new List<(bool caesGanham, int lances)>();
        int ocupado = caes | 1 << lebre;
        if (vezCaes)
        {
            for (int c = 0; c < Pontos.Count; c++)
                if ((caes >> c & 1) == 1)
                    foreach (int d in _viz[c])
                        if ((ocupado >> d & 1) == 0 && Pontos[d].x >= Pontos[c].x)
                            filhos.Add(Resolve(lebre, caes ^ (1 << c) ^ (1 << d), false,
                                               Pontos[d].x == Pontos[c].x ? vert + 1 : 0));
            if (filhos.Count == 0) return _memo[chave] = (false, 0);
            var bons = filhos.Where(f => f.caesGanham).ToList();
            r = bons.Count > 0 ? (true, bons.Min(f => f.lances) + 1) : (false, filhos.Max(f => f.lances) + 1);
        }
        else
        {
            foreach (int d in _viz[lebre])
                if ((ocupado >> d & 1) == 0)
                    filhos.Add(Resolve(d, caes, true, vert));
            if (filhos.Count == 0) return _memo[chave] = (true, 0);
            var bons = filhos.Where(f => !f.caesGanham).ToList();
            r = bons.Count > 0 ? (false, bons.Min(f => f.lances) + 1) : (true, filhos.Max(f => f.lances) + 1);
        }
        return _memo[chave] = r;
    }
}
