# Pong — Unity

Clone do jogo **Pong** em **Unity** com menu inicial, modo jogador contra jogador e modo contra CPU, sistema de pontuação e reinício. Os scripts principais estão em C# (por exemplo `GameManager`, `MainMenu`, controle de raquetes).

## Tecnologias

- Unity (projeto compatível com o editor indicado em `ProjectSettings/ProjectVersion.txt`, por exemplo linha **6000.2.0f1**)
- C#

## Como executar

1. Instale a **Unity Hub** e o editor na versão correspondente ao projeto (ou permita que o Hub atualize com cuidado após backup).

2. Na Hub, use **Add** e selecione a pasta raiz deste repositório.

3. Abra a cena inicial do menu e a cena de jogo configuradas em **File → Build Settings** (há cena `Assets/Scenes/Game.unity` no build).

4. Pressione **Play** no editor para testar, ou gere um build em **File → Build Profiles** / **Build And Run** para desktop ou plataforma alvo.

Para alterar modo PvP ou PvCPU, use as opções do menu na cena de menu principal conforme implementado em `MainMenu`.
