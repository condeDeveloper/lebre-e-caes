using Conde.LebreECaes;

namespace Conde.LebreECaes.Testes;

public class JuizTestes
{
    [Theory]
    [InlineData(1, 5_280)]
    [InlineData(2, 7_920)]
    [InlineData(3, 10_560)]
    [InlineData(5, 15_840)]
    [InlineData(10, 29_040)]
    [InlineData(12, 34_320)]
    public void A_retrograda_e_o_minimax_concordam_em_toda_posicao(int limite, int posicoes)
    {
        Assert.Equal((posicoes, 0), Medidas.Juiz(limite));
    }

    [Fact]
    public void O_juiz_concorda_na_posicao_inicial()
    {
        var j = new Juiz(10);
        var p = Posicao.Inicial();
        int caes = 0;
        for (int i = 0; i < 11; i++)
            if ((p.Caes >> i & 1) == 1) caes |= 1 << j.Ponto(Tabuleiro.Coord[i].x, Tabuleiro.Coord[i].y);
        Assert.Equal((true, 23), j.Resolve(j.Ponto(2, 0), caes, true, 0));
    }
}
