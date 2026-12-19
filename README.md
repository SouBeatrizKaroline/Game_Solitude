# Game_Solitude

Cópia independente de [GameDevToolkit2023_Solitude](https://github.com/SouBeatrizKaroline/GameDevToolkit2023_Solitude), com o histórico e os créditos originais preservados.

## Jogar no Windows

Abra [Prévia Windows](https://github.com/SouBeatrizKaroline/Game_Solitude/actions/workflows/preview.yml), escolha uma execução verde da `main` e baixe **Solitude-Windows-Preview** em **Artifacts**. Extraia a pasta inteira e abra **Solitude.exe**. Os pacotes ficam disponíveis no GitHub por 14 dias.

O jogo abre em tela cheia sem bordas. **F11** alterna entre janela e tela cheia. Use **A/D** ou as **setas** para andar, **Espaço** para pular e **Esc** para pausar. Depois da vitória, escolha **Jogar de novo** com **R** ou **Voltar ao menu** com **Esc**. Os dois botões também aceitam clique ou toque.

## Imagens do jogo

Capturas da versão original de Solitude, publicada no [itch.io](https://beatrizkcs.itch.io/solitude). As melhorias desta cópia ainda precisam de novas capturas após a compilação no Unity.

![Solitude — captura de tela 1](https://img.itch.zone/aW1hZ2UvMTg4OTI0Ni8xMTEwMzk1NS5wbmc=/original/pYr4D5.png)

![Solitude — captura de tela 2](https://img.itch.zone/aW1hZ2UvMTg4OTI0Ni8xMTEwNTY5Ny5wbmc=/original/38dvad.png)

![Solitude — captura de tela 3](https://img.itch.zone/aW1hZ2UvMTg4OTI0Ni8xMTEwNTY5OC5wbmc=/original/KsSie4.png)

![Solitude — captura de tela 4](https://img.itch.zone/aW1hZ2UvMTg4OTI0Ni8xMTEwNTcwMy5wbmc=/original/RxO9fb.png)

## Melhorias desta versão

- Movimento aplicado no ciclo da física e detecção do chão por contatos reais, evitando considerar paredes ou o próprio personagem como chão.
- Tolerância de 0,12 s para pular ao sair de uma borda e para registrar um salto pouco antes de aterrissar.
- Pausa com Esc, pausa ao perder o foco da janela, reinício e retorno ao menu.
- Fim de partida quando a autoestima chega a zero, com opção de tentar novamente.
- Proteção de 1 segundo contra danos repetidos e coleta de corações sem contagem duplicada.
- Indicador de autoestima, corações coletados e controles.
- Luz e barra limitadas ao intervalo de 0 a 30, com atualização imediata após danos e coleta.
- Correção do script de patrulha KeeperController: retorno ao ponto A, referências opcionais e pontos fixos no mundo. Esse script não está associado aos prefabs/cenas originais; a correção fica disponível para configurar novas patrulhas.
- Se um coração entregar mais luz do que cabe na barra, até cinco pontos da sobra viram proteção contra impactos. O tempo continua passando normalmente.
- A tela final mostra quantos corações Sol encontrou e quanta luz restou.
- **Ritmo tranquilo** fica disponível na pausa e na tela de nova tentativa. O consumo de luz pelo tempo cai pela metade. Saltos, velocidade, dano e proteção mantêm o ritmo original. O jogo lembra a escolha no aparelho.
- Nove testes de regressão para autoestima, limites, proteção, dano e pausa.

## Abrir no Unity Editor

1. Instale o Unity Editor **2021.3.16f1** pelo Unity Hub.
2. No Hub, adicione a pasta **Solitude**, que contém Assets, Packages e ProjectSettings.
3. Aguarde a importação dos recursos.
4. Abra **Assets/Scenes/Menu.unity** e clique em Play.
5. Use **A/D ou setas** para mover, **Espaço** para pular e **Esc** para pausar. Na pausa ou derrota, **R** reinicia.

Em telas de toque, segure uma seta e toque em **Pular** com outro dedo. Use **Pausar** no canto superior. Ao voltar de outro aplicativo, toque em **Continuar**. Na versão de computador, **F11** alterna a tela cheia.

O objetivo e as artes originais foram preservados. Os corações recuperam autoestima; alcançar a saída leva ao final.

## Gerar uma versão completa

O ZIP de prévia combina os scripts do commit indicado em `LEIA-ME.txt` com o player Unity **2021.3.14f1** e as cenas da distribuição original. Os arquivos na raiz do repositório continuam sendo os originais.

Para reconstruir as cenas com o projeto atual, instale o **Unity 2021.3.16f1** com suporte a Windows. Na raiz do repositório, execute no PowerShell 7.

```powershell
pwsh -File ./tools/Validate-Unity.ps1
```

Se necessário, acrescente `-EditorPath "D:/Unity/Editor/Unity.exe"`. O script usa uma cópia temporária, verifica a ordem das três cenas e exige aprovação dos seis testes EditMode antes de gerar o executável. O ZIP e os registros ficam em uma nova pasta dentro de `Solitude/TestResults`.

Veja o [roteiro de validação](VALIDACAO.md) para conferir os controles, o enquadramento e o final do jogo.

---

# Game Dev Toolkit

> Solitude

Projeto desenvolvido durante a Game Dev Toolkit

[🔗 Clique aqui para acessar no itch.io](https://beatrizkcs.itch.io/solitude)

## Sobre o Projeto

Solitude é um jogo que fala sobre amor próprio e o momento após um término de um namoro de longos anos.

Sol é uma personagem que estava muito esperançosa para após 7 longos anos de namoro, receber o tão sonhado pedido de casamento, mas no dia do seu aniversário de namoro, está percebe que ali era uma despedida, um termino. Com isto ela fica arrasada. Como reaprender a viver sozinha? 

 Agora é reparar seu coração, autoestima e amor próprio.

#### Personagens

![preview](https://img.itch.zone/aW1nLzExMTA0OTQxLnBuZw==/original/DdSRqM.png)

### Tutorial

Transforme sua solidão em solitude, através da recuperação do seu amor próprio (corações). Mas tente fazer com que isto não cause danos a sua autoestima (diminuição na barra de autoestima), e o deixe ainda mais deprimido (Ficando com menos luz). Recupere os corações antes do tempo acabar. Ao receber danos, a barra de autoestima diminuirá e o personagem ficará perderá luz.

### Criadores

![preview](https://img.itch.zone/aW1nLzExMTA0NTkxLnBuZw==/original/MAsmpn.png)

#### Oxente, Noobs!

## 🛠 Tecnologias

- Unity
- C#
- ASP.NET
- HLSL
- ShaderLab
- Git
- GitHub
- Figma

## 💙 Contato

ebeatrizkcs@gmail.com
