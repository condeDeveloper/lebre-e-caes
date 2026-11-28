using System.Diagnostics;
using Conde.LebreECaes;

if (args.Length == 0)
{
    Console.WriteLine("medidor <inicio|solta|empate|posicoes|juiz|tudo>");
    return 1;
}

var relogio = Stopwatch.StartNew();
bool falhou = false;
switch (args[0])
{
    case "inicio": Inicio(); break;
    case "solta": Solta(); break;
    case "empate": Empate(); break;
    case "posicoes": Posicoes(); break;
    case "juiz": JuizContraRetrograda(); break;
    case "tudo": Inicio(); Solta(); Empate(); Posicoes(); JuizContraRetrograda(); break;
    default:
        Console.WriteLine($"nao conheco '{args[0]}'");
        return 1;
}
Console.WriteLine($"({relogio.Elapsed.TotalSeconds:F1} s)");
return falhou ? 1 : 0;

static string Nome(Fim f) => f switch { Fim.Caes => "caes", Fim.Lebre => "lebre", _ => "empate" };

void Inicio()
{
    Console.WriteLine("posicao inicial (caes em 0, 1 e 3; lebre em 10), regra do artigo (10 verticais)");
    foreach (bool caes in new[] { true, false })
    {
        var (v, d) = Medidas.Inicio(caes, Regras.Padrao);
        Console.WriteLine($"  {(caes ? "caes comecam" : "lebre comeca")}: ganham os/a {Nome(v)}, em {d} meios-lances");
    }
}

void Solta()
{
    Console.WriteLine("caes no lugar de sempre, lebre posta em cada ponto livre (regra do artigo)");
    Console.WriteLine("ponto  (x,y)    caes comecam       lebre comeca");
    foreach (var s in Medidas.LebreSolta(Regras.Padrao))
        Console.WriteLine($"{s.Ponto,5}  ({s.X,2},{s.Y,2})  {Nome(s.CaesComecam),-6} em {s.LancesCaes,3}   {Nome(s.LebreComeca),-6} em {s.LancesLebre,3}");
}

void Empate()
{
    Console.WriteLine("da posicao inicial, caes comecando, para cada limite de verticais seguidos");
    Console.WriteLine("limite   vencedor   meios-lances");
    foreach (var (k, v, d) in Medidas.Limites(1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 15, 20, 0))
        Console.WriteLine($"{(k == 0 ? "sem" : k.ToString()),6}   {Nome(v),-8}   {d,5}");
}

void Posicoes()
{
    foreach (int k in new[] { 10, 0 })
    {
        var c = Medidas.Posicoes(new Regras(k));
        Console.WriteLine($"limite {(k == 0 ? "nenhum" : k.ToString())}: {c.Todas:N0} posicoes no total, {c.Alcancaveis:N0} alcancaveis do inicio");
        Console.WriteLine($"   caes ganham {c.CaesGanham:N0}, lebre ganha {c.LebreGanha:N0}, empate {c.Empates:N0}");
        Console.WriteLine($"   caes sem lance na vez deles: {c.CaesSemLance}; a partida perfeita mais longa: {c.MaiorPartida} meios-lances");
    }
}

void JuizContraRetrograda()
{
    var j = new Juiz(10);
    Console.WriteLine($"o juiz leu do SVG {j.Pontos.Count} pontos e {j.Ligacoes.Count} ligacoes; o tabuleiro do codigo tem {Tabuleiro.Pontos} e {Tabuleiro.Ligacoes.Length}");
    bool iguais = j.Ligacoes.SetEquals(Tabuleiro.Ligacoes.Select(l =>
    {
        int a = j.Ponto(Tabuleiro.Coord[l.a].x, Tabuleiro.Coord[l.a].y), b = j.Ponto(Tabuleiro.Coord[l.b].x, Tabuleiro.Coord[l.b].y);
        return (Math.Min(a, b), Math.Max(a, b));
    }));
    if (!iguais) falhou = true;
    Console.WriteLine($"as ligacoes {(iguais ? "sao as mesmas" : "NAO BATEM")}");
    Console.WriteLine("limite   posicoes conferidas   divergencias (vencedor ou distancia)");
    foreach (int k in new[] { 1, 2, 3, 5, 10, 12 })
    {
        var (c, d) = Medidas.Juiz(k);
        if (d != 0) falhou = true;
        Console.WriteLine($"{k,6}   {c,19:N0}   {d,12}");
    }
}
