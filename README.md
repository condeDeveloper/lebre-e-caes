# Lebre e cães

O jogo militar francês do século XIX, *le jeu militaire*, também chamado de *hare
and hounds*. Três cães tentam encurralar uma lebre num tabuleiro de 11 pontos:

```
         1 --- 4 --- 7
       / |  \  |  /  |  \
     0 - 2 --- 5 --- 8 - 10
       \ |  /  |  \  |  /
         3 --- 6 --- 9
```

As regras e o tabuleiro vêm do artigo "Hare games" da Wikipedia e do desenho
publicado no Wikimedia Commons (`File:Hare_and_hounds.svg`):

- Os cães começam em 0, 1 e 3; a lebre, em 10. Cada lance move uma peça um passo
  por uma ligação, até um ponto vazio.
- Os cães **nunca andam para trás**: só para a frente, na diagonal para a frente
  ou na vertical. A lebre anda para qualquer lado.
- Os cães ganham se a lebre, na vez dela, não tiver lance.
- A lebre ganha se passar todos os cães (ficar com `x` menor que o de todos) ou se
  os cães fizerem **10 lances verticais seguidos** ("enrolar").

Frederik Schuh mostrou que os cães ganham. Este repositório resolve
**todas as posições** do jogo, com a regra dos 10 e com qualquer outro limite,
por dois caminhos independentes.

## Como rodar

```bash
dotnet test testes/LebreECaes.Testes/LebreECaes.Testes.csproj -c Release
dotnet run --project ferramentas/Medidor/Medidor.csproj -c Release -- inicio
dotnet run --project ferramentas/Medidor/Medidor.csproj -c Release -- solta
dotnet run --project ferramentas/Medidor/Medidor.csproj -c Release -- empate
dotnet run --project ferramentas/Medidor/Medidor.csproj -c Release -- posicoes
dotnet run --project ferramentas/Medidor/Medidor.csproj -c Release -- juiz
```

## Os dois resolvedores

- **`Retrograda`** parte das posições finais e resolve de trás para frente, em
  rodadas síncronas, todas as posições: a lebre em qualquer ponto, os cães em
  qualquer trio, as duas vezes e cada contagem de verticais. Junto com o vencedor
  sai a distância: em quantos meios-lances o vencedor fecha, com o perdedor
  resistindo o máximo. O que sobra sem valor é empate, e só existe quando não há
  limite de verticais.
- **`Juiz`** não usa nada disso. O tabuleiro dele sai do **atributo `d` do SVG**
  publicado, quebrado em ligações nos pontos da grade. As regras são reescritas, e
  o jogo é resolvido por minimax com memória, de cima para baixo.

```
o juiz leu do SVG 11 pontos e 22 ligacoes; o tabuleiro do codigo tem 11 e 22
as ligacoes sao as mesmas
limite   posicoes conferidas   divergencias (vencedor ou distancia)
     1                 5.280              0
     2                 7.920              0
     3                10.560              0
     5                15.840              0
    10                29.040              0
    12                34.320              0
```

## A lebre solta

Os cães no lugar de sempre e a lebre posta em cada ponto livre, com a regra dos
10:

```
ponto  (x,y)    caes comecam       lebre comeca
    2  (-1, 0)  caes   em  27      caes   em  24
    4  ( 0,-1)  caes   em  23      caes   em  24
    5  ( 0, 0)  caes   em  23      caes   em  28
    6  ( 0, 1)  caes   em  23      caes   em  24
    7  ( 1,-1)  caes   em  23      caes   em  24
    8  ( 1, 0)  caes   em  23      caes   em  24
    9  ( 1, 1)  caes   em  23      caes   em  24
   10  ( 2, 0)  caes   em  23      caes   em  24
```

## O limite de verticais

Da posição inicial, com os cães começando:

```
limite   vencedor   meios-lances
     1   lebre         16
     2   lebre         25
     3   lebre         34
     4   caes          23
     5   caes          23
   ...
    20   caes          23
   sem   caes          23
```

## Quantas posições

```
regra dos 10: 29.040 posicoes no total, 23.246 alcancaveis do inicio
   caes ganham 3.722, lebre ganha 19.524, empate 0
   a partida perfeita mais longa: 88 meios-lances
sem limite:    2.640 posicoes no total, 2.396 alcancaveis do inicio
   caes ganham 435, lebre ganha 1.418, empate 543
```

## O que isto mediu

1. **Da posição inicial, os cães ganham em 23 meios-lances começando, e em 24 se a
   lebre começar.** É o resultado de Schuh, agora com o tamanho da partida.
2. **A lebre solta perde nos 8 pontos livres, comece quem começar.** O lugar em
   que ela resiste mais é o centro, com a lebre começando: 28 meios-lances.
3. **A regra dos 10 nunca entra em jogo na partida perfeita.** Com limite 3 ou
   menos a lebre ganha. A partir de 4, e também sem limite nenhum, os cães ganham
   na mesma partida de 23 meios-lances.
4. **Sem a regra, 543 das 2.396 posições alcançáveis viram empate**: os cães
   enrolam para sempre. Com a regra dos 10, não sobra nenhum empate. Em nenhuma
   posição alcançável os cães ficam sem lance na vez deles, um caso que o artigo
   não cobre.

## O que as medidas me corrigiram

- **A primeira retrógrada resolvia no mesmo vetor que estava lendo.** Com isso,
  uma posição podia virar "ganha" por um sucessor perdido de distância maior
  antes de o de distância menor ficar pronto na mesma rodada. O juiz discordou, no
  vencedor ou na distância, em 190 posições com limite 2, 77
  com limite 3, 147 com limite 5, 568 com limite 10 e 702 com limite 12. Só o
  limite 1 bateu. Com as rodadas síncronas, deu zero em todos.

## Licença

MIT.
