# NOT a running dinoursar

> Nome provisório.

Jogo 2D de corrida infinita (*endless runner*) feito na Unity, como projeto de treino.

## Como o jogo funciona

- O personagem fica parado no lado esquerdo da tela, e **o mundo é que anda** para a esquerda, o que dá a sensação de que ele corre.
- Obstáculos aparecem pela direita, em intervalos aleatórios.
- O jogador **pula** para desviar. **Bateu, perdeu.**
- A pontuação aumenta com a distância, e **a velocidade sobe aos poucos**. As **5 melhores pontuações** ficam salvas.

## Controles

| Tecla | Ação |
|---|---|
| Enter ou Espaço (no menu) | Começar |
| Espaço ou Seta para cima | Pular |
| Esc | Pausar / continuar |
| R | Jogar de novo depois do Game Over |

Os menus também funcionam com o mouse.

## Organização do projeto

```
Assets/
├── _Game/                     ← tudo que é nosso fica aqui
│   ├── Scenes/
│   │   └── Game.unity
│   ├── Scripts/
│   │   ├── Player/
│   │   │   └── PlayerJump.cs           (pulo e "está no chão?")
│   │   ├── Obstacles/
│   │   │   ├── Obstacle.cs             (anda para a esquerda e some ao sair da tela)
│   │   │   └── ObstacleSpawner.cs      (cria obstáculos de tempos em tempos)
│   │   ├── World/
│   │   │   └── GroundScroller.cs       (chão que parece infinito)
│   │   ├── Core/
│   │   │   ├── GameManager.cs          (o "chefe": Menu → Jogando → Pausa → Game Over, e os pontos)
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

## Ordem de construção

O jogo fica jogável ao fim de cada passo.

- [x] 1. Criar as pastas e a cena `Game`.
- [x] 2. Chão + personagem (um quadrado por enquanto) que pula com física.
- [x] 3. Um obstáculo que vem da direita, e depois o gerador de obstáculos.
- [x] 4. Bateu → Game Over → tecla para reiniciar. Junto: menu (tela inicial, pausa e Game Over), pontuação e Top 5 salvo.
- [ ] 5. Velocidade aumentando aos poucos.
- [ ] 6. Visual próprio (sprites) e sons.

## Assets (arte e som)

Por enquanto o personagem e os obstáculos são formas simples (quadrados). A arte será escolhida depois, em sites gratuitos:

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