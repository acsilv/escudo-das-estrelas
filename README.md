# Escudo das Estrelas

Jogo de plataforma 2D em Unity 6. O explorador recolhe cristais e acende os faróis de três ilhas. Sentinelas patrulham os caminhos e as escadas conectam passarelas.

## Jogar no Windows

Extraia todo o conteúdo de Escudo-das-Estrelas-Windows-Unity.zip. Abra Escudo.exe dentro da pasta extraída e mantenha os demais arquivos junto dele.

| Tecla | Ação |
|---|---|
| Enter | Iniciar, avançar ou tentar novamente |
| A/D ou setas | Mover |
| Shift | Correr |
| Espaço | Pular |
| W/S | Escalar perto da escada |
| C | Trocar a cor da capa |
| M | Ativar ou desativar o som |
| Esc | Pausar |

## Abrir o projeto

No Unity Hub, adicione a pasta ProjetoUnity e abra com Unity 6000.0.63f1. Abra Assets/Scenes/Jogo.unity e pressione Play. Para exportar, use Escudo das Estrelas > Exportar Windows e ZIP.

## Organização

- ProjetoUnity/Assets/Scripts contém as regras, o desenho, a entrada e a síntese de áudio.
- ProjetoUnity/Assets/Resources contém os clipes e controladores de animação.
- ProjetoUnity/Assets/Editor contém a preparação e exportação.
- Capturas reúne imagens das três fases, menu e conclusão.

Os valores de movimento e os trechos das fases estão em Travessia.cs. As paletas estão em Paisagem.cs e as notas em Melodia.cs. Os arquivos usam nomes em português.
