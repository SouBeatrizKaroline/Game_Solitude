# Roteiro de validação

## Teste da prévia Windows

O [fluxo do GitHub Actions](https://github.com/SouBeatrizKaroline/Game_Solitude/actions/workflows/preview.yml) compila os scripts e abre o player da distribuição original com Direct3D. O teste injeta comandos de movimento, simula a coleta repetida de um coração e verifica dano, pausa, derrota, nova tentativa, saída da fase e retorno ao menu.

O pacote inclui apenas os scripts do jogo. A compilação de teste usa `tools/PlayerSmoke.cs` temporariamente. A definição `SOLITUDE_PREVIEW` evita que o player antigo procure na cena os cinco campos de ajuste adicionados depois da publicação. Eles usam os valores padrão do código. Ao compilar no Editor, os campos voltam a ser configuráveis pelo Inspector.

## Testes do projeto no Unity Editor

Em **Window → General → Test Runner**, execute **EditMode** com o Unity 2021.3.16f1. A prévia automatizada e o Test Runner cobrem etapas diferentes.

1. Dano atualiza autoestima, intensidade e tempo sem precisar de uma barra ou luz associada.
2. Dano letal limita autoestima a zero e interrompe o tempo.
3. Dano negativo não cura.
4. A pausa bloqueia dano. Continuar reativa o tempo e permite dano.
5. Valores acima do máximo são limitados a 30.
6. A volta de outro aplicativo exige que a pessoa retome o jogo explicitamente.

7. A proteção absorve impactos até o limite de cinco pontos.
8. A proteção conserva as frações de luz.
9. O ritmo tranquilo reduz pela metade apenas o consumo ao longo do tempo.

## Teste manual antes de distribuir uma nova build

- Iniciar pelo menu e mover com A/D e setas.
- Pular no chão; encostar em paredes no ar sem ganhar um salto extra.
- Pular logo após sair da borda e pressionar espaço pouco antes de aterrissar.
- Coletar um coração e confirmar uma única contagem e recuperação limitada ao máximo.
- Com 28 pontos de luz, coletar outro coração. A barra deve marcar 30 e a proteção deve chegar a 5. O tempo continua consumindo a barra.
- Sofrer dois impactos de 3 e 4 pontos após o intervalo de invulnerabilidade. Apenas 2 pontos devem chegar à barra, além do consumo pelo tempo.
- Verificar a contagem de corações na vitória e iniciar outra partida com o contador zerado.
- Encostar nos inimigos: receber dano e respeitar o intervalo de proteção.
- Pausar: tempo, movimento e animações ficam congelados; continuar retoma a partida.
- Alternar para outra janela: jogo fica pausado até continuar.
- Deixar o tempo acabar: tela de derrota, sem movimento ou coleta posterior.
- Reiniciar pela derrota e pela pausa: tempo volta a correr e a fase recarrega.
- Voltar ao menu, iniciar outra vez e alcançar o final.
- Alternar com F11 no menu, durante a partida e após a vitória. Conferir se o título permanece visível e a barra fica abaixo do indicador de autoestima.
- Verificar em 4:3, 16:9, telas ultralargas e telas com recortes se a mensagem de vitória cabe na área visível e os dois botões respondem.
- Na vitória, testar R e Esc em partidas separadas. Repetir o percurso com toque. Conferir se o Console permanece sem erros.

## Patrulha opcional

KeeperController não está associado aos prefabs/cenas originais. Para testá-lo, configure
um objeto com o componente, dois pontos A/B distintos e uma referência de skin.
Verifique vários trajetos completos nos dois sentidos; os pontos são capturados no início.
Não adicione simultaneamente outra animação que controle a posição desse objeto.
