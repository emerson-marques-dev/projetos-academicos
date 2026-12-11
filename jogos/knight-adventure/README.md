# Aventura do Cavaleiro

Jogo de plataforma 2D desenvolvido na Unity como um projeto de aventura com progressão de fases, combate, coleta de itens e interface simples de jogo.

## Tecnologias

Unity (C#), com física 2D, animações e TextMesh Pro. A versão do editor registrada em `ProjectSettings/ProjectVersion.txt` é a **6000.0.32f1** (Unity 6).

## Como abrir na Unity

1. Instale a Unity **6000.0.32f1** pelo Unity Hub (ou uma versão compatível da linha Unity 6).
2. Clone ou baixe este repositório.
3. No Unity Hub, use **Add** e selecione a pasta raiz do projeto (a que contém `Assets`, `Packages` e `ProjectSettings`).
4. Abra o projeto e aguarde a importação dos assets.
5. Abra uma cena em `Assets/Internal Assets/Scenes` (menu ou fase) e aperte **Play**.

## Status

Projeto de jogo funcional, com menu, progressão por fases, combate, coleta de moedas e telas de vitória/derrota, conforme descrito abaixo. Os prints em `docs/prints/` mostram o menu e fases do jogo.

## Capturas de tela

| Menu | Fase 1 |
|---|---|
| ![Menu do jogo](docs/prints/MENU.png) | ![Fase 1](docs/prints/FASE_1.png) |

| Fase 2 | Fase 4 |
|---|---|
| ![Fase 2](docs/prints/FASE_2.png) | ![Fase 4](docs/prints/FASE_4.png) |

![Fase 5](docs/prints/FASE_5.png)

## Visão geral

Em Aventura do Cavaleiro, o jogador controla um herói que precisa atravessar fases cada vez mais desafiadoras, derrotar inimigos, coletar moedas e alcançar o portal de saída. O projeto foi pensado para demonstrar mecânicas clássicas de plataforma em um formato direto e funcional, com foco em jogabilidade, feedback e apresentação visual.

## O que o jogo oferece

- Movimento lateral responsivo
- Pulo com física 2D
- Ataque com espada ou arco
- Coleta de moedas e pontuação
- Sistema de vida e dano
- Inimigos com animação e comportamento de combate
- Progressão por várias fases
- Telas de vitória e derrota
- Interface com pontuação e tempo

## Controles

- `A` / `D` ou setas: mover o personagem
- `Espaço`: pular
- Botão esquerdo do mouse: atacar
- Botão de troca de arma: alternar entre espada e arco

## Estrutura do projeto

- `Assets/Internal Assets/Scripts`: lógica principal do jogo em C#
- `Assets/Internal Assets/Scenes`: menu e fases do jogo
- `Assets/External Assets`: sprites, sons e pacotes de terceiros utilizados na produção
- `ProjectSettings`: configurações gerais do projeto Unity

## Créditos e recursos

Os créditos dos assets utilizados estão organizados em [CREDITS.md](CREDITS.md).

## Materiais de apoio

- Relatório teórico em PDF: [docs/relatorio_teorico.pdf](docs/relatorio_teorico.pdf)
- Prints do jogo: pasta `docs/prints/` (menu e fases, exibidos acima)
