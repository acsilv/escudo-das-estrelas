# Escudo das Estrelas

Execute Compilar.cmd e abra Escudo.exe no Windows e pressione Enter. O objetivo é devolver as luzes aos três faróis. Recolha todos os cristais de cada ilha e chegue à torre iluminada. Cada cristal vale 100 pontos e cada farol vale 250.

| Tecla | Ação |
|---|---|
| A e D ou setas | Caminhar |
| Shift | Correr enquanto se desloca |
| Espaço | Saltar |
| W e S ou setas verticais | Subir e descer perto da escada |
| C | Alternar entre quatro cores de capa |
| M | Ligar ou desligar o som |
| Esc | Pausar ou continuar |
| Enter | Iniciar, avançar ou tentar novamente |

Na escada, solte as teclas laterais e segure W. Para os vãos maiores, mantenha Shift e salte perto da borda. Ao perder as três vidas, Enter reinicia a ilha e recupera a pontuação que você tinha ao chegar nela.

## Personalização

Em ProjetoUnity/Assets/Scripts, edite Travessia.cs para mudar nomes, velocidade, impulso e fases. Cada chamada de Trecho recebe posição horizontal, altura na tela, largura, presença de cristal e presença de sentinela. O eixo vertical cresce para baixo. Paisagem.cs contém as paletas e o desenho dos personagens. Melodia.cs contém as notas. Os visuais e sons são originais e gerados pelo código. Execute Compilar.cmd com o jogo fechado para atualizar a edição Windows em um computador com .NET Framework 4.x de 64 bits.

## Unity e entrega

Abra ProjetoUnity pelo Unity Hub com Unity 6. Use o sistema de entrada clássico ou Both. Na barra superior, escolha Escudo das Estrelas > Preparar projeto. O comando cria os controladores de animação e uma cena vazia que o jogo preenche ao iniciar. Pressione Play. Para exportar, abra File > Build Profiles, selecione Windows, confira a cena Jogo e use Build em uma pasta nova. Teste e compacte a pasta inteira.

Escudo.exe é uma edição independente em Windows Forms para testar as regras. A apresentação gráfica e o áudio usam adaptadores próprios em cada plataforma. Para a entrega acadêmica, use a exportação da Unity. Inclua no GitHub o projeto gerado, este README e imagens das três fases em Capturas. Entregue o PDF, o ZIP da exportação e os links do repositório e do vídeo.

## Pitch de até quatro minutos

Nos primeiros 30 segundos, apresente o explorador e os três faróis. Até dois minutos, mostre uma coleta, uma escalada e um salto longo nas ilhas. Até três minutos, demonstre o painel, o dano e a troca de capa. No último minuto, mostre o Animator, explique a tolerância do salto e comente o que você ajustou nos testes.

## Imagens da partida

As imagens foram renderizadas pela edição Windows durante uma partida automatizada com as sentinelas ativas. A partida recolheu 14 cristais e acendeu três faróis, totalizando 2.150 pontos.

![Menu](Capturas/00-Menu.png)
![Cais da Lua](Capturas/01-CAIS%20DA%20LUA.png)
![Minas de Sal](Capturas/02-MINAS%20DE%20SAL.png)
![Farol do Norte](Capturas/03-FAROL%20DO%20NORTE.png)
![Vitória](Capturas/04-Final.png)

