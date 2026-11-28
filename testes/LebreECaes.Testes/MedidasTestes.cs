using Conde.LebreECaes;

namespace Conde.LebreECaes.Testes;

/// <summary>Todo numero do README esta preso aqui. Os valores sairam do medidor.</summary>
public class MedidasTestes
{
    [Fact]
    public void Da_posicao_inicial_os_caes_ganham_comecando_ou_nao()
    {
        Assert.Equal((Fim.Caes, 23), Medidas.Inicio(true, Regras.Padrao));
        Assert.Equal((Fim.Caes, 24), Medidas.Inicio(false, Regras.Padrao));
    }

    // ponto, caes comecam (lances), lebre comeca (lances); os caes ganham em todos
    [Theory]
    [InlineData(2, 27, 24)]
    [InlineData(4, 23, 24)]
    [InlineData(5, 23, 28)]
    [InlineData(6, 23, 24)]
    [InlineData(7, 23, 24)]
    [InlineData(8, 23, 24)]
    [InlineData(9, 23, 24)]
    [InlineData(10, 23, 24)]
    public void A_lebre_solta_perde_em_qualquer_ponto(int ponto, int lancesCaes, int lancesLebre)
    {
        var s = Medidas.LebreSolta(Regras.Padrao).Single(x => x.Ponto == ponto);
        Assert.Equal(Fim.Caes, s.CaesComecam);
        Assert.Equal(Fim.Caes, s.LebreComeca);
        Assert.Equal(lancesCaes, s.LancesCaes);
        Assert.Equal(lancesLebre, s.LancesLebre);
    }

    [Fact]
    public void A_lebre_solta_tem_oito_pontos_livres()
    {
        Assert.Equal(8, Medidas.LebreSolta(Regras.Padrao).Count);
    }

    [Theory]
    [InlineData(1, Fim.Lebre, 16)]
    [InlineData(2, Fim.Lebre, 25)]
    [InlineData(3, Fim.Lebre, 34)]
    [InlineData(4, Fim.Caes, 23)]
    [InlineData(5, Fim.Caes, 23)]
    [InlineData(10, Fim.Caes, 23)]
    [InlineData(20, Fim.Caes, 23)]
    [InlineData(0, Fim.Caes, 23)]
    public void O_limite_de_verticais_so_importa_ate_3(int limite, Fim vencedor, int lances)
    {
        Assert.Equal((limite, vencedor, lances), Medidas.Limites(limite).Single());
    }

    [Fact]
    public void Do_4_ao_20_e_sem_limite_a_partida_perfeita_e_a_mesma()
    {
        var l = Medidas.Limites(4, 5, 6, 7, 8, 9, 10, 11, 12, 15, 20, 0);
        Assert.All(l, x => Assert.Equal((Fim.Caes, 23), (x.vencedor, x.lances)));
    }

    [Fact]
    public void As_posicoes_com_a_regra_do_artigo()
    {
        var c = Medidas.Posicoes(Regras.Padrao);
        Assert.Equal(29_040, c.Todas);
        Assert.Equal(23_246, c.Alcancaveis);
        Assert.Equal(3_722, c.CaesGanham);
        Assert.Equal(19_524, c.LebreGanha);
        Assert.Equal(0, c.Empates);
        Assert.Equal(0, c.CaesSemLance);
        Assert.Equal(88, c.MaiorPartida);
    }

    [Fact]
    public void Sem_limite_aparecem_empates()
    {
        var c = Medidas.Posicoes(Regras.SemLimite);
        Assert.Equal(2_640, c.Todas);
        Assert.Equal(2_396, c.Alcancaveis);
        Assert.Equal(435, c.CaesGanham);
        Assert.Equal(1_418, c.LebreGanha);
        Assert.Equal(543, c.Empates);
        Assert.Equal(0, c.CaesSemLance);
        Assert.Equal(28, c.MaiorPartida);
    }
}
