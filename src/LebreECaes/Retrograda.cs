namespace Conde.LebreECaes;

/// <summary>
/// Analise retrograda de todas as posicoes: comeca pelas terminais e vai resolvendo, rodada
/// a rodada, as posicoes cujo valor ja decorre dos sucessores. Ganha quem tem um lance para
/// uma posicao perdida do outro; perde quem so tem lances para posicoes ganhas do outro.
/// O que sobra sem valor no fim e empate (so acontece sem limite de verticais: o jogo pode
/// girar para sempre). Junto com o valor sai a distancia: em quantos lances (meios-lances)
/// o vencedor fecha, jogando o mais rapido possivel, e o perdedor resistindo o maximo.
/// </summary>
public sealed class Retrograda
{
    public Regras Regras { get; }
    readonly int _camadas;                 // valores possiveis de Verticais
    readonly sbyte[] _valor;               // +1 ganha quem joga, -1 perde, 0 empate
    readonly short[] _dist;

    public int Estados => _valor.Length;
    public int Rodadas { get; }

    public Retrograda(Regras r)
    {
        Regras = r;
        _camadas = r.TemLimite ? r.LimiteVertical + 1 : 1;
        int n = Tabuleiro.Pontos * 2048 * 2 * _camadas;
        _valor = new sbyte[n];
        _dist = new short[n];
        var resolvido = new bool[n];
        var validas = new List<(int idx, Posicao p, int[] sucessores)>();

        foreach (var p in TodasPosicoes())
        {
            int i = Indice(p);
            var fim = Jogo.Terminal(p, r);
            if (fim != Fim.Nenhum)
            {
                bool ganhaQuemJoga = (fim == Fim.Caes) == p.VezDosCaes;
                _valor[i] = (sbyte)(ganhaQuemJoga ? 1 : -1);
                resolvido[i] = true;
                continue;
            }
            validas.Add((i, p, Jogo.Lances(p, r).Select(Indice).ToArray()));
        }

        // Rodadas SINCRONAS: tudo que se resolve numa rodada so vale para a proxima.
        // Resolver no mesmo vetor que se le deixava uma posicao virar "ganha" por um sucessor
        // perdido de distancia maior antes de o de distancia menor ficar pronto na mesma rodada.
        int rodadas = 0;
        bool mudou = true;
        var novas = new List<(int i, sbyte v, short d)>();
        while (mudou)
        {
            mudou = false;
            rodadas++;
            novas.Clear();
            foreach (var (i, _, suc) in validas)
            {
                if (resolvido[i]) continue;
                int melhorGanho = int.MaxValue, piorPerda = 0;
                bool todosGanhos = true;
                foreach (int s in suc)
                {
                    if (!resolvido[s]) { todosGanhos = false; continue; }
                    if (_valor[s] == -1) melhorGanho = Math.Min(melhorGanho, _dist[s] + 1);
                    else piorPerda = Math.Max(piorPerda, _dist[s] + 1);
                    if (_valor[s] != 1) todosGanhos = false;
                }
                if (melhorGanho != int.MaxValue) novas.Add((i, 1, (short)melhorGanho));
                else if (todosGanhos) novas.Add((i, -1, (short)piorPerda));
            }
            foreach (var (i, v, d) in novas)
            {
                _valor[i] = v; _dist[i] = d; resolvido[i] = true; mudou = true;
            }
        }
        Rodadas = rodadas;
    }

    /// <summary>
    /// Todas as posicoes com a lebre fora dos caes e tres caes, nas duas vezes e em toda
    /// contagem de verticais. Nem todas sao alcancaveis do inicio: <see cref="Medidas"/> separa.
    /// </summary>
    public IEnumerable<Posicao> TodasPosicoes()
    {
        for (int l = 0; l < Tabuleiro.Pontos; l++)
            for (int m = 0; m < 2048; m++)
            {
                if (System.Numerics.BitOperations.PopCount((uint)m) != 3 || (m >> l & 1) != 0) continue;
                for (int v = 0; v < _camadas; v++)
                {
                    // com a vez da lebre, a contagem vem do ultimo lance dos caes;
                    // com a vez dos caes, idem (a lebre nao zera nem soma)
                    yield return new Posicao(l, m, true, v);
                    yield return new Posicao(l, m, false, v);
                }
            }
    }

    int Indice(Posicao p) => ((p.Lebre * 2048 + p.Caes) * 2 + (p.VezDosCaes ? 1 : 0)) * _camadas + p.Verticais;

    /// <summary>Quem ganha a partir de p com jogo perfeito, e em quantos meios-lances (0 = empate).</summary>
    public (Fim vencedor, int lances) Valor(Posicao p)
    {
        int i = Indice(p);
        if (_valor[i] == 0) return (Fim.Nenhum, 0);
        bool ganhaQuemJoga = _valor[i] == 1;
        bool caes = ganhaQuemJoga == p.VezDosCaes;
        return (caes ? Fim.Caes : Fim.Lebre, _dist[i]);
    }
}
