"""Inspeciona a cena ativa no Python Console do Cascadeur.
Cole ou carregue (Load -> Execute) direto no console do Cascadeur.
"""
import csc


def get_active_scene():
    app = csc.app.get_application()
    scene_manager = app.get_scene_manager()
    current_scene = scene_manager.current_scene()
    if not current_scene:
        print("[StreetsReign] Nenhuma cena ativa encontrada no Cascadeur.")
        return None, None
    return current_scene, current_scene.domain_scene()


def inspect_scene():
    current_scene, domain_scene = get_active_scene()
    if not current_scene or not domain_scene:
        return

    print("=== CASCADEUR SCENE INSPECTOR ===")
    if hasattr(current_scene, "get_current_frame"):
        print(f"Frame atual: {current_scene.get_current_frame()}")

    model_viewer = domain_scene.model_viewer()
    objects = list(model_viewer.get_objects())
    print(f"Total de objetos na cena: {len(objects)}")

    by_type = {}
    for obj_id in objects:
        type_name = model_viewer.get_object_type_name(obj_id)
        by_type[type_name] = by_type.get(type_name, 0) + 1

    print("Resumo por tipo:")
    for type_name, count in sorted(by_type.items()):
        print(f"  - {type_name}: {count}")

    print("\nPrimeiros 25 objetos:")
    for obj_id in objects[:25]:
        name = model_viewer.get_object_name(obj_id)
        type_name = model_viewer.get_object_type_name(obj_id)
        print(f"  [{type_name}] {name}")


inspect_scene()
