# Referência Rápida — Cascadeur Python API (`csc`)

A API Python do Cascadeur roda dentro do interpretador embutido do programa através do módulo `csc`.

## 1. Aplicação e Cena Ativa
```python
import csc

app = csc.app.get_application()
scene_manager = app.get_scene_manager()
current_scene = scene_manager.current_scene()      # Scene view (aba aberta)
domain_scene = current_scene.domain_scene()        # Dados da cena (objetos, layers, timeline)
```

## 2. Leitura de Objetos e Rig (`ModelViewer`)
```python
model_viewer = domain_scene.model_viewer()
objects = model_viewer.get_objects()

for obj_id in objects:
    name = model_viewer.get_object_name(obj_id)
    type_name = model_viewer.get_object_type_name(obj_id)
    print(name, type_name)
```

## 3. Timeline e Frames
```python
frame = current_scene.get_current_frame()
current_scene.set_current_frame(10)
```

## 4. Modificações Seguras (`scene.modify`)
Alterações em keyframes, interpolações ou propriedades devem ocorrer dentro de `domain_scene.modify(...)` (ou `modify_with_session`):
```python
from csc.layers.layer import Interpolation
# Tipos comuns: STEP, LINEAR, BEZIER, LOW_AMPLITUDE_BEZIER, FIXED, CLAMPED_BEZIER
```

## 5. Exportação FBX (`FbxSceneLoader`)
```python
tools_manager = app.get_tools_manager()
fbx_tool = tools_manager.get_tool("FbxSceneLoader")
fbx_loader = fbx_tool.get_fbx_loader(current_scene)
fbx_loader.export_all_objects("D:/Projetos/Streetsreign/Assets/_Project/Art/Animations/Memphiscouro/MinhaAnimacao.fbx")
```
