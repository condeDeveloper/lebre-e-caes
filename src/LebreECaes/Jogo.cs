namespace Conde.LebreECaes;

/// <summary>
/// As regras, como estao no artigo "Hare games" da Wikipedia (secao Hare and Hounds):
/// tres caes e uma lebre; cada lance move uma peca um passo por uma ligacao, para um
/// ponto vazio; os caes nunca andam para tras (so para a frente, na diagonal para a frente
/// ou na vertical); a lebre anda para qualquer lado. Os caes ganham se a lebre, na vez
/// dela, nao tiver lance. A lebre ganha se ficar atras de todos os caes (x menor que o
/// de todos) ou se os caes fizerem <see cref="Regras.LimiteVertical"/> lances verticais
/// seguidos ("enrolar").
/// </summary>
public readonly record struct Regras(int LimiteVertical)
{
    /// <summary>A regra do artigo: dez lances verticais seguidos e a lebre ganha.</summary>
    public static readonly Regras Padrao = new(10);

    /// <summary>Sem limite: enrolar e permitido, e o jogo pode nao terminar.</summary>
    public static readonly Regras SemLimite = new(0);

    public bool TemLimite => LimiteVertical > 0;
}

/// <summary>Uma posicao: onde esta a lebre, a mascara dos caes, de quem e a vez e quantos verticais seguidos.</summary>
public readonly record struct Posicao(int Lebre, int Caes, bool VezDosCaes, int Verticais)
{
    public static Posicao Inicial(bool caesComecam = true) =>
        new(Tabuleiro.Indice(2, 0),
            (1 << Tabuleiro.Indice(-2, 0)) | (1 << Tabuleiro.Indice(-1, -1)) | (1 << Tabuleiro.Indice(-1, 1)),
            caesComecam, 0);
}

public enum Fim { Nenhum, Caes, Lebre }

public static class Jogo
{
    /// <summary>A lebre ja esta atras de todos os caes?</summary>
    public static bool Escapou(Posicao p)
    {
        int xl = Tabuleiro.Coord[p.Lebre].x;
        for (int i = 0; i < Tabuleiro.Pontos; i++)
            if ((p.Caes >> i & 1) != 0 && Tabuleiro.Coord[i].x <= xl) return false;
        return true;
    }

    /// <summary>
    /// O resultado imediato, sem olhar adiante. Os caes sem lance na vez deles perdem
    /// (o artigo nao diz; <see cref="Medidas"/> conta quantas vezes isso aparece).
    /// </summary>
    public static Fim Terminal(Posicao p, Regras r)
    {
        if (Escapou(p)) return Fim.Lebre;
        if (r.TemLimite && p.Verticais >= r.LimiteVertical) return Fim.Lebre;
        if (!Lances(p, r).Any()) return p.VezDosCaes ? Fim.Lebre : Fim.Caes;
        return Fim.Nenhum;
    }

    public static IEnumerable<Posicao> Lances(Posicao p, Regras r)
    {
        int ocupado = p.Caes | (1 << p.Lebre);
        if (!p.VezDosCaes)
        {
            foreach (int v in Tabuleiro.Vizinhos[p.Lebre])
                if ((ocupado >> v & 1) == 0)
                    yield return p with { Lebre = v, VezDosCaes = true };
            yield break;
        }
        for (int c = 0; c < Tabuleiro.Pontos; c++)
        {
            if ((p.Caes >> c & 1) == 0) continue;
            foreach (int v in Tabuleiro.Vizinhos[c])
            {
                if ((ocupado >> v & 1) != 0) continue;
                int dx = Tabuleiro.Coord[v].x - Tabuleiro.Coord[c].x;
                if (dx < 0) continue;   // para tras, nunca
                int verticais = dx == 0 ? p.Verticais + 1 : 0;
                if (!r.TemLimite) verticais = 0;
                yield return new Posicao(p.Lebre, p.Caes & ~(1 << c) | (1 << v), false, verticais);
            }
        }
    }
}
