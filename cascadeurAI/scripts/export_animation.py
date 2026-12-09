"""Exporta a animação atual do Cascadeur em .fbx direto para a pasta do personagem no Unity.
Edite CHARACTER_FOLDER e ANIMATION_NAME abaixo e clique em Execute no Python Console.
"""
import os
import csc

# Escolha: "Memphiscouro", "JohnJacksonDuran" ou "EnemieJack"
CHARACTER_FOLDER = "Memphiscouro"
ANIMATION_NAME = "NovaAnimacao"

UNITY_ANIMATIONS_ROOT = "D:/Projetos/Streetsreign/Assets/_Project/Art/Animations"


def export_fbx(character_folder: str = CHARACTER_FOLDER, anim_name: str = ANIMATION_NAME):
    app = csc.app.get_application()
    scene_manager = app.get_scene_manager()
    tools_manager = app.get_tools_manager()

    current_scene = scene_manager.current_scene()
    if not current_scene:
        print("[StreetsReign] Nenhuma cena ativa para exportar.")
        return

    fbx_tool = tools_manager.get_tool("FbxSceneLoader")
    if not fbx_tool:
        print("[StreetsReign] Ferramenta FbxSceneLoader nao encontrada.")
        return

    target_dir = os.path.join(UNITY_ANIMATIONS_ROOT, character_folder).replace("\\", "/")
    os.makedirs(target_dir, exist_ok=True)
    export_path = f"{target_dir}/{anim_name}.fbx"

    fbx_loader = fbx_tool.get_fbx_loader(current_scene)
    fbx_loader.export_all_objects(export_path)
    print(f"[StreetsReign] FBX exportado com sucesso para: {export_path}")


export_fbx()
