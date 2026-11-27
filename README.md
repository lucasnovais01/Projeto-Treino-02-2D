# NOT a running dinosaur

> Nome provisório.

Jogo 2D de corrida infinita (*endless runner*) feito na Unity, como projeto de treino.

## Como o jogo funciona

- O personagem fica parado no lado esquerdo da tela, e **o mundo é que anda** para a esquerda, o que dá a sensação de que ele corre.
- Obstáculos aparecem pela direita, com espaços livres sorteados em distância.
- O jogador **pula** para desviar; segurar a tecla faz um pulo mais alto. **Bateu, perdeu.**
- Há quatro formatos de obstáculo, liberados conforme a pontuação. Nuvens e detalhes do chão se movem em velocidades diferentes.
- A pontuação aumenta com a distância, e **a velocidade sobe aos poucos**. As **5 melhores pontuações** ficam salvas.

## Controles

| Tecla | Ação |
|---|---|
| Enter ou Espaço (no menu) | Começar |
| Espaço ou Seta para cima | Pular (segurar para subir mais) |
| Esc | Pausar / continuar |
| R | Jogar de novo depois do Game Over |

Os menus também funcionam com o mouse.

## Organização do projeto

```
Assets/
├── _Game/                     ← todo o conteúdo do jogo fica aqui
│   ├── Scenes/
│   │   └── Game.unity
│   ├── Scripts/
│   │   ├── Player/
│   │   │   ├── PlayerJump.cs           (pulo e "está no chão?")
│   │   │   └── PlayerAppearance.cs     (aparência e animação simples do personagem)
│   │   ├── Obstacles/
│   │   │   ├── Obstacle.cs             (anda para a esquerda e some ao sair da tela)
│   │   │   └── ObstacleSpawner.cs      (cria obstáculos por distância)
│   │   ├── World/
│   │   │   ├── GroundScroller.cs       (detalhes do chão que passam em loop)
│   │   │   └── RuntimePresentation.cs  (cores, nuvens e visuais do protótipo)
│   │   ├── Core/
│   │   │   ├── GameManager.cs          (o "chefe": Menu → Jogando → Pausa → Game Over, e os pontos)
│   │   │   ├── GameFeel.cs             (sons gerados e efeitos de impacto)
│   │   │   └── HighScores.cs           (guarda o Top 5 no computador)
│   │   └── UI/
│   │       └── GameUI.cs               (mostra a tela certa: menu, pontuação, pausa, Game Over)
│   ├── Prefabs/
│   │   └── Obstacle.prefab     (molde do obstáculo)
│   ├── Sprites/                (desenhos)
│   └── Audio/                  (sons)
└── Settings/                   ← já veio com o template, não mexemos
```

### Por que assim

- **`_Game`**: o `_` faz a pasta aparecer em primeiro lugar e separa o conteúdo do jogo do que vem de fora (template, pacotes, assets baixados).
- **Uma pasta por assunto, um script por responsabilidade.** "Onde fica o pulo?" → `Scripts/Player/PlayerJump.cs`.
- **Um único "chefe" do jogo (`GameManager`).** Só ele decide se o jogo está rodando ou se acabou; os outros scripts apenas perguntam ou avisam ele. Isso evita os bugs mais comuns ao reiniciar.
- **Nomes de código em inglês, comentários em português**, que é o padrão da Unity e dos tutoriais.

## Como funciona por dentro

### A cena `Game` (Hierarchy)

```
Game
├── Main Camera        ← câmera 2D (veio do template)
├── Global Light 2D    ← luz 2D (veio do template)
├── Ground             ← chão: Sprite + Box Collider 2D
├── Player             ← jogador: Sprite + Box Collider 2D + Rigidbody 2D + PlayerJump (tag "Player")
├── ObstacleSpawner    ← invisível, fora da tela à direita: cria obstáculos
├── GameManager        ← o "chefe" do jogo
├── GameUI             ← toda a interface (menus e pontuação)
└── EventSystem        ← faz os cliques do mouse chegarem aos botões
```

Os obstáculos não ficam na cena: são criados durante o jogo a partir do prefab `Obstacle`.
Durante a execução, o `RuntimePresentation` também cria a aparência do personagem, as nuvens e os detalhes móveis do chão. O objeto `GameFeel` é criado para controlar os sons e os efeitos.

### GameManager: o "chefe" do jogo

Arquivo: `Scripts/Core/GameManager.cs`. É o **único** que decide em que momento o jogo está:

```
Menu ──Jogar──► Playing ──Esc──► Paused
                  │  ▲             │
                  │  └──Continuar──┘
                  ▼
           bateu no obstáculo
                  │
                  ▼
              GameOver ──Jogar de novo (R)──► Playing
                  │
                  └──Menu──► Menu
```

- Os outros scripts **perguntam** (`GameManager.Instance.State`) ou **avisam** (`GameManager.Instance.GameOver()`). O jogador só pula e o gerador só cria obstáculos quando o estado é `Playing`.
- Quando o estado muda, ele **avisa** quem estiver escutando (o evento `StateChanged`). É assim que a interface sabe qual tela mostrar.
- **Pausa e Game Over congelam o jogo** com `Time.timeScale = 0` (o tempo do jogo para). Continuar volta para `1`.
- **Jogar de novo e Menu recarregam a cena.** Isso apaga obstáculos e posições e começa limpo. Uma variável `static` (que sobrevive ao recarregar) lembra se a cena nova deve abrir **já jogando** ou **no menu**.
- Também cuida dos **atalhos de teclado**: Enter/Espaço no menu, Esc na partida, R no Game Over.

### Pontuação e Top 5

- **Pontuação:** enquanto o estado é `Playing`, o GameManager soma pontos conforme a distância percorrida. Na velocidade inicial, isso equivale a **10 pontos por segundo** (valor ajustável no Inspector); quando o mundo acelera, os pontos também aumentam. A cada ponto novo, avisa a interface (o evento `ScoreChanged`).
- **Velocidade:** começa em **6 unidades por segundo**, aumenta **0,15 por segundo** e para em **14**. Esses três valores podem ser ajustados no Inspector do GameManager. Todos os obstáculos consultam a velocidade atual, inclusive os que já estão na tela.
- **Espaçamento:** o gerador sorteia um espaço livre de **7 a 14 unidades** entre as bordas dos obstáculos. Como a distância é percorrida à velocidade atual, eles não ficam mais próximos só porque o jogo acelerou.
- **Formatos:** baixo (0,8 × 1,2), alto e fino (0,6 × 1,8), largo (2 × 0,9) e duplo (1,6 × 1,2). Os três últimos entram no sorteio aos 75, 200 e 400 pontos; os limites são ajustáveis no Inspector do ObstacleSpawner.
- **Apresentação:** o personagem tem animação simples, o chão tem detalhes em movimento e as nuvens passam mais devagar ao fundo. Pousos têm squash e poeira; a colisão treme e pisca a tela.
- **Áudio:** efeitos de pulo, pouso, colisão, botão e marco de 100 pontos, além de uma melodia em loop, são sintetizados pelo código como placeholders. Música e efeitos usam AudioSources separados.
- **Top 5:** arquivo `Scripts/Core/HighScores.cs`. Usa o **PlayerPrefs**, um armazenamento simples da Unity que fica salvo no computador mesmo depois de fechar o jogo. São 5 "gavetas": `HighScore_0` (1º lugar) até `HighScore_4` (5º lugar).
- **No Game Over**, a pontuação entra na lista, a lista é ordenada do maior para o menor e cortada em 5. O jogo mostra **"NOVO RECORDE!"** (1º lugar) ou **"Entrou no Top 5"**, e destaca a linha em amarelo.
- Pontuação zero não entra no Top 5.

### GameUI: a interface (uGUI)

Arquivo: `Scripts/UI/GameUI.cs`. Na Hierarchy, o objeto `GameUI` tem esta estrutura:

```
GameUI                  ← Canvas: a "folha" onde a interface é desenhada, por cima do jogo
├── HUD                 ← aparece jogando e na pausa
│   └── ScoreBox        ← canto superior direito
│       ├── ScoreLabel  ← "PONTOS"
│       └── ScoreText   ← "00042"
├── MenuPanel           ← tela inicial
│   ├── Title           ← nome do jogo
│   ├── Hint            ← lembrete dos controles
│   ├── PlayButton      ← JOGAR
│   ├── QuitButton      ← SAIR
│   └── HighScoresText  ← Top 5
├── PausePanel          ← tela de pausa
│   ├── Title           ← PAUSADO
│   ├── ResumeButton    ← CONTINUAR
│   └── MenuButton      ← MENU
└── GameOverPanel       ← tela de Game Over
    ├── Title           ← GAME OVER
    ├── FinalScoreText  ← pontuação da corrida
    ├── NewRecordText   ← "NOVO RECORDE!" / "Entrou no Top 5"
    ├── HighScoresText  ← Top 5
    ├── RetryButton     ← JOGAR DE NOVO (R)
    └── MenuButton      ← MENU
```

- **Canvas Scaler:** a interface foi desenhada para 1920×1080 e se ajusta sozinha a outros tamanhos de tela.
- **Cada tela é um "Panel":** uma imagem escura semitransparente que cobre a tela inteira e impede clicar no jogo atrás. Tem um **Vertical Layout Group**, que empilha os filhos de cima para baixo e centraliza. Um botão novo dentro do painel já entra na fila, sem posicionar à mão.
- **Cada botão** tem **Image** (fundo amarelo = ação principal, cinza = secundária), **Button** (clareia com o mouse em cima, escurece ao clicar) e um filho **Label** com o texto.
- **Textos** em **TextMeshPro** (recursos na pasta `Assets/TextMesh Pro`, que precisa ir para o git).
- **Como as telas trocam:** o GameUI **escuta** o GameManager e, a cada mudança de estado, **liga** só o painel certo (`SetActive`). Os botões fazem o caminho contrário: ao serem clicados, **pedem** a ação ao GameManager (por exemplo, JOGAR chama `StartGame()`). Essa ligação está no `Start()` do GameUI, com `AddListener`.
- **Cores:** amarelo `#F2B21E` para destaque (botão principal, novo recorde), cinza-azulado para o resto, texto quase branco.

## Ordem de construção

O jogo fica jogável ao fim de cada passo.

- [x] 1. Criar as pastas e a cena `Game`.
- [x] 2. Chão + personagem (um quadrado por enquanto) que pula com física.
- [x] 3. Um obstáculo que vem da direita, e depois o gerador de obstáculos.
- [x] 4. Bateu → Game Over → tecla para reiniciar. Junto: menu (tela inicial, pausa e Game Over), pontuação e Top 5 salvo.
- [x] 5a. Velocidade aumentando aos poucos e pontuação proporcional à distância.
- [x] 5b. Espaçamento justo entre obstáculos conforme a velocidade.
- [x] 5c. Tipos variados de obstáculos.
- [x] 6a. Apresentação flat de protótipo, áudio gerado, parallax e efeitos de jogo.
- [ ] 6b. Escolher/importar assets finais para substituir os placeholders, se quiser.

## Assets (arte e som)

O protótipo monta os visuais com formas flat em tempo de execução e sintetiza os sons pelo código. Não há pacote externo nesta etapa. Se forem adicionados assets baixados depois, confira a licença e guarde os créditos junto deles.

Fontes gratuitas para escolher assets externos mais tarde:

- **Unity Asset Store** (<https://assetstore.unity.com>): filtrar por **Free** e **2D**.
- **Kenney** (<https://kenney.nl/assets>): pacotes grátis, licença CC0 (pode usar à vontade).
- **itch.io** (<https://itch.io/game-assets/free>): muitos pacotes grátis, cada um com a sua licença.
- **OpenGameArt** (<https://opengameart.org>): arte e sons, cada um com a sua licença.

Antes de usar qualquer asset, **conferir a licença** (se pode usar de graça e se precisa dar crédito ao autor). Assets baixados vão para `Assets/_Game/Sprites` ou `Assets/_Game/Audio`, ou numa pasta própria do pacote, fora de `_Game`.

## Como abrir

- Unity **6000.3.29f1** (Unity 6.3 LTS), template **Universal 2D**.
- Abrir pelo Unity Hub e carregar a cena `Assets/_Game/Scenes/Game.unity`.
- Ambiente de desenvolvimento com IA: ver [.Tutorial Unity-VSCode-IA.md](.Tutorial%20Unity-VSCode-IA.md).



## Escolhas

> **Física 2D: Rigidbody 2D** (e não o 2D Physics Core). É o sistema clássico da Unity, configurado por componentes no Inspector e usado em quase todos os tutoriais. O Physics Core é mais novo, e nesta versão da Unity (6.3) só funciona por código.

> **Menus: uGUI (Canvas)** (e não o UI Toolkit). Cada botão e texto é um objeto na Hierarchy, visível e editável no Inspector, com textos em TextMeshPro (o mesmo do Projeto 01). O UI Toolkit é mais novo e funciona como um site (arquivos `.uxml` e `.uss`), mas é menos visual para quem está começando.

> **Obstáculo como Trigger + Rigidbody 2D Kinematic.** O Trigger é um sensor: detecta o toque sem empurrar, e o toque vira Game Over. Kinematic faz a gravidade não agir no obstáculo; quem move ele é o script.

> **Recordes: Top 5 no PlayerPrefs.** Mostra mais do que um único recorde e não precisa de arquivo nem de internet. Fica salvo só no computador onde o jogo roda.

> **Reiniciar recarregando a cena** (e não "zerando" cada coisa à mão). Garante que tudo volta ao estado inicial, sem esquecer nenhum obstáculo ou valor.

> **Pausa com `Time.timeScale = 0`.** Congela física, movimento e pontos de uma vez, enquanto os menus continuam funcionando.

> **Apresentação do passo 6:** Eu usei formas flat e sons gerados no próprio jogo como placeholders, sem instalar pacotes nem depender de licenças externas. Um pacote artístico pode substituir esses visuais depois.
