# Cascadeur AI — Scripts para o Projeto StreetsReign

Pasta com documentação e scripts Python para usar direto no **Python Console** do Cascadeur e acelerar a criação/exportação de animações `.fbx` para o Unity.

## Como usar no Console do Cascadeur
1. No Cascadeur, abra **Commands > Python Console** (a janela da sua captura de tela).
2. Clique em **Load** e selecione um dos arquivos em `cascadeurAI/scripts/` *(ou copie e cole o conteúdo no editor do console)*.
3. Clique em **Execute**.

## Scripts disponíveis
- `scripts/inspect_scene.py` — Mostra a cena ativa, frame atual, objetos e resumo do rig no console.
- `scripts/rig_tools.py` — Lista os ossos/controladores do rig e verifica se o esqueleto tem os ossos principais para o **Humanoid** da Unity.
- `scripts/animation_tools.py` — Funções auxiliares para navegar pelos frames (`goto_frame`, `preview_attack_windows`) e checar o intervalo da animação.
- `scripts/export_animation.py` — Exporta a cena/animação atual em `.fbx` direto para `Assets/_Project/Art/Animations/<Personagem>/` no projeto **StreetsReign**.
