# Entrega — eGames Game Jam 2026 (PACT Évora)

Checklist do Art. 13.º do regulamento. Ir preenchendo durante a jam, não deixar para o fim.

## a) Equipa
- Nome da equipa:
- Elementos:
- Representante:

## b) Jogo
- Nome: **Évora 2050**
- Descrição breve (2 a 3 frases): Jogo de decisões curtas sobre o futuro de Évora. Em 2025, 2035 e 2045 o jogador decide o que fazer na Praça do Giraldo, no Templo Romano e na Capela dos Ossos; cada escolha mexe em três medidores (Clima, Cidade e Mobilidade) e muda a cidade no ecrã. Em 2050 aparece um de quatro finais.
- Ligação ao tema "A tua cidade em 2050" (Évora em 2050): é a nossa cidade a caminho de 2050, com sítios reais e problemas reais (calor e falta de sombra, energia solar no centro histórico, turismo e habitação). O jogador vê Évora mudar a cada década.

## c) Versão jogável
- Build Windows: pasta `Builds/Evora2050/` comprimida em `Evora2050.zip` (contém `Evora2050.exe`; nome sem acentos para evitar problemas com o `.zip`).
- **Não pôr no `.zip`** a pasta `Évora 2050_BurstDebugInformation_DoNotShip` (o Unity cria-a ao lado do `.exe`; só serve para depuração).
- Build de teste feito a 11/12 às 21h30: arranca sem erros neste portátil (Intel UHD 620, ecrã inteiro 1920x1080).
- Testada noutro computador? [ ]

## d) Instruções de instalação e utilização
- Instalação: descompactar o `.zip` e abrir `Evora2050.exe`.
- Controlos: **rato**: clicar numa das opções; **teclado**: teclas 1, 2 e 3 (ou setas e Enter). No fim, "Jogar outra vez" (clique ou Enter) recomeça. Sair: Alt+F4.
- Objetivo: chegar a 2050 com a cidade equilibrada. Todos os medidores a 60 ou mais: "Évora viva"; todos a 30 ou mais: "Évora possível"; algum abaixo de 30: "Évora desigual"; se algum chegar a 0, o jogo acaba logo com "Évora perdida".

## e) Ferramentas e tecnologias
- Motor: Unity 6.3 LTS (6000.3.30f1), linguagem C#, URP 2D, Input System, TextMesh Pro
- Editor de código: Visual Studio Code
- Controlo de versões: Git
- Arte / som: arte feita só com formas simples da UI do Unity (retângulos, círculos e losangos de cores chapadas), gerada por código. Sem som.

## f) Recursos de terceiros e licenças
| Recurso | Autor | Fonte (URL) | Licença |
|---|---|---|---|
| Fonte Liberation Sans (vem no TextMesh Pro Essential Resources) | Red Hat, Inc. (dados digitais © 2010 Google) | Pacote TextMesh Pro do Unity (`com.unity.ugui`) | SIL Open Font License 1.1 |
| Sprites de UI `UISprite` e `Knob` (cantos redondos e círculos) | Unity Technologies | Incluídos no Editor do Unity | Parte do Unity (termos de utilização do Unity) |

## g) Ferramentas de Inteligência Artificial
| Ferramenta | Finalidade |
|---|---|
| Claude Code (Anthropic) | Instalação e configuração do Unity e do projeto; programação dos scripts C# (lógica, interface, ilustração e construção automática da cena); testes automáticos; apoio ao design visual |
| | |

## Apresentação ao júri (Art. 14.º)
A apresentação tem de mostrar:
- [ ] O conceito do jogo
- [ ] A relação com o tema (Évora em 2050)
- [ ] As principais funcionalidades (de preferência a jogar ao vivo)
- [ ] O processo de desenvolvimento (incluindo como usámos a IA)
