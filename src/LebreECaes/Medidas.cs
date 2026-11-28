namespace Conde.LebreECaes;

/// <summary>Tudo que o README afirma sai daqui, e o MedidasTestes prende.</summary>
public static class Medidas
{
    static readonly Dictionary<int, Retrograda> _cache = new();

    public static Retrograda Resolver(Regras r)
    {
        lock (_cache)
        {
            if (!_cache.TryGetValue(r.LimiteVertical, out var s))
                _cache[r.LimiteVertical] = s = new Retrograda(r);
            return s;
        }
    }

    /// <summary>A posicao inicial do artigo, com os caes ou a lebre comecando.</summary>
    public static (Fim vencedor, int lances) Inicio(bool caesComecam, Regras r) =>
        Resolver(r).Valor(Posicao.Inicial(caesComecam));

    public record Solta(int Ponto, int X, int Y, Fim CaesComecam, int LancesCaes, Fim LebreComeca, int LancesLebre);

    /// <summary>Caes no lugar de sempre e a lebre posta em cada um dos 8 pontos livres.</summary>
    public static IReadOnlyList<Solta> LebreSolta(Regras r)
    {
        var s = Resolver(r);
        int caes = Posicao.Inicial().Caes;
        var saida = new List<Solta>();
        for (int l = 0; l < Tabuleiro.Pontos; l++)
        {
            if ((caes >> l & 1) != 0) continue;
            var (v1, d1) = s.Valor(new Posicao(l, caes, true, 0));
            var (v2, d2) = s.Valor(new Posicao(l, caes, false, 0));
            saida.Add(new Solta(l, Tabuleiro.Coord[l].x, Tabuleiro.Coord[l].y, v1, d1, v2, d2));
        }
        return saida;
    }

    /// <summary>Da posicao inicial, com os caes comecando: quem ganha para cada limite de verticais (0 = sem limite).</summary>
    public static IReadOnlyList<(int limite, Fim vencedor, int lances)> Limites(params int[] limites) =>
        limites.Select(k => { var (v, d) = Inicio(true, new Regras(k)); return (k, v, d); }).ToList();

    public record Contagem(int Todas, int Alcancaveis, int CaesGanham, int LebreGanha, int Empates,
                           int CaesSemLance, int MaiorPartida);

    /// <summary>
    /// As posicoes alcancaveis a partir do inicio (caes comecando), por busca em largura nos
    /// lances legais, e quem ganha cada uma. "CaesSemLance": posicoes alcancaveis em que os
    /// caes, na vez deles, nao tem lance (a regra do artigo nao cobre; aqui a lebre ganha).
    /// </summary>
    public static Contagem Posicoes(Regras r)
    {
        var s = Resolver(r);
        var vistas = new HashSet<Posicao> { Posicao.Inicial() };
        var fila = new Queue<Posicao>(vistas);
        int caes = 0, lebre = 0, empate = 0, semLance = 0, maior = 0;
        while (fila.Count > 0)
        {
            var p = fila.Dequeue();
            var (v, d) = s.Valor(p);
            if (v == Fim.Caes) caes++; else if (v == Fim.Lebre) lebre++; else empate++;
            maior = Math.Max(maior, d);
            if (Jogo.Escapou(p) || (r.TemLimite && p.Verticais >= r.LimiteVertical)) continue;
            var filhos = Jogo.Lances(p, r).ToList();
            if (filhos.Count == 0 && p.VezDosCaes) semLance++;
            foreach (var f in filhos)
                if (vistas.Add(f)) fila.Enqueue(f);
        }
        int todas = s.TodasPosicoes().Count();
        return new Contagem(todas, vistas.Count, caes, lebre, empate, semLance, maior);
    }

    /// <summary>Quantas posicoes (de todas, nao so as alcancaveis) a retrograda e o juiz dao diferente.</summary>
    public static (int conferidas, int divergencias) Juiz(int limite)
    {
        var r = new Regras(limite);
        var s = Resolver(r);
        var j = new Juiz(limite);
        int conf = 0, div = 0;
        foreach (var p in s.TodasPosicoes())
        {
            var (v, d) = s.Valor(p);
            var c = Tabuleiro.Coord;
            int lebre = j.Ponto(c[p.Lebre].x, c[p.Lebre].y), caes = 0;
            for (int i = 0; i < Tabuleiro.Pontos; i++)
                if ((p.Caes >> i & 1) != 0) caes |= 1 << j.Ponto(c[i].x, c[i].y);
            var (caesGanham, lances) = j.Resolve(lebre, caes, p.VezDosCaes, p.Verticais);
            conf++;
            if ((v == Fim.Caes) != caesGanham || d != lances) div++;
        }
        return (conf, div);
    }
}
