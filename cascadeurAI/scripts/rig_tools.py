"""Ferramentas de inspeção de Rig e compatibilidade Humanoid (Unity) para o Cascadeur.
Carregue no Python Console do Cascadeur (Load -> Execute).
"""
import csc

UNITY_REQUIRED_BONE_KEYWORDS = [
    "hips", "pelvis", "spine", "chest", "neck", "head",
    "shoulder", "arm", "forearm", "hand",
    "thigh", "upleg", "leg", "shin", "calf", "foot"
]


def inspect_rig():
    app = csc.app.get_application()
    current_scene = app.get_scene_manager().current_scene()
    if not current_scene:
        print("[StreetsReign] Nenhuma cena ativa.")
        return

    model_viewer = current_scene.domain_scene().model_viewer()
    objects = list(model_viewer.get_objects())

    joints = []
    controllers = []
    for obj_id in objects:
        name = model_viewer.get_object_name(obj_id)
        type_name = model_viewer.get_object_type_name(obj_id).lower()
        if "joint" in type_name or "bone" in type_name:
            joints.append(name)
        elif "point" in type_name or "box" in type_name or "control" in type_name:
            controllers.append(name)

    print("=== RIG & HUMANOID CHECK ===")
    print(f"Joints encontrados: {len(joints)}")
    print(f"Controladores encontrados: {len(controllers)}")

    lower_names = [j.lower() for j in joints]
    missing = [
        kw for kw in UNITY_REQUIRED_BONE_KEYWORDS
        if not any(kw in name for name in lower_names)
    ]

    if missing:
        print(f"Palavras-chave de ossos ausentes (verifique o Rig): {missing}")
    else:
        print("Estrutura basica de ossos compativel com Unity Humanoid!")

    if joints:
        print("\nLista de joints (primeiros 30):")
        for j in joints[:30]:
            print(f"  - {j}")


inspect_rig()
