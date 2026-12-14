# José Aventureiro

Jogo de plataforma 2D desenvolvido na Unity como projeto de aprendizado e demonstração de mecânicas básicas de jogos.

O jogador percorre três fases de ambiente florestal, coleta moedas, evita armadilhas e áreas perigosas e avança pelas portas ao chegar ao fim de cada fase.

## Recursos

- Menu inicial, três fases jogáveis (Level 1, Level 2 e Level 3) e tela de Game Over.
- Movimento horizontal, corrida e pulo
- Animações de personagem em repouso, caminhada e pulo
- Plataforma móvel horizontal
- Plataforma que cai depois que o jogador pisa nela
- Armadilhas de espinhos que se ativam ao se aproximar
- Sistema de três vidas
- Contagem de moedas coletadas e recorde persistente
- Efeitos sonoros para movimento, coleta, dano e recompensa
- Música ambiente
- Tela de Game Over com retorno ao menu
- Câmera que acompanha o personagem
- Render Pipeline Universal 2D

## Controles

| Ação | Teclas |
|---|---|
| Mover para a esquerda | `A` ou `←` |
| Mover para a direita | `D` ou `→` |
| Correr | `Shift Esquerdo` |
| Pular | `Espaço` |
| Voltar ao menu na tela de Game Over | `Enter` |

O projeto também possui mapeamentos básicos de controle e entrada do sistema antigo de `Input Manager`.

## Como executar

### Requisitos

- Unity Editor `6000.6.8f1`
- Módulo de compilação para o sistema operacional desejado

### Abrir o projeto

1. Instale a versão recomendada da Unity Hub.
2. Adicione a pasta do repositório como um projeto no Unity Hub.
3. Abra o projeto com o Unity Editor `6000.6.8f1`.
4. Abra `Assets/Scenes/Menu.unity`.
5. Execute o jogo pelo botão Play.

### Clonar por linha de comando

```powershell
git clone https://github.com/jonathan-JIPSlok/Game2D_Fecaf.git
cd Game2D_Fecaf
```

## Gerar uma build

1. Em **File > Build Profiles** ou **File > Build Settings**, selecione a plataforma.
2. Confirme que estas cenas estão habilitadas:
   - `Assets/Scenes/Menu.unity`
   - `Assets/Scenes/GameOver.unity`
   - `Assets/Scenes/Level 1.unity`
   - `Assets/Scenes/Level 2.unity`
   - `Assets/Scenes/Level 3.unity`
3. Selecione **Build** e escolha uma pasta de destino.

## Mecânicas implementadas

### Jogador

O movimento é processado em [Player.cs](Assets/Scripts/Player.cs) por meio do eixo horizontal configurado no projeto. A corrida aumenta a velocidade e o pulo recebe uma força maior ao combinar o salto com o botão de corrida.

O personagem mantém o estado de estar no chão para impedir pulos repetidos enquanto não está colidindo com objetos marcados como `Ground`.

### Moedas

As moedas são detectadas por colisão do tipo `Trigger`. Ao serem coletadas, são destruídas, adicionam um ponto ao placar e reproduzem o efeito sonoro correspondente.

### Vidas e Game Over

O jogo começa com três vidas. Contatos com a área de morte ou com armadilhas removem uma vida e reposicionam o personagem no início do trecho atual.

Ao perder todas as vidas, o `GameManager` carrega a cena `GameOver` e redefine a contagem para a próxima partida.

### Recorde de moedas

A maior quantidade coletada em uma partida é salva por meio de `PlayerPrefs`, usando a chave `MaxCoins`, e exibida em telas que possuem o objeto `CoinCount`.

### Plataformas e armadilhas

- `GroundMove`: move uma plataforma horizontalmente para a direita e para a esquerda.
- `GroundDown`: aguarda um curto período após o contato do jogador e passa a cair.
- `StoneSpikeTrapDown`: ativa uma armadilha de espinhos quando o jogador se aproxima.
- `DeathArea`: processa quedas e colisões fatais.
- `Door`: ativa a animação da porta e carrega o próximo nível.

## Estrutura principal

```text
Assets/
├── Animations/       # Controladores e animações
├── Scenes/           # Menu e três fases
├── Scripts/          # Código C# da jogabilidade
├── Prefabs/          # Personagem, moedas, portas e objetos reutilizáveis
├── Sounds/           # Música e efeitos sonoros
├── Sprites/          # Sprites de cenário, personagem e itens
├── TileMap/          # Tiles e mapa utilizados nas fases
├── Settings/         # Configurações URP, entrada e cenários
└── TextMesh Pro/     # Recursos de interface e tipografia
```

## Scripts

| Arquivo | Responsabilidade |
|---|---|
| [Player.cs](Assets/Scripts/Player.cs) | Movimento, corrida, pulo, direção e animação do jogador |
| [GameManager.cs](Assets/Scripts/GameManager.cs) | Pontuação, vidas, recorde e transição para Game Over |
| [MenuManager.cs](Assets/Scripts/MenuManager.cs) | Inicialização de uma nova partida |
| [Coin.cs](Assets/Scripts/Coin.cs) | Coleta de moedas e atualização da pontuação |
| [Door.cs](Assets/Scripts/Door.cs) | Transição entre fases |
| [DeathArea.cs](Assets/Scripts/DeathArea.cs) | Perda de vida ao cair ou entrar em área fatal |
| [StoneSpikeTrapDown.cs](Assets/Scripts/StoneSpikeTrapDown.cs) | Comportamento da armadilha de espinhos |
| [GroundMove.cs](Assets/Scripts/GroundMove.cs) | Plataforma móvel |
| [GroundDown.cs](Assets/Scripts/GroundDown.cs) | Plataforma que cai |
| [CameraManipuling.cs](Assets/Scripts/CameraManipuling.cs) | Movimento lateral da câmera |
| [GameOver.cs](Assets/Scripts/GameOver.cs) | Retorno ao menu na tela de Game Over |

## Tecnologias

- Unity `6000.6.8f1`
- C#
- Unity 2D
- Universal Render Pipeline 2D
- Unity Input Manager
- TextMesh Pro
- Rigidbody2D, Collider2D, Animator e AudioSource

## Observações

Este repositório utiliza assets visuais e sonoros adicionais armazenados em `Assets/Sprites` e `Assets/Sounds`. Os materiais gráficos e sonoros devem ser verificados quanto aos termos de uso antes de distribuição comercial.

## Créditos

### Arte dos personagens

- **Pacote:** [Classic Hero and Baddies Pack](https://opengameart.org/content/classic-hero-and-baddies-pack)
- **Autor:** [GrafxKid](https://opengameart.org/users/grafxkid)
- **Licença:** [CC0 1.0 Universal](https://creativecommons.org/publicdomain/zero/1.0/)
- **Arquivos utilizados:** `Assets/Sprites/Players/Sprites_1.png`

O pacote está licenciado como CC0, portanto a atribuição não é obrigatória. Mesmo assim, os créditos são exibidos aqui em reconhecimento ao trabalho do autor.

### Itens e elementos

- **Pacote:** [Items and elements](https://opengameart.org/content/items-and-elements)
- **Autor:** [GrafxKid](https://opengameart.org/users/grafxkid)
- **Licença:** [CC0 1.0 Universal](https://creativecommons.org/publicdomain/zero/1.0/)
- **Arquivos utilizados:** `Assets/Sprites/items/Items1.png`

### Cenário de floresta

- **Pacote:** [2D Platformer Forest Pack](https://opengameart.org/content/2d-platformer-forest-pack)
- **Autor:** [Tio Aimar](https://opengameart.org/users/tio-aimar)
- **Licença:** [CC0 1.0 Universal](https://creativecommons.org/publicdomain/zero/1.0/)
- **Arquivos utilizados:** `Assets/Sprites/Background/` e `Assets/Sprites/Ground/`

### Portas

- **Pacote:** [RPGmaker-style doors](https://opengameart.org/content/rpgmaker-style-doors)
- **Autor:** [Tom L](https://opengameart.org/users/tom-l)
- **Licença:** [CC0 1.0 Universal](https://creativecommons.org/publicdomain/zero/1.0/)
- **Arquivo utilizado:** `Assets/Sprites/items/door.png`

### Coração

- **Pacote:** [Heart](https://opengameart.org/content/heart-1)
- **Autor:** [cdgramos](https://opengameart.org/users/cdgramos)
- **Licença:** [CC0 1.0 Universal](https://creativecommons.org/publicdomain/zero/1.0/)
- **Arquivo utilizado:** `Assets/Sprites/items/heart.png`

## Créditos de áudio

Os sons foram obtidos pelo Unity Asset Store. A redistribuição e o uso comercial seguem o [Unity Asset Store Standard EULA](https://unity.com/legal/as-terms).

### Música

- **Pacote:** [8Bit Music - 062022](https://assetstore.unity.com/packages/audio/music/8-bit-music-062022-225623)
- **Criador:** [GWriterStudio](https://assetstore.unity.com/publishers/27610)
- **Licença:** Unity Asset Store Standard EULA
- **Arquivo utilizado:** `Assets/Sounds/8Bit Music - 062022/4. Track 4.wav`

### Passos

- **Pacote:** [Footsteps - Essentials](https://assetstore.unity.com/packages/audio/sound-fx/foley/footsteps-essentials-189879)
- **Criador:** [Nox_Sound](https://assetstore.unity.com/publishers/52638)
- **Licença:** Unity Asset Store Standard EULA
- **Arquivo utilizado:** `Assets/Sounds/Footsteps - Essentials/Footsteps_Mud/Footsteps_Mud_Run/Footsteps_Mud_Run_03.wav`

### Efeitos sonoros

- **Pacote:** [Cozy Feedback SFX - Free](https://assetstore.unity.com/packages/audio/sound-fx/cozy-feedback-sfx-free-412370)
- **Criador:** [AmazingSFX](https://assetstore.unity.com/publishers/160504)
- **Licença:** Unity Asset Store Standard EULA
- **Arquivos utilizados:**
  - `Assets/Sounds/AmazingSFX/Cozy Feedback SFX Free/Audio/Items/Item_Pickup_03.wav` - efeito de pulo
  - `Assets/Sounds/AmazingSFX/Cozy Feedback SFX Free/Audio/Rewards/Reward_LevelUp_03.wav` - efeito de coleta
  - `Assets/Sounds/AmazingSFX/Cozy Feedback SFX Free/Audio/UI/UI_Error_03.wav` - efeito de morte