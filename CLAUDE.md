# Évora 2050 — eGames Game Jam (PACT Évora)

Contexto para o Claude e para a equipa. Ler antes de mexer no projeto.

## A jam
- **eGames Game Jam**, PACT – Parque do Alentejo de Ciência e Tecnologia, Évora, 11–12 dez 2026.
- **Tema:** "A tua cidade em 2050" → a nossa cidade é **Évora em 2050**.
- **Tempo:** 16 horas. Desenvolvimento das 19h00 de 11/12 às **11h00 de 12/12**; encerramento às 13h00 (apresentações ao júri).
- Equipas de 1 a 4 pessoas; um jogo por equipa; jogo original feito durante a jam.
- **IA permitida** (Art. 9.º), mas é obrigatório identificar as ferramentas usadas e para quê → manter a tabela em `ENTREGA.md` atualizada.
- Recursos de terceiros (assets, sons, fontes) são permitidos se forem legais **e identificados com a licença** (Art. 8.º e 19.º) → registar cada um em `ENTREGA.md` no momento em que entra no projeto.
- Entrega (Art. 13.º): ver a checklist em `ENTREGA.md`.

### Critérios do júri (Art. 16.º)
| Critério | Peso |
|---|---|
| Criatividade e originalidade | 25% |
| Jogabilidade e experiência do utilizador | 25% |
| Adequação à temática | 20% |
| Qualidade técnica e funcionalidade | 20% |
| Qualidade da apresentação | 10% |

Desempate: criatividade, depois jogabilidade. Ou seja: uma ideia original e bem ligada a Évora vale mais do que muitas funcionalidades.

## Âmbito (regra de ouro)
- **Uma mecânica principal**, bem afinada. Jogo de 3 a 5 minutos.
- Ecrãs: uma só cena; o jogo começa logo em 2025 e acaba no painel final (sem menu, ver a especificação abaixo).
- Se uma funcionalidade não cabe em cerca de 1 hora, corta-se ou simplifica-se.

## Plano de horas (alinhado com o programa oficial)
| Hora | Objetivo |
|---|---|
| até às 21h30 | Ideia fechada + mecânica principal descrita numa frase |
| 22h00 | Workshop de ferramentas (Unity, ChatGPT, Claude): pelo menos uma pessoa vai |
| até às **02h00** (Checkpoint 1) | Protótipo com formas simples (sem arte), jogável do início ao fim |
| 02h00–08h00 | Afinar números, textos e aspeto; testar com outras pessoas; preparar a apresentação; turnos de descanso |
| **08h00** (Checkpoint 2) | Jogo completo; recolher feedback dos mentores |
| **09h00** | **Congelar funcionalidades**: a partir daqui só se corrigem bugs |
| 09h00–10h30 | Build final para Windows, testar noutro PC, preencher `ENTREGA.md` |
| **11h00** | Encerramento: entrega feita |
| 12h00 | Apresentação ao júri (resultados às 12h45) |

## Tecnologia
- **Unity 6000.3.30f1** (Unity 6.3 LTS). Toda a equipa usa **esta versão exata**.
  - Neste PC o Editor está em `C:\Program Files\Unity\Hub\Editor\6000.3.30f1\Editor\Unity.exe` (instalado com o instalador oficial `UnitySetup64`, porque o Unity Hub 4 já não tem linha de comandos). Se o Hub não o mostrar: *Installs › Locate*.
- Projeto Unity em `Evora2050/` (a raiz do repositório git é esta pasta).
- 2D com URP (template "Universal 2D"), recomendado porque o portátil tem gráfica integrada (Intel UHD 620).
- C# no **VS Code** (extensão Unity + C# Dev Kit). No Unity: *Edit › Preferences › External Tools › External Script Editor = Visual Studio Code*.
- Input System (pacote novo). Build final: **Windows (Mono)**, executável `.exe`.
- Sem física, sem som e sem imagens externas: tudo é UI (Image + TextMeshPro), como pede a especificação.

## Convenções
- Tudo o que é nosso fica em `Assets/_Project/` (`Scripts/`, `Editor/`, `Scenes/`).
- Código e nomes em inglês; textos que o jogador vê em português de Portugal.
- MonoBehaviours simples, sem frameworks nem arquiteturas pesadas. Valores de afinação como campos `[SerializeField]`, para se poderem mexer no Inspector.
- A cena é gerada por código (ver abaixo): não se edita à mão. Só uma pessoa mexe em cada script de cada vez.
- Erros de compilação: Consola do Unity ou `%LOCALAPPDATA%\Unity\Editor\Editor.log`.

## Como o projeto está feito
- **A cena é gerada por código.** O menu **Évora 2050 › Build Scene** (`Assets/_Project/Editor/SceneBuilder.cs`) cria `Assets/_Project/Scenes/Main.unity` do zero, liga as referências e põe a cena nas Build Settings. Reconstruir **apaga** o que se tiver mexido à mão na cena; posições, cores e ilustração mudam-se no `SceneBuilder.cs`.
- **Decisões e efeitos:** `DecisionData.CreateDefaults()` (`Scripts/DecisionData.cs`). **Textos dos finais:** campos do `EndingUI`. **Limiares dos finais (30/60):** campos do `GameManager`. Dá para experimentar no Inspector (objetos `Game` e `Ending`), mas isso perde-se ao reconstruir; o que é para ficar vai para o código.
- Scripts do jogo (`Assets/_Project/Scripts/`): `GameManager` (estado, medidores, ano, fim), `DecisionData` (dados), `DecisionUI` (pergunta e botões; teclas 1–3), `StatsUI` (barras), `EndingUI` (painel final e reinício) e `CityView` (ilustração: o céu segue o Clima; árvores, toldos, carros, autocarros, painéis e janelas aparecem conforme as escolhas).
- **Verificar:** menu **Évora 2050 › Verificar lógica** (`Editor/GameChecks.cs`): dados contra a especificação, os 18 percursos, reinício e fim com um medidor a 0. Resultado na Consola.
- Sem abrir o editor (com o Unity fechado), a partir da pasta `Evora2050`:
  - construir, verificar e gravar capturas: `Unity.exe -batchmode -projectPath . -executeMethod SceneBuilder.BuildFromCommandLine -screenshots <pasta> -logFile <ficheiro>`
  - teste em modo Play, a carregar nos botões a sério: `Unity.exe -batchmode -projectPath . -executeMethod GameChecks.PlayTestFromCommandLine -logFile <ficheiro>`
- *Enter Play Mode Options* tem o recarregamento do domínio desligado (padrão do template): nada de variáveis `static` com estado nos scripts do jogo.
- Ao abrir o projeto, a Consola pode mostrar um `ArgumentOutOfRangeException` de `UnityEditor.Search`: é do indexador de pesquisa do próprio Unity, não do jogo.
- Balanço com os números atuais (18 percursos): 2 dão "Évora viva" (B-C-A, B-C-C), 15 "Évora possível", 1 "Évora desigual" (B-A-B) e nenhum "Évora perdida" (nenhuma opção baixa o Clima e nenhum medidor chega a 0). **Decisão da equipa (11/12): manter estes números**, tal como estão na especificação.

## Especificação do jogo (escrita pela equipa: é o contrato)
Cria um jogo Unity 2D chamado "Évora 2050".

OBJETIVO
Um jogo de decisões curtas, sem história, sem personagens e sem cutscenes. O jogador toma três decisões sobre a cidade de Évora. Cada decisão altera três medidores e avança o ano. No fim, mostra um de quatro finais.

REQUISITOS TÉCNICOS
- Unity 2D, uma única cena chamada Main.
- Usa TextMeshPro para todo o texto.
- Não uses assets externos, imagens, sons ou pacotes além do TextMeshPro.
- Toda a arte deve ser feita com UI Images, cores chapadas e formas simples.
- Resolução de referência: 1920x1080, com Canvas Scaler em Scale With Screen Size.
- O jogo deve funcionar com rato e teclado.
- Não uses prefabs complexos nem sistemas de save.

MEDIDORES
Cria três medidores inteiros, todos a começar em 50:
- Clima
- Cidade
- Mobilidade

Limites: 0 a 100.

FLUXO
1. Ecrã inicial em 2025 com a pergunta da Praça do Giraldo.
2. O jogador escolhe uma de duas opções.
3. Aplica os efeitos, atualiza os medidores e avança para 2035.
4. Mostra a pergunta do Templo Romano.
5. O jogador escolhe uma de três opções.
6. Aplica os efeitos e avança para 2045.
7. Mostra a pergunta da Capela dos Ossos.
8. O jogador escolhe uma de três opções.
9. Aplica os efeitos e avança para 2050.
10. Mostra o ecrã final.
11. O botão "Jogar outra vez" reinicia tudo.

DADOS DAS DECISÕES

Decisão 1 — Praça do Giraldo, 2025
Pergunta: "A praça está cheia de carros e pouca sombra. O que fazes?"
Opção A: "Retirar carros e plantar árvores"
Efeitos: Clima +15, Cidade +10, Mobilidade -10
Opção B: "Manter carros e instalar toldos"
Efeitos: Clima +5, Cidade -5, Mobilidade +10

Decisão 2 — Templo Romano, 2035
Pergunta: "A cidade precisa de mais energia. Onde colocas os painéis solares?"
Opção A: "Nos telhados do centro histórico"
Efeitos: Clima +15, Cidade -10, Mobilidade 0
Opção B: "Num parque solar fora da cidade"
Efeitos: Clima +10, Cidade +5, Mobilidade -5
Opção C: "Apenas em edifícios públicos"
Efeitos: Clima +5, Cidade +5, Mobilidade +5

Decisão 3 — Capela dos Ossos, 2045
Pergunta: "O centro histórico tem mais turistas do que moradores. O que priorizas?"
Opção A: "Limitar alojamento turístico e apoiar habitação"
Efeitos: Clima 0, Cidade +15, Mobilidade -5
Opção B: "Promover mais turismo"
Efeitos: Clima 0, Cidade -10, Mobilidade +10
Opção C: "Converter edifícios vazios em casas"
Efeitos: Clima +5, Cidade +10, Mobilidade 0

CONDIÇÕES
- Se qualquer medidor chegar a 0 ou menos, termina imediatamente com o final "Évora perdida".
- Se o jogador chegar a 2050:
  - Todos os medidores >= 60: "Évora viva".
  - Todos os medidores >= 30: "Évora possível".
  - Pelo menos um medidor < 30: "Évora desigual".

TEXTOS DOS FINAIS
Évora viva: "Évora chegou a 2050 com sombra nas ruas, casas habitadas e uma cidade mais fresca."
Évora possível: "A cidade mudou, mas ainda há bairros à espera de ajuda."
Évora desigual: "Évora é mais eficiente, mas o progresso não chegou a todos."
Évora perdida: "A cidade chegou ao fim do percurso, mas perdeu uma parte essencial de si."

INTERFACE
Cria um Canvas com:
- Texto do ano no topo.
- Título "Évora 2050" no topo.
- Uma área central para a ilustração da cidade.
- Três barras horizontais com os nomes Clima, Cidade e Mobilidade e os valores numéricos.
- Texto da pergunta.
- Dois ou três botões de escolha, gerados dinamicamente.
- Um painel final com título, texto e botão "Jogar outra vez".

ILUSTRAÇÃO
Não uses imagens externas. Cria uma silhueta simples com retângulos e formas UI:
- Um céu colorido.
- Uma linha de telhados.
- Uma torre.
- Algumas árvores.
- Alguns carros.
Muda a cor do céu e mostra ou esconde árvores, painéis e carros conforme as escolhas.

ARQUITETURA
Cria estes scripts:
- GameManager.cs: estado do jogo, medidores, índice da decisão, aplicar efeitos, verificar fim.
- DecisionData.cs: classe serializável com pergunta, opções, textos e efeitos.
- DecisionUI.cs: mostrar pergunta e criar botões.
- StatsUI.cs: atualizar barras e valores.
- EndingUI.cs: mostrar o final e reiniciar.
- SceneBuilder.cs: script de editor com o menu "Évora 2050/Build Scene" que cria a cena, o Canvas, os textos, as barras, os botões e liga as referências automaticamente.

REGRAS
- Não cries histórias, personagens, diálogos ou cutscenes.
- Não uses 3D.
- Não uses física.
- Não uses navegação entre cenas.
- Não uses assets externos.
- Mantém o código simples e legível.
- Comenta apenas o essencial.
- A cena deve poder ser construída automaticamente pelo menu de editor.
- Adiciona a cena Main às Build Settings.
- No final, indica os passos para abrir o projeto, correr o menu de construção da cena e carregar em Play.

VERIFICAÇÃO
Antes de terminares:
- Confirma que não há erros de compilação.
- Confirma que os três medidores começam em 50.
- Confirma que os efeitos de cada opção estão corretos.
- Confirma que o jogo termina em 2050 ou quando um medidor chega a 0.
- Confirma que o botão de reinício repõe os valores iniciais.
