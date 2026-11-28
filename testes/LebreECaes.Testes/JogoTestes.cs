using Conde.LebreECaes;

namespace Conde.LebreECaes.Testes;

public class JogoTestes
{
    [Fact]
    public void O_tabuleiro_tem_11_pontos_e_22_ligacoes()
    {
        Assert.Equal(11, Tabuleiro.Coord.Length);
        Assert.Equal(22, Tabuleiro.Ligacoes.Length);
        Assert.Equal(22, Tabuleiro.Ligacoes.Select(l => (Math.Min(l.a, l.b), Math.Max(l.a, l.b))).Distinct().Count());
    }

    [Fact]
    public void O_centro_tem_8_vizinhos_e_as_pontas_3()
    {
        Assert.Equal(8, Tabuleiro.Vizinhos[Tabuleiro.Indice(0, 0)].Length);
        Assert.Equal(3, Tabuleiro.Vizinhos[Tabuleiro.Indice(-2, 0)].Length);
        Assert.Equal(3, Tabuleiro.Vizinhos[Tabuleiro.Indice(2, 0)].Length);
        // o meio de cima so tem a linha e a coluna: nenhuma diagonal passa por ele
        Assert.Equal(3, Tabuleiro.Vizinhos[Tabuleiro.Indice(0, -1)].Length);
    }

    [Fact]
    public void O_tabuleiro_do_codigo_e_o_do_SVG()
    {
        var j = new Juiz(10);
        Assert.Equal(11, j.Pontos.Count);
        var doCodigo = Tabuleiro.Ligacoes.Select(l =>
        {
            int a = j.Ponto(Tabuleiro.Coord[l.a].x, Tabuleiro.Coord[l.a].y);
            int b = j.Ponto(Tabuleiro.Coord[l.b].x, Tabuleiro.Coord[l.b].y);
            return (Math.Min(a, b), Math.Max(a, b));
        });
        Assert.True(j.Ligacoes.SetEquals(doCodigo));
    }

    [Fact]
    public void Os_caes_nunca_andam_para_tras()
    {
        var p = Posicao.Inicial();
        foreach (var f in Jogo.Lances(p, Regras.Padrao))
        {
            int antes = Enumerable.Range(0, 11).Where(i => (p.Caes >> i & 1) == 1).Sum(i => Tabuleiro.Coord[i].x);
            int depois = Enumerable.Range(0, 11).Where(i => (f.Caes >> i & 1) == 1).Sum(i => Tabuleiro.Coord[i].x);
            Assert.True(depois >= antes);
        }
    }

    [Fact]
    public void Lance_vertical_soma_e_lance_para_a_frente_zera()
    {
        int caes = (1 << Tabuleiro.Indice(-1, -1)) | (1 << Tabuleiro.Indice(-1, 1)) | (1 << Tabuleiro.Indice(0, 0));
        var p = new Posicao(Tabuleiro.Indice(2, 0), caes, true, 4);
        var lances = Jogo.Lances(p, Regras.Padrao).ToList();
        // o cao de (-1,-1) descendo para (-1,0) e vertical
        Assert.Contains(lances, f => f.Verticais == 5 && (f.Caes >> Tabuleiro.Indice(-1, 0) & 1) == 1);
        Assert.Contains(lances, f => f.Verticais == 0);   // e um para a frente zera
    }

    [Fact]
    public void A_lebre_atras_de_todos_os_caes_escapou()
    {
        int caes = (1 << Tabuleiro.Indice(0, -1)) | (1 << Tabuleiro.Indice(0, 1)) | (1 << Tabuleiro.Indice(1, 0));
        Assert.True(Jogo.Escapou(new Posicao(Tabuleiro.Indice(-1, 0), caes, true, 0)));
        // na mesma coluna de um cao ainda nao passou
        Assert.False(Jogo.Escapou(new Posicao(Tabuleiro.Indice(0, 0), caes, true, 0)));
    }

    [Fact]
    public void Dez_verticais_seguidos_e_a_lebre_ganha()
    {
        var p = Posicao.Inicial() with { VezDosCaes = false, Verticais = 10 };
        Assert.Equal(Fim.Lebre, Jogo.Terminal(p, Regras.Padrao));
        Assert.Equal(Fim.Nenhum, Jogo.Terminal(p with { Verticais = 9 }, Regras.Padrao));
    }

    [Fact]
    public void O_juiz_recusa_jogo_sem_limite()
    {
        Assert.Throws<ArgumentException>(() => new Juiz(0));
    }
}
