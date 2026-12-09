"""Utilitários de timeline e marcação de frames de golpe para o Cascadeur.
Ideal para alinhar Startup / Active / Recovery do StreetsReign.
"""
import csc


def get_scene():
    app = csc.app.get_application()
    return app.get_scene_manager().current_scene()


def goto_frame(frame_index: int):
    scene = get_scene()
    if not scene:
        print("[StreetsReign] Nenhuma cena ativa.")
        return
    scene.set_current_frame(int(frame_index))
    print(f"[StreetsReign] Timeline movida para o frame {int(frame_index)}.")


def print_frame_info():
    scene = get_scene()
    if not scene:
        print("[StreetsReign] Nenhuma cena ativa.")
        return

    current = scene.get_current_frame()
    print("=== ANIMATION TOOLS ===")
    print(f"Frame atual: {current}")
    print("Dica de timing (60 FPS) para golpes do StreetsReign:")
    print("  - Startup (preparacao): frames 0 -> 5")
    print("  - Active (impacto/hitbox): frames 6 -> 14")
    print("  - Recovery (retorno a guarda): frames 15 -> 24")


print_frame_info()
