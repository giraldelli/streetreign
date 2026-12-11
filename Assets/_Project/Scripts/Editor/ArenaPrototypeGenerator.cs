#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;
using StreetsReign.Camera;
using StreetsReign.Characters;
using StreetsReign.Combat;
using StreetsReign.Core;
using StreetsReign.Enemies;
using StreetsReign.Input;
using StreetsReign.UI;

namespace StreetsReign.Editor
{
    public static class ArenaPrototypeGenerator
    {
        private const string ScenePath = "Assets/_Project/Scenes/Arena_Prototype.unity";
        private const string PlayerModelFolder = "Assets/_Project/Art/Models/Personagens/Memphiscouro2";
        private const string PlayerMaterialPath = "Assets/_Project/Art/Materials/Memphiscouro2_Mat.mat";
        private const string JohnModelFolder = "Assets/_Project/Art/Models/Personagens/JohnJacksonDuran";
        private const string JohnMaterialPath = "Assets/_Project/Art/Materials/JohnJacksonDuran_Mat.mat";
        private const string CharleneModelFolder = "Assets/_Project/Art/Models/Personagens/CharleneCampos";
        private const string CharleneMaterialPath = "Assets/_Project/Art/Materials/CharleneCampos_Mat.mat";
        private const string EnemyJackModelFolder = "Assets/_Project/Art/Models/Enemies/enemieJack";
        private const string EnemyJackMaterialPath = "Assets/_Project/Art/Materials/EnemieJack_Mat.mat";
        private const string AnimationsRootFolder = "Assets/_Project/Art/Animations";
        private const string MemphisAnimationsFolder = "Assets/_Project/Art/Animations/Memphiscouro";
        private const string EnemyJackAnimationsFolder = "Assets/_Project/Art/Animations/EnemieJack";
        private const string CharleneAnimationsFolder = "Assets/_Project/Art/Animations/CharleneCampos";
        private const string AnimatorControllerPath = "Assets/_Project/Art/Animations/Memphiscouro/FighterAnimatorController.controller";
        private const string EnemyJackAnimatorControllerPath = "Assets/_Project/Art/Animations/EnemieJack/EnemieJackAnimatorController.controller";
        private const string CharleneAnimatorControllerPath = "Assets/_Project/Art/Animations/CharleneCampos/CharleneAnimatorController.controller";

        [MenuItem("StreetsReign/Setup Arena Prototype Scene")]
        public static void CreateArenaPrototypeScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            CreateLighting();
            CreateArenaGeometry();

            GameObject player = CreateFighter("Player", new Vector3(0f, 0f, -3f), new Color(0.2f, 0.55f, 1f), true, 120f, 0);
            player.GetComponent<CombatantHealth>().Configure("Memphis", 120f, 100f, 0);
            AttachAllPlayableVisualVariants(player.transform);
            PlayerInputReader inputReader = player.GetComponent<PlayerInputReader>();
            FighterController playerFighter = player.GetComponent<FighterController>();

            CreateAllyPartner("JohnJacksonDuran", player.transform.position + new Vector3(-1.35f, 0f, -1.6f), player.transform, JohnModelFolder, JohnMaterialPath, 1.95f, 140f);

            CreateEnemy("Thug_01", new Vector3(-2.5f, 0f, 3.5f), new Color(0.9f, 0.25f, 0.25f), player.transform, 80f);
            CreateEnemy("Thug_02", new Vector3(2.5f, 0f, 4.0f), new Color(0.95f, 0.5f, 0.15f), player.transform, 90f);

            SetupCamera(player.transform);
            CreateEventSystem();
            CreateHUD(playerFighter, inputReader);

            GameObject matchLoaderObj = new GameObject("MatchLoader");
            matchLoaderObj.AddComponent<ArenaMatchLoader>();

            System.IO.Directory.CreateDirectory("Assets/_Project/Scenes");
            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.Refresh();

            Debug.Log($"[StreetsReign] Cena protótipo criada com sucesso em {ScenePath}! Pressione Play para testar.");
        }

        [MenuItem("StreetsReign/Apply Memphiscouro to Player")]
        public static void ApplyMemphiscouroToCurrentPlayer()
        {
            GameObject player = GameObject.Find("Player");
            if (player == null)
            {
                Debug.LogWarning("[StreetsReign] Objeto 'Player' não encontrado na cena atual. Execute 'Setup Arena Prototype Scene' primeiro.");
                return;
            }

            Transform existingVisual = player.transform.Find("Visual");
            if (existingVisual != null)
            {
                Object.DestroyImmediate(existingVisual.gameObject);
            }

            if (TryAttachCustomModel(player.transform, PlayerModelFolder, PlayerMaterialPath, 1.85f))
            {
                EditorSceneManager.MarkSceneDirty(player.scene);
                EditorSceneManager.SaveScene(player.scene);
                Debug.Log("[StreetsReign] Personagem Memphiscouro aplicado ao Player e cena salva com sucesso!");
            }
            else
            {
                Debug.LogWarning($"[StreetsReign] Nenhum .fbx encontrado em {PlayerModelFolder}.");
            }
        }

        [MenuItem("StreetsReign/Apply John Jackson Duran to Player")]
        public static void ApplyJohnJacksonDuranToCurrentPlayer()
        {
            GameObject player = GameObject.Find("Player");
            if (player == null)
            {
                Debug.LogWarning("[StreetsReign] Objeto 'Player' não encontrado na cena atual. Execute 'Setup Arena Prototype Scene' primeiro.");
                return;
            }

            Transform existingVisual = player.transform.Find("Visual");
            if (existingVisual != null)
            {
                Object.DestroyImmediate(existingVisual.gameObject);
            }

            if (TryAttachCustomModel(player.transform, JohnModelFolder, JohnMaterialPath, 1.95f))
            {
                if (player.TryGetComponent(out CombatantHealth health))
                {
                    health.Configure("John Jackson Duran", 140f);
                }
                Hurtbox.EnsureHurtboxes(player);
                AttackHitbox.EnsureHitboxes(player);
                EditorSceneManager.MarkSceneDirty(player.scene);
                EditorSceneManager.SaveScene(player.scene);
                Debug.Log("[StreetsReign] John Jackson Duran (1.95m) aplicado ao Player com sucesso!");
            }
            else
            {
                Debug.LogWarning($"[StreetsReign] Nenhum .fbx encontrado em {JohnModelFolder}.");
            }
        }

        [MenuItem("StreetsReign/Apply Charlene Campos to Player")]
        public static void ApplyCharleneCamposToCurrentPlayer()
        {
            GameObject player = GameObject.Find("Player");
            if (player == null)
            {
                Debug.LogWarning("[StreetsReign] Objeto 'Player' não encontrado na cena atual. Execute 'Setup Arena Prototype Scene' primeiro.");
                return;
            }

            Transform existingVisual = player.transform.Find("Visual");
            if (existingVisual != null)
            {
                Object.DestroyImmediate(existingVisual.gameObject);
            }

            if (TryAttachCustomModel(player.transform, CharleneModelFolder, CharleneMaterialPath, 1.68f))
            {
                if (player.TryGetComponent(out CombatantHealth health))
                {
                    health.Configure("Charlene Campos", 110f);
                }
                Hurtbox.EnsureHurtboxes(player);
                AttackHitbox.EnsureHitboxes(player);
                EditorSceneManager.MarkSceneDirty(player.scene);
                EditorSceneManager.SaveScene(player.scene);
                Debug.Log("[StreetsReign] Charlene Campos (1.68m) aplicada ao Player com sucesso!");
            }
            else
            {
                Debug.LogWarning($"[StreetsReign] Nenhum .fbx encontrado em {CharleneModelFolder}.");
            }
        }

        [MenuItem("StreetsReign/Apply Character/Jordy Jackson")]
        public static void ApplyJordyToPlayer() => ApplyProfileToCurrentPlayer(PlayableCharacterId.JordyJackson);

        [MenuItem("StreetsReign/Apply Character/Dayane Cristiny")]
        public static void ApplyDayaneToPlayer() => ApplyProfileToCurrentPlayer(PlayableCharacterId.DayaneCristiny);

        [MenuItem("StreetsReign/Apply Character/Marlon Grayson")]
        public static void ApplyMarlonToPlayer() => ApplyProfileToCurrentPlayer(PlayableCharacterId.MarlonGrayson);

        [MenuItem("StreetsReign/Apply Character/Jackeline Joara")]
        public static void ApplyJackelineToPlayer() => ApplyProfileToCurrentPlayer(PlayableCharacterId.JackelineJoara);

        [MenuItem("StreetsReign/Apply Character/Baron Dort")]
        public static void ApplyBaronToPlayer() => ApplyProfileToCurrentPlayer(PlayableCharacterId.BaronDort);

        [MenuItem("StreetsReign/Apply Character/Anastasia Svetlana")]
        public static void ApplyAnastasiaToPlayer() => ApplyProfileToCurrentPlayer(PlayableCharacterId.AnastasiaSvetlana);

        private static void ApplyProfileToCurrentPlayer(PlayableCharacterId id)
        {
            GameObject player = GameObject.Find("Player");
            if (player == null)
            {
                Debug.LogWarning("[StreetsReign] Objeto 'Player' não encontrado na cena atual.");
                return;
            }

            CharacterProfile profile = GameMatchConfig.GetProfile(id);

            if (Application.isPlaying)
            {
                Transform visualsRoot = player.transform.Find("VisualVariants");
                if (visualsRoot != null)
                {
                    string targetName = $"Visual_{profile.id}";
                    bool found = false;
                    foreach (Transform child in visualsRoot)
                    {
                        bool match = child.name == targetName;
                        child.gameObject.SetActive(match);
                        if (match) found = true;
                    }

                    Transform defaultVisual = player.transform.Find("Visual");
                    if (defaultVisual != null) defaultVisual.gameObject.SetActive(!found);

                    if (found)
                    {
                        if (player.TryGetComponent(out CombatantHealth h))
                            h.Configure(profile.displayName, profile.baseHp, 100f, 0);
                        if (player.TryGetComponent(out FighterController ctrl))
                        {
                            ctrl.ApplyProfileModifiers(profile.moveSpeedMultiplier, profile.damageMultiplier);
                            ctrl.RefreshVisualReferences();
                        }
                        Debug.Log($"[StreetsReign] {profile.displayName} ativado em Play Mode!");
                        return;
                    }
                }
            }

            Transform existingVisual = player.transform.Find("Visual");
            if (existingVisual != null) Object.DestroyImmediate(existingVisual.gameObject);

            if (TryAttachCustomModel(player.transform, profile.modelFolder, profile.materialPath, profile.targetHeight))
            {
                if (player.TryGetComponent(out CombatantHealth health))
                {
                    health.Configure(profile.displayName, profile.baseHp, 100f, 0);
                }
                if (player.TryGetComponent(out FighterController fc))
                {
                    fc.ApplyProfileModifiers(profile.moveSpeedMultiplier, profile.damageMultiplier);
                    fc.RefreshVisualReferences();
                }
                Hurtbox.EnsureHurtboxes(player);
                AttackHitbox.EnsureHitboxes(player);
                if (!Application.isPlaying)
                {
                    EditorSceneManager.MarkSceneDirty(player.scene);
                    EditorSceneManager.SaveScene(player.scene);
                }
                Debug.Log($"[StreetsReign] {profile.displayName} ({profile.heightLabel}) aplicado ao Player!");
            }
            else
            {
                Debug.LogWarning($"[StreetsReign] Nenhum .fbx encontrado em {profile.modelFolder}.");
            }
        }

        private static void AttachAllPlayableVisualVariants(Transform playerRoot)
        {
            Transform existing = playerRoot.Find("VisualVariants");
            if (existing != null) Object.DestroyImmediate(existing.gameObject);

            GameObject variantsRoot = new GameObject("VisualVariants");
            variantsRoot.transform.SetParent(playerRoot, false);

            foreach (CharacterProfile profile in GameMatchConfig.Profiles)
            {
                if (string.IsNullOrEmpty(profile.modelFolder) || !AssetDatabase.IsValidFolder(profile.modelFolder)) continue;
                GameObject holder = new GameObject($"Visual_{profile.id}");
                holder.transform.SetParent(variantsRoot.transform, false);
                if (TryAttachCustomModel(holder.transform, profile.modelFolder, profile.materialPath, profile.targetHeight))
                {
                    // Move o filho Visual para dentro do holder e desativa inicialmente (exceto se escolhido no Menu)
                    holder.SetActive(false);
                }
                else
                {
                    Object.DestroyImmediate(holder);
                }
            }
        }

        [MenuItem("StreetsReign/Apply EnemieJack to Enemies")]
        public static void ApplyEnemieJackToCurrentEnemies()
        {
            EnemyAIController[] enemies = Object.FindObjectsByType<EnemyAIController>(FindObjectsSortMode.None);
            if (enemies == null || enemies.Length == 0)
            {
                Debug.LogWarning("[StreetsReign] Nenhum inimigo encontrado na cena atual.");
                return;
            }

            int updated = 0;
            foreach (EnemyAIController enemy in enemies)
            {
                Transform existingVisual = enemy.transform.Find("Visual");
                if (existingVisual != null)
                {
                    Object.DestroyImmediate(existingVisual.gameObject);
                }

                if (TryAttachCustomModel(enemy.transform, EnemyJackModelFolder, EnemyJackMaterialPath, 1.80f))
                {
                    updated++;
                }
            }

            if (updated > 0)
            {
                EditorSceneManager.MarkSceneDirty(enemies[0].gameObject.scene);
                EditorSceneManager.SaveScene(enemies[0].gameObject.scene);
                Debug.Log($"[StreetsReign] EnemieJack aplicado com as animações em {updated} inimigo(s) e cena salva!");
            }
            else
            {
                Debug.LogWarning($"[StreetsReign] Nenhum .fbx encontrado em {EnemyJackModelFolder}.");
            }
        }

        [MenuItem("StreetsReign/Spawn John Jackson Partner")]
        public static void SpawnJohnJacksonPartnerInCurrentScene()
        {
            GameObject player = GameObject.Find("Player");
            if (player == null)
            {
                Debug.LogWarning("[StreetsReign] Objeto 'Player' não encontrado na cena atual.");
                return;
            }

            if (player.TryGetComponent(out CombatantHealth playerHealth))
            {
                playerHealth.Configure("Memphis", playerHealth.MaxHealth, playerHealth.MaxEnergy, 0);
            }

            foreach (EnemyAIController enemy in Object.FindObjectsByType<EnemyAIController>(FindObjectsSortMode.None))
            {
                if (enemy.TryGetComponent(out CombatantHealth enemyHealth))
                {
                    enemyHealth.Configure(enemyHealth.DisplayName, enemyHealth.MaxHealth, enemyHealth.MaxEnergy, 1);
                }
            }

            GameObject existingPartner = GameObject.Find("JohnJacksonDuran");
            if (existingPartner != null)
            {
                Object.DestroyImmediate(existingPartner);
            }

            Vector3 spawnPos = player.transform.position - player.transform.forward * 1.6f + player.transform.right * -1.35f;
            spawnPos.y = 0f;
            CreateAllyPartner("JohnJacksonDuran", spawnPos, player.transform, JohnModelFolder, JohnMaterialPath, 1.95f, 140f);

            EditorSceneManager.MarkSceneDirty(player.scene);
            EditorSceneManager.SaveScene(player.scene);
            Debug.Log("[StreetsReign] John Jackson Duran adicionado atrás de Memphis como parceiro de equipe!");
        }

        private static void CreateLighting()
        {
            GameObject lightObj = new GameObject("Directional Light");
            Light light = lightObj.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.2f;
            light.shadows = LightShadows.Soft;
            lightObj.transform.rotation = Quaternion.Euler(50f, -35f, 0f);
        }

        private static void CreateArenaGeometry()
        {
            GameObject arenaRoot = new GameObject("Arena");

            GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            floor.name = "Arena_Floor";
            floor.transform.SetParent(arenaRoot.transform);
            floor.transform.position = new Vector3(0f, -0.5f, 0f);
            floor.transform.localScale = new Vector3(24f, 1f, 24f);
            SetRendererColor(floor, new Color(0.22f, 0.23f, 0.26f));

            CreateWall(arenaRoot.transform, "Wall_North", new Vector3(0f, 1.5f, 12f), new Vector3(24f, 3f, 1f));
            CreateWall(arenaRoot.transform, "Wall_South", new Vector3(0f, 1.5f, -12f), new Vector3(24f, 3f, 1f));
            CreateWall(arenaRoot.transform, "Wall_East", new Vector3(12f, 1.5f, 0f), new Vector3(1f, 3f, 24f));
            CreateWall(arenaRoot.transform, "Wall_West", new Vector3(-12f, 1.5f, 0f), new Vector3(1f, 3f, 24f));
        }

        private static void CreateWall(Transform parent, string wallName, Vector3 pos, Vector3 scale)
        {
            GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wall.name = wallName;
            wall.transform.SetParent(parent);
            wall.transform.position = pos;
            wall.transform.localScale = scale;
            SetRendererColor(wall, new Color(0.35f, 0.36f, 0.4f));
        }

        private static GameObject CreateFighter(string fighterName, Vector3 position, Color color, bool isPlayer, float maxHp, int teamId = 0, string overrideFolder = null, string overrideMat = null, float targetHeight = 1.85f)
        {
            GameObject root = new GameObject(fighterName);
            root.transform.position = position;

            CharacterController cc = root.AddComponent<CharacterController>();
            cc.center = new Vector3(0f, 1f, 0f);
            cc.height = 2f;
            cc.radius = 0.32f;
            cc.skinWidth = 0.02f;
            cc.minMoveDistance = 0f;

            string customFolder = overrideFolder ?? (isPlayer ? PlayerModelFolder : EnemyJackModelFolder);
            string customMat = overrideMat ?? (isPlayer ? PlayerMaterialPath : EnemyJackMaterialPath);
            bool attachedCustom = TryAttachCustomModel(root.transform, customFolder, customMat, targetHeight);
            if (!attachedCustom)
            {
                GameObject visual = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                visual.name = "Visual";
                visual.transform.SetParent(root.transform);
                visual.transform.localPosition = new Vector3(0f, 1f, 0f);
                Object.DestroyImmediate(visual.GetComponent<Collider>());
                SetRendererColor(visual, color);

                // Visor para indicar a frente do personagem
                GameObject visor = GameObject.CreatePrimitive(PrimitiveType.Cube);
                visor.name = "Visor";
                visor.transform.SetParent(visual.transform);
                visor.transform.localPosition = new Vector3(0f, 0.45f, 0.38f);
                visor.transform.localScale = new Vector3(0.55f, 0.2f, 0.3f);
                Object.DestroyImmediate(visor.GetComponent<Collider>());
                SetRendererColor(visor, Color.white);
            }

            CombatantHealth health = root.AddComponent<CombatantHealth>();
            health.Configure(fighterName, maxHp, 100f, teamId);

            if (isPlayer)
            {
                root.AddComponent<PlayerInputReader>();
            }

            FighterController fighter = root.AddComponent<FighterController>();
            SerializedObject serializedFighter = new SerializedObject(fighter);
            serializedFighter.FindProperty("isPlayer").boolValue = isPlayer;
            serializedFighter.ApplyModifiedPropertiesWithoutUndo();

            Hurtbox.EnsureHurtboxes(root);
            AttackHitbox.EnsureHitboxes(root);
            return root;
        }

        private static GameObject CreateAllyPartner(string allyName, Vector3 position, Transform leader, string modelFolder, string materialPath, float height, float maxHp)
        {
            GameObject ally = CreateFighter(allyName, position, new Color(0.2f, 0.8f, 0.6f), false, maxHp, 0, modelFolder, materialPath, height);
            if (leader != null)
            {
                Vector3 lookDir = leader.forward;
                lookDir.y = 0f;
                if (lookDir.sqrMagnitude > 0.01f)
                {
                    ally.transform.rotation = Quaternion.LookRotation(lookDir);
                }
            }

            AllyAIController allyAi = ally.AddComponent<AllyAIController>();
            allyAi.SetLeader(leader);
            return ally;
        }

        private static void CreateEnemy(string enemyName, Vector3 position, Color color, Transform playerTarget, float maxHp)
        {
            GameObject enemy = CreateFighter(enemyName, position, color, false, maxHp, 1, null, null, 1.80f);
            EnemyAIController ai = enemy.AddComponent<EnemyAIController>();
            ai.SetTarget(playerTarget);
        }

        private static void SetupCamera(Transform playerTransform)
        {
            GameObject camObj = new GameObject("Main Camera");
            camObj.tag = "MainCamera";
            camObj.AddComponent<UnityEngine.Camera>();
            camObj.AddComponent<AudioListener>();

            ArenaCameraController arenaCam = camObj.AddComponent<ArenaCameraController>();
            arenaCam.SetTarget(playerTransform);
            camObj.transform.position = playerTransform.position + new Vector3(0f, 2.8f, -5.5f);
            camObj.transform.LookAt(playerTransform.position + Vector3.up * 1.15f);
        }

        private static void CreateEventSystem()
        {
            GameObject eventObj = new GameObject("EventSystem");
            eventObj.AddComponent<EventSystem>();
            eventObj.AddComponent<InputSystemUIInputModule>();
        }

        private static void CreateHUD(FighterController playerFighter, PlayerInputReader inputReader)
        {
            GameObject canvasObj = new GameObject("HUD_Canvas");
            Canvas canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            canvasObj.AddComponent<GraphicRaycaster>();

            Font defaultFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            Sprite uiSprite = GetFallbackWhiteSprite();

            // Player HUD unificado estilo Urban Reign (Retrato + Mapa Corporal + Vida + Energia + Nome)
            var playerCard = CreateUrbanReignUnitCard(
                canvasObj.transform,
                "Player_HUD_Card",
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(275f, -62f),
                "1",
                "MEMPHIS",
                new Color(0.12f, 0.45f, 0.88f, 1f),
                new Color(0.85f, 0.18f, 0.18f, 1f),
                defaultFont,
                uiSprite);

            // Target Enemy HUD unificado estilo Urban Reign
            var targetCard = CreateUrbanReignUnitCard(
                canvasObj.transform,
                "Target_HUD_Card",
                new Vector2(1f, 1f),
                new Vector2(1f, 1f),
                new Vector2(-275f, -62f),
                "E",
                "ENEMIEJACK",
                new Color(0.85f, 0.22f, 0.22f, 1f),
                new Color(0.9f, 0.55f, 0.15f, 1f),
                defaultFont,
                uiSprite);

            // Combo & Move Display
            Text comboText = CreateText(canvasObj.transform, "ComboCounter", "", defaultFont, 42, TextAnchor.MiddleRight);
            comboText.rectTransform.anchorMin = new Vector2(1f, 0.65f);
            comboText.rectTransform.anchorMax = new Vector2(1f, 0.65f);
            comboText.rectTransform.anchoredPosition = new Vector2(-240f, 0f);
            comboText.rectTransform.sizeDelta = new Vector2(420f, 60f);
            comboText.color = new Color(1f, 0.85f, 0.2f);

            Text moveText = CreateText(canvasObj.transform, "MoveName", "", defaultFont, 24, TextAnchor.MiddleRight);
            moveText.rectTransform.anchorMin = new Vector2(1f, 0.60f);
            moveText.rectTransform.anchorMax = new Vector2(1f, 0.60f);
            moveText.rectTransform.anchoredPosition = new Vector2(-240f, 0f);
            moveText.rectTransform.sizeDelta = new Vector2(420f, 40f);

            // Controls Hint
            Text hintText = CreateText(canvasObj.transform, "ControlsHint", "WASD: Mover | J: Leve | K: Pesado/Uppercut | E/L: Agarrão | Espaço: Pulo | Tab/Meio: Trocar Alvo | Q: Parar Mira", defaultFont, 17, TextAnchor.LowerCenter);
            hintText.rectTransform.anchorMin = new Vector2(0.5f, 0f);
            hintText.rectTransform.anchorMax = new Vector2(0.5f, 0f);
            hintText.rectTransform.anchoredPosition = new Vector2(0f, 24f);
            hintText.rectTransform.sizeDelta = new Vector2(1100f, 36f);

            CombatHUD hud = canvasObj.AddComponent<CombatHUD>();
            hud.Bind(
                playerFighter,
                playerCard.hpFill,
                playerCard.nameText,
                targetCard.root,
                targetCard.nameText,
                targetCard.hpFill,
                comboText,
                moveText,
                playerCard.bodyMap,
                targetCard.bodyMap,
                playerCard.energySegments,
                targetCard.energySegments);

            // Mobile Controls Root
            GameObject mobileRoot = new GameObject("MobileControls_Root");
            mobileRoot.transform.SetParent(canvasObj.transform, false);
            RectTransform mobileRect = mobileRoot.AddComponent<RectTransform>();
            mobileRect.anchorMin = Vector2.zero;
            mobileRect.anchorMax = Vector2.one;
            mobileRect.offsetMin = Vector2.zero;
            mobileRect.offsetMax = Vector2.zero;

            // Virtual Stick
            Image stickBg = CreatePanel(mobileRoot.transform, "VirtualStick_BG", new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(160f, 160f), new Vector2(180f, 180f), new Color(1f, 1f, 1f, 0.18f), uiSprite);
            Image stickKnob = CreatePanel(stickBg.transform, "VirtualStick_Handle", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(80f, 80f), new Color(1f, 1f, 1f, 0.5f), uiSprite);
            MobileVirtualStick stick = stickBg.gameObject.AddComponent<MobileVirtualStick>();
            stick.Configure(inputReader, stickBg.rectTransform, stickKnob.rectTransform);

            // Action Buttons
            CreateActionButton(mobileRoot.transform, "Btn_Light", "LEVE", new Vector2(-280f, 150f), new Color(0.25f, 0.65f, 1f, 0.75f), defaultFont, uiSprite, inputReader.TriggerLightAttack);
            CreateActionButton(mobileRoot.transform, "Btn_Heavy", "PESADO", new Vector2(-140f, 220f), new Color(0.95f, 0.35f, 0.25f, 0.75f), defaultFont, uiSprite, inputReader.TriggerHeavyAttack);
            CreateActionButton(mobileRoot.transform, "Btn_Grab", "AGARRAR", new Vector2(-280f, 280f), new Color(0.8f, 0.35f, 0.95f, 0.75f), defaultFont, uiSprite, inputReader.TriggerGrab);
            CreateActionButton(mobileRoot.transform, "Btn_Jump", "PULO", new Vector2(-140f, 90f), new Color(0.3f, 0.85f, 0.45f, 0.75f), defaultFont, uiSprite, inputReader.TriggerJump);
            CreateActionButton(mobileRoot.transform, "Btn_Dodge", "ESQUIVA", new Vector2(-410f, 120f), new Color(0.2f, 0.85f, 0.9f, 0.75f), defaultFont, uiSprite, inputReader.TriggerDodge);
            CreateActionButton(mobileRoot.transform, "Btn_LockTarget", "ALVO", new Vector2(-410f, 250f), new Color(1f, 0.65f, 0.15f, 0.8f), defaultFont, uiSprite, inputReader.TriggerCycleTarget);
            CreateActionButton(mobileRoot.transform, "Btn_ClearTarget", "LIVRE", new Vector2(-540f, 250f), new Color(0.55f, 0.55f, 0.6f, 0.8f), defaultFont, uiSprite, inputReader.TriggerClearTarget);

            MobileControlsUI mobileUI = canvasObj.AddComponent<MobileControlsUI>();
            mobileUI.Configure(mobileRoot, true);

            // Toggle Mobile UI Button
            Button toggleBtn = CreateTopButton(canvasObj.transform, "Btn_ToggleMobile", "Mobile UI", new Vector2(0f, -35f), defaultFont, uiSprite);
            UnityEventTools.AddPersistentListener(toggleBtn.onClick, mobileUI.ToggleMobileControls);
        }

        private static void CreateActionButton(Transform parent, string btnName, string label, Vector2 anchoredPos, Color color, Font font, Sprite sprite, UnityEngine.Events.UnityAction action)
        {
            Image img = CreatePanel(parent, btnName, new Vector2(1f, 0f), new Vector2(1f, 0f), anchoredPos, new Vector2(115f, 115f), color, sprite);
            Button btn = img.gameObject.AddComponent<Button>();
            UnityEventTools.AddPersistentListener(btn.onClick, action);
            CreateText(img.transform, "Label", label, font, 18, TextAnchor.MiddleCenter);
        }

        private static (GameObject root, Image hpFill, Text nameText, BodyDamageMapUI bodyMap, Image[] energySegments) CreateUrbanReignUnitCard(
            Transform parent,
            string cardName,
            Vector2 anchorMin,
            Vector2 anchorMax,
            Vector2 pos,
            string slotBadge,
            string fighterName,
            Color hpColor,
            Color portraitBorderColor,
            Font font,
            Sprite sprite)
        {
            // Moldura principal escura estilo Urban Reign
            Image cardBg = CreatePanel(parent, cardName, anchorMin, anchorMax, pos, new Vector2(510f, 92f), new Color(0.18f, 0.15f, 0.17f, 0.92f), sprite);

            // Retrato à esquerda com borda colorida e número
            Image portraitBorder = CreatePanel(cardBg.transform, "PortraitBorder", new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(42f, 0f), new Vector2(68f, 72f), portraitBorderColor, sprite);
            Image portraitInner = CreatePanel(portraitBorder.transform, "PortraitInner", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(58f, 62f), new Color(0.12f, 0.12f, 0.14f, 1f), sprite);
            Text badge = CreateText(portraitInner.transform, "SlotBadge", slotBadge, font, 26, TextAnchor.UpperLeft);
            badge.rectTransform.offsetMin = new Vector2(4f, 2f);
            badge.rectTransform.offsetMax = new Vector2(-4f, -2f);

            // Mapa Corporal compacto ao lado do retrato (dentro da barra)
            BodyDamageMapUI bodyMap = CreateCompactBodyMap(cardBg.transform, "BodyMap", new Vector2(106f, 0f), sprite);

            // Barra de Vida (HP) em cima à direita
            Image hpBg = CreatePanel(cardBg.transform, "HP_BG", new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(318f, 20f), new Vector2(352f, 26f), new Color(0.05f, 0.06f, 0.08f, 0.95f), sprite);
            Image hpFill = CreateFillBar(hpBg.transform, "HP_Fill", hpColor, sprite);

            // Barra de Energia segmentada (10 gomos) abaixo do HP
            Image[] segments = new Image[10];
            float totalWidth = 352f;
            float gap = 3f;
            float segWidth = (totalWidth - gap * (segments.Length - 1)) / segments.Length;
            float startX = 142f + segWidth * 0.5f;

            for (int i = 0; i < segments.Length; i++)
            {
                float x = startX + i * (segWidth + gap);
                segments[i] = CreatePanel(cardBg.transform, $"EnergySeg_{i}", new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(x, -3f), new Vector2(segWidth, 9f), new Color(0.16f, 0.17f, 0.2f, 0.9f), sprite);
            }

            // Nome do personagem embaixo
            Text nameText = CreateText(cardBg.transform, "FighterName", fighterName, font, 20, TextAnchor.LowerLeft);
            nameText.fontStyle = FontStyle.Bold;
            nameText.rectTransform.anchorMin = new Vector2(0f, 0f);
            nameText.rectTransform.anchorMax = new Vector2(1f, 0.35f);
            nameText.rectTransform.offsetMin = new Vector2(142f, 5f);
            nameText.rectTransform.offsetMax = new Vector2(-10f, 0f);

            return (cardBg.gameObject, hpFill, nameText, bodyMap, segments);
        }

        private static BodyDamageMapUI CreateCompactBodyMap(Transform parent, string objName, Vector2 pos, Sprite sprite)
        {
            GameObject holder = new GameObject(objName);
            holder.transform.SetParent(parent, false);
            RectTransform rt = holder.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 0.5f);
            rt.anchorMax = new Vector2(0f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = new Vector2(56f, 76f);

            Image head = CreatePanel(holder.transform, "Head", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 27f), new Vector2(13f, 13f), Color.green, sprite);
            Image torso = CreatePanel(holder.transform, "Torso", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 8f), new Vector2(19f, 22f), Color.green, sprite);
            Image leftArm = CreatePanel(holder.transform, "LeftArm", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-15f, 8f), new Vector2(8f, 21f), Color.green, sprite);
            Image rightArm = CreatePanel(holder.transform, "RightArm", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(15f, 8f), new Vector2(8f, 21f), Color.green, sprite);
            Image leftLeg = CreatePanel(holder.transform, "LeftLeg", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-6f, -18f), new Vector2(8f, 24f), Color.green, sprite);
            Image rightLeg = CreatePanel(holder.transform, "RightLeg", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(6f, -18f), new Vector2(8f, 24f), Color.green, sprite);

            BodyDamageMapUI map = holder.AddComponent<BodyDamageMapUI>();
            map.Configure(head, torso, leftArm, rightArm, leftLeg, rightLeg, null);
            return map;
        }

        private static BodyDamageMapUI CreateBodyMap(Transform parent, string objName, Vector2 anchorMin, Vector2 anchorMax, Vector2 pos, Font font, Sprite sprite)
        {
            Image bg = CreatePanel(parent, objName, anchorMin, anchorMax, pos, new Vector2(130f, 165f), new Color(0f, 0f, 0f, 0.55f), sprite);
            Image head = CreatePanel(bg.transform, "Head", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 54f), new Vector2(24f, 24f), Color.green, sprite);
            Image torso = CreatePanel(bg.transform, "Torso", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 18f), new Vector2(36f, 42f), Color.green, sprite);
            Image leftArm = CreatePanel(bg.transform, "LeftArm", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-28f, 18f), new Vector2(14f, 40f), Color.green, sprite);
            Image rightArm = CreatePanel(bg.transform, "RightArm", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(28f, 18f), new Vector2(14f, 40f), Color.green, sprite);
            Image leftLeg = CreatePanel(bg.transform, "LeftLeg", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-11f, -30f), new Vector2(15f, 46f), Color.green, sprite);
            Image rightLeg = CreatePanel(bg.transform, "RightLeg", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(11f, -30f), new Vector2(15f, 46f), Color.green, sprite);

            Text regionLabel = CreateText(bg.transform, "RegionLabel", "", font, 13, TextAnchor.LowerCenter);
            regionLabel.rectTransform.offsetMin = new Vector2(2f, 4f);
            regionLabel.rectTransform.offsetMax = new Vector2(-2f, -4f);

            BodyDamageMapUI map = bg.gameObject.AddComponent<BodyDamageMapUI>();
            map.Configure(head, torso, leftArm, rightArm, leftLeg, rightLeg, regionLabel);
            return map;
        }

        private static Button CreateTopButton(Transform parent, string btnName, string label, Vector2 anchoredPos, Font font, Sprite sprite)
        {
            Image img = CreatePanel(parent, btnName, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), anchoredPos, new Vector2(160f, 36f), new Color(0.15f, 0.15f, 0.2f, 0.8f), sprite);
            Button btn = img.gameObject.AddComponent<Button>();
            CreateText(img.transform, "Label", label, font, 16, TextAnchor.MiddleCenter);
            return btn;
        }

        private static Image CreatePanel(Transform parent, string objName, Vector2 anchorMin, Vector2 anchorMax, Vector2 pos, Vector2 size, Color color, Sprite sprite)
        {
            GameObject obj = new GameObject(objName);
            obj.transform.SetParent(parent, false);
            Image img = obj.AddComponent<Image>();
            img.sprite = sprite;
            img.color = color;
            img.rectTransform.anchorMin = anchorMin;
            img.rectTransform.anchorMax = anchorMax;
            img.rectTransform.anchoredPosition = pos;
            img.rectTransform.sizeDelta = size;
            return img;
        }

        private static Image CreateFillBar(Transform parent, string objName, Color color, Sprite sprite)
        {
            GameObject obj = new GameObject(objName);
            obj.transform.SetParent(parent, false);
            Image img = obj.AddComponent<Image>();
            img.sprite = sprite;
            img.color = color;
            img.type = Image.Type.Filled;
            img.fillMethod = Image.FillMethod.Horizontal;
            img.fillAmount = 1f;
            img.rectTransform.anchorMin = Vector2.zero;
            img.rectTransform.anchorMax = Vector2.one;
            img.rectTransform.offsetMin = new Vector2(4f, 4f);
            img.rectTransform.offsetMax = new Vector2(-4f, -4f);
            return img;
        }

        private static Text CreateText(Transform parent, string objName, string content, Font font, int fontSize, TextAnchor alignment)
        {
            GameObject obj = new GameObject(objName);
            obj.transform.SetParent(parent, false);
            Text txt = obj.AddComponent<Text>();
            txt.text = content;
            txt.font = font;
            txt.fontSize = fontSize;
            txt.alignment = alignment;
            txt.color = Color.white;
            txt.rectTransform.anchorMin = Vector2.zero;
            txt.rectTransform.anchorMax = Vector2.one;
            txt.rectTransform.offsetMin = Vector2.zero;
            txt.rectTransform.offsetMax = Vector2.zero;
            return txt;
        }

        private static void SetRendererColor(GameObject obj, Color color)
        {
            Renderer rend = obj.GetComponent<Renderer>();
            if (rend != null)
            {
                Material mat = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard"));
                mat.color = color;
                rend.sharedMaterial = mat;
            }
        }

        private static bool TryAttachCustomModel(Transform parent, string folderPath, string materialSavePath, float targetHeight)
        {
            string modelPath = null;
            string[] modelGuids = AssetDatabase.FindAssets("t:Model", new[] { folderPath });
            if (modelGuids != null && modelGuids.Length > 0)
            {
                modelPath = AssetDatabase.GUIDToAssetPath(modelGuids[0]);
            }
            else if (System.IO.Directory.Exists(folderPath))
            {
                string[] fbxFiles = System.IO.Directory.GetFiles(folderPath, "*.fbx");
                if (fbxFiles.Length > 0)
                {
                    modelPath = fbxFiles[0].Replace("\\", "/");
                    AssetDatabase.ImportAsset(modelPath, ImportAssetOptions.ForceUpdate);
                }
            }

            if (string.IsNullOrEmpty(modelPath)) return false;

            // Garante que o modelo rigado esteja configurado como Humanoid e extrai texturas embutidas se necessário
            if (AssetImporter.GetAtPath(modelPath) is ModelImporter modelImporter)
            {
                bool reimport = false;
                if (modelImporter.animationType != ModelImporterAnimationType.Human)
                {
                    modelImporter.animationType = ModelImporterAnimationType.Human;
                    reimport = true;
                }

                string[] existingTex = AssetDatabase.FindAssets("t:Texture2D", new[] { folderPath });
                if (existingTex == null || existingTex.Length == 0)
                {
                    string texOutDir = folderPath + "/Textures";
                    System.IO.Directory.CreateDirectory(texOutDir);
                    modelImporter.ExtractTextures(texOutDir);
                    reimport = true;
                }

                if (reimport)
                {
                    modelImporter.SaveAndReimport();
                }
            }

            GameObject modelPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(modelPath);
            if (modelPrefab == null) return false;

            GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(modelPrefab, parent);
            instance.name = "Visual";
            instance.transform.localPosition = Vector3.zero;
            instance.transform.localRotation = Quaternion.identity;

            foreach (Collider col in instance.GetComponentsInChildren<Collider>())
            {
                Object.DestroyImmediate(col);
            }

            Animator anim = instance.GetComponent<Animator>();
            if (anim == null) anim = instance.AddComponent<Animator>();
            anim.applyRootMotion = false;
            anim.runtimeAnimatorController = GetOrCreateFighterAnimatorController(modelPath);

            // Ajusta altura real usando ossos Head/Foot quando Humanoid (evita distorção de T-Pose ou braços levantados)
            Renderer[] renderers = instance.GetComponentsInChildren<Renderer>();
            if (renderers.Length > 0)
            {
                float measuredHeight = 0f;
                float minY = float.MaxValue;

                if (anim != null && anim.isHuman)
                {
                    Transform head = anim.GetBoneTransform(HumanBodyBones.Head);
                    Transform leftFoot = anim.GetBoneTransform(HumanBodyBones.LeftFoot);
                    Transform rightFoot = anim.GetBoneTransform(HumanBodyBones.RightFoot);
                    if (head != null && (leftFoot != null || rightFoot != null))
                    {
                        float footY = leftFoot != null && rightFoot != null
                            ? Mathf.Min(leftFoot.position.y, rightFoot.position.y)
                            : (leftFoot != null ? leftFoot.position.y : rightFoot.position.y);
                        measuredHeight = (head.position.y - footY) + 0.22f;
                    }
                }

                if (measuredHeight <= 0.05f)
                {
                    Bounds combined = renderers[0].bounds;
                    for (int i = 1; i < renderers.Length; i++)
                    {
                        combined.Encapsulate(renderers[i].bounds);
                    }
                    measuredHeight = combined.size.y;
                }

                if (measuredHeight > 0.01f)
                {
                    float scaleFactor = targetHeight / measuredHeight;
                    instance.transform.localScale *= scaleFactor;
                    Physics.SyncTransforms();
                }

                // Recalcula bounds após escala para posicionar os pés exatamente no chão
                Bounds scaledBounds = renderers[0].bounds;
                for (int i = 1; i < renderers.Length; i++)
                {
                    scaledBounds.Encapsulate(renderers[i].bounds);
                }

                minY = scaledBounds.min.y;
                float footOffset = parent.position.y - minY;
                instance.transform.position += new Vector3(0f, footOffset, 0f);

                ApplyTexturesIfMissing(renderers, folderPath, materialSavePath);
            }

            return true;
        }

        private static void ApplyTexturesIfMissing(Renderer[] renderers, string folderPath, string materialSavePath)
        {
            string[] texGuids = AssetDatabase.FindAssets("t:Texture2D", new[] { folderPath });
            if (texGuids == null || texGuids.Length == 0) return;

            Texture2D baseColor = null;
            Texture2D normalMap = null;
            Texture2D metallicMap = null;

            Texture2D fallbackColor = null;
            foreach (string guid in texGuids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                string lower = path.ToLowerInvariant();
                if (lower.Contains("basecolor") || lower.Contains("albedo") || lower.Contains("diffuse"))
                {
                    baseColor = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
                }
                else if (lower.Contains("normal"))
                {
                    if (AssetImporter.GetAtPath(path) is TextureImporter importer && importer.textureType != TextureImporterType.NormalMap)
                    {
                        importer.textureType = TextureImporterType.NormalMap;
                        importer.SaveAndReimport();
                    }
                    normalMap = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
                }
                else if (lower.Contains("metallic"))
                {
                    metallicMap = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
                }
                else if (!lower.Contains("roughness") && !lower.Contains("_rm."))
                {
                    fallbackColor = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
                }
            }

            if (baseColor == null) baseColor = fallbackColor;

            if (baseColor == null) return;

            System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(materialSavePath) ?? "Assets/_Project/Art/Materials");
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(materialSavePath);
            if (mat == null)
            {
                Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
                mat = new Material(shader);
                AssetDatabase.CreateAsset(mat, materialSavePath);
            }

            mat.color = Color.white;
            if (mat.HasProperty("_BaseMap")) mat.SetTexture("_BaseMap", baseColor);
            if (mat.HasProperty("_MainTex")) mat.SetTexture("_MainTex", baseColor);
            if (normalMap != null && mat.HasProperty("_BumpMap"))
            {
                mat.SetTexture("_BumpMap", normalMap);
                mat.EnableKeyword("_NORMALMAP");
            }
            if (metallicMap != null && mat.HasProperty("_MetallicGlossMap"))
            {
                mat.SetTexture("_MetallicGlossMap", metallicMap);
            }

            EditorUtility.SetDirty(mat);
            AssetDatabase.SaveAssets();

            foreach (Renderer rend in renderers)
            {
                if (rend.sharedMaterial == null || rend.sharedMaterial.mainTexture == null)
                {
                    rend.sharedMaterial = mat;
                }
            }
        }

        [MenuItem("StreetsReign/Setup Hurtboxes on Scene Fighters")]
        public static void SetupHurtboxesOnSceneFighters()
        {
            FighterController[] fighters = Object.FindObjectsByType<FighterController>(FindObjectsSortMode.None);
            foreach (FighterController fighter in fighters)
            {
                if (fighter.TryGetComponent(out CharacterController cc))
                {
                    cc.radius = 0.32f;
                }
                Hurtbox.EnsureHurtboxes(fighter.gameObject);
                AttackHitbox.EnsureHitboxes(fighter.gameObject);
            }

            if (fighters.Length > 0)
            {
                EditorSceneManager.MarkSceneDirty(fighters[0].gameObject.scene);
                EditorSceneManager.SaveScene(fighters[0].gameObject.scene);
            }
            Debug.Log($"[StreetsReign] 6 Hurtboxes configuradas em {fighters.Length} lutador(es)!");
        }

        [MenuItem("StreetsReign/Build Fighter Animator")]
        public static void BuildFighterAnimatorMenu()
        {
            RuntimeAnimatorController defaultCtrl = GetOrCreateFighterAnimatorController(null, true);
            RuntimeAnimatorController charleneCtrl = GetOrCreateFighterAnimatorController("CharleneCampos", true);

            FighterController[] fighters = Object.FindObjectsByType<FighterController>(FindObjectsSortMode.None);
            foreach (FighterController fighter in fighters)
            {
                Animator anim = fighter.GetComponentInChildren<Animator>();
                if (anim != null)
                {
                    anim.applyRootMotion = false;
                    bool isCharlene = fighter.Health != null && fighter.Health.DisplayName.ToLowerInvariant().Contains("charlene");
                    anim.runtimeAnimatorController = isCharlene ? charleneCtrl : defaultCtrl;
                    EditorUtility.SetDirty(anim);
                }
            }

            if (fighters.Length > 0)
            {
                EditorSceneManager.MarkSceneDirty(fighters[0].gameObject.scene);
                EditorSceneManager.SaveScene(fighters[0].gameObject.scene);
            }

            Debug.Log($"[StreetsReign] Animators (Memphis + Charlene) reconstruídos e aplicados em {fighters.Length} lutador(es)!");
        }

        private static RuntimeAnimatorController GetOrCreateFighterAnimatorController(string modelPath, bool forceRebuild = false)
        {
            System.IO.Directory.CreateDirectory(MemphisAnimationsFolder);
            System.IO.Directory.CreateDirectory(EnemyJackAnimationsFolder);
            System.IO.Directory.CreateDirectory(CharleneAnimationsFolder);
            ConfigureAnimationClipsInFolder(AnimationsRootFolder);

            string lowerModel = string.IsNullOrEmpty(modelPath) ? "" : modelPath.ToLowerInvariant();
            string preferredFolder = MemphisAnimationsFolder;
            string targetControllerPath = AnimatorControllerPath;

            if (lowerModel.Contains("charlene") && AssetDatabase.FindAssets("t:AnimationClip", new[] { CharleneAnimationsFolder }).Length > 0)
            {
                preferredFolder = CharleneAnimationsFolder;
                targetControllerPath = CharleneAnimatorControllerPath;
            }
            else if (lowerModel.Contains("enemiejack") && AssetDatabase.FindAssets("t:AnimationClip", new[] { EnemyJackAnimationsFolder }).Length > 0)
            {
                preferredFolder = EnemyJackAnimationsFolder;
                targetControllerPath = EnemyJackAnimatorControllerPath;
            }

            AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(targetControllerPath);
            if (controller != null && !forceRebuild)
            {
                return controller;
            }

            if (controller == null)
            {
                controller = AnimatorController.CreateAnimatorControllerAtPath(targetControllerPath);
            }
            else
            {
                // Preserva o GUID do asset limpando parâmetros e estados no lugar
                while (controller.parameters.Length > 0)
                {
                    controller.RemoveParameter(0);
                }
                var sm = controller.layers[0].stateMachine;
                foreach (var transition in sm.anyStateTransitions) sm.RemoveAnyStateTransition(transition);
                foreach (var child in sm.states) sm.RemoveState(child.state);
            }
            controller.AddParameter("MoveSpeed", AnimatorControllerParameterType.Float);
            controller.AddParameter("IsRunning", AnimatorControllerParameterType.Bool);
            controller.AddParameter("IdleTime", AnimatorControllerParameterType.Float);
            controller.AddParameter("IsGrounded", AnimatorControllerParameterType.Bool);
            controller.AddParameter("IsAirborneHit", AnimatorControllerParameterType.Bool);
            controller.AddParameter("ComboStep", AnimatorControllerParameterType.Int);
            controller.AddParameter("TurnBack", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("LightAttack", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("LightAttack2", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("LightAttack3", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("LightAttack4", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("HeavyAttack", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("Launcher", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("Grab", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("Hit", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("HitRight", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("Hit3", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("UppercutHit", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("StandUp", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("RunningJump", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("StandingJump", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("Dodge", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("KO", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("KO_HeavyBack", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("KO_LightBack", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("KO_HeavyFront", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("KO_LeftLight", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("KO_RightLight", AnimatorControllerParameterType.Trigger);

            AnimationClip standByClip = FindClipByKeywords(modelPath, "stand by2") ?? FindClipByKeywords(modelPath, "stand by");
            AnimationClip idleClip = standByClip ?? FindClipByKeywords(modelPath, "idle");
            AnimationClip walkClip = FindClipByKeywords(modelPath, "running", "turn|jump")
                                  ?? FindClipByKeywords(modelPath, "start walking");
            AnimationClip sprintClip = FindClipByKeywords(modelPath, "sprint") ?? walkClip;
            AnimationClip punchClip = FindClipByKeywords(modelPath, "first hit light kick")
                                   ?? FindClipByKeywords(modelPath, "punch left")
                                   ?? FindClipByKeywords(modelPath, "punch");
            AnimationClip rightPunchClip = FindClipByKeywords(modelPath, "second hit light kick")
                                        ?? FindClipByKeywords(modelPath, "right punching")
                                        ?? FindClipByKeywords(modelPath, "right punch");
            AnimationClip roundhouseClip = FindClipByKeywords(modelPath, "third hit light kick")
                                        ?? FindClipByKeywords(modelPath, "left roundhouse")
                                        ?? FindClipByKeywords(modelPath, "roundhouse");
            AnimationClip crescentClip = FindClipByKeywords(modelPath, "four hit light kick")
                                      ?? FindClipByKeywords(modelPath, "inside crescent")
                                      ?? FindClipByKeywords(modelPath, "crescent");
            AnimationClip uppercutClip = FindClipByKeywords(modelPath, "uppercut", "received");
            AnimationClip uppercutReceivedClip = FindClipByKeywords(modelPath, "uppercut received") ?? FindClipByKeywords(modelPath, "received");
            AnimationClip standingUpClip = FindClipByKeywords(modelPath, "standing up");
            AnimationClip runningJumpClip = FindClipByKeywords(modelPath, "running jump") ?? FindClipByKeywords(modelPath, "jump", "standing");
            AnimationClip standingJumpClip = FindClipByKeywords(modelPath, "jump standing") ?? FindClipByKeywords(modelPath, "standing jump");
            AnimationClip takingLeftPunchClip = FindClipByKeywords(modelPath, "taking left punch") ?? FindClipByKeywords(modelPath, "taking left");
            AnimationClip takingRightPunchClip = FindClipByKeywords(modelPath, "taking right punch") ?? FindClipByKeywords(modelPath, "taking right");
            AnimationClip taking3Clip = FindClipByKeywords(modelPath, "taking 3") ?? FindClipByKeywords(modelPath, "3 golpe");

            var root = controller.layers[0].stateMachine;
            var idleState = root.AddState("Idle");
            idleState.motion = idleClip;
            idleState.iKOnFeet = true;
            root.defaultState = idleState;

            var standByState = root.AddState("StandBy");
            standByState.motion = standByClip;
            standByState.iKOnFeet = true;

            var walkState = root.AddState("Walk");
            walkState.motion = walkClip;
            walkState.iKOnFeet = true;

            var runState = root.AddState("Run");
            runState.motion = sprintClip;
            runState.iKOnFeet = true;
            runState.speed = 1.15f;

            var lightAttackState = root.AddState("LightAttack");
            lightAttackState.motion = punchClip;
            lightAttackState.speed = 1.45f;

            var lightAttack2State = root.AddState("LightAttack2");
            lightAttack2State.motion = rightPunchClip ?? punchClip;
            lightAttack2State.speed = 1.45f;

            var lightAttack3State = root.AddState("LightAttack3");
            lightAttack3State.motion = roundhouseClip ?? rightPunchClip ?? punchClip;
            lightAttack3State.speed = 1.35f;

            var lightAttack4State = root.AddState("LightAttack4");
            lightAttack4State.motion = crescentClip ?? roundhouseClip ?? punchClip;
            lightAttack4State.speed = 1.35f;

            var launcherState = root.AddState("Launcher");
            launcherState.motion = uppercutClip;
            launcherState.speed = 1.25f;

            var uppercutHitState = root.AddState("UppercutHit");
            uppercutHitState.motion = uppercutReceivedClip;

            var standingUpState = root.AddState("StandingUp");
            standingUpState.motion = standingUpClip ?? standByClip;
            standingUpState.speed = 1.85f;

            var runningJumpState = root.AddState("RunningJump");
            runningJumpState.motion = runningJumpClip ?? walkClip;

            var standingJumpState = root.AddState("StandingJump");
            standingJumpState.motion = standingJumpClip ?? runningJumpClip ?? standByClip;

            var hitState = root.AddState("Hit");
            hitState.motion = takingLeftPunchClip;

            var hitRightState = root.AddState("HitRight");
            hitRightState.motion = takingRightPunchClip ?? takingLeftPunchClip;

            var hit3State = root.AddState("Hit3");
            hit3State.motion = taking3Clip ?? takingRightPunchClip ?? takingLeftPunchClip;

            AnimationClip dyingWithBackClip = FindClipByKeywords(modelPath, "dying with back");
            AnimationClip dyingFrontHeavyClip = FindClipByKeywords(modelPath, "dying with front heavy") ?? FindClipByKeywords(modelPath, "front heavy");
            AnimationClip deathLightBackClip = FindClipByKeywords(modelPath, "death from back");
            AnimationClip dyingLeftLightClip = FindClipByKeywords(modelPath, "dying light left") ?? FindClipByKeywords(modelPath, "dying with left light");
            AnimationClip dyingRightLightClip = FindClipByKeywords(modelPath, "dying with right light");
            AnimationClip koClip = dyingWithBackClip ?? dyingFrontHeavyClip ?? deathLightBackClip ?? uppercutReceivedClip ?? idleClip;
            var koState = root.AddState("KO");
            koState.motion = koClip;
            if (koClip == idleClip) koState.speed = 0f;

            var koHeavyBackState = root.AddState("KO_HeavyBack");
            koHeavyBackState.motion = dyingWithBackClip ?? koClip;

            var koLightBackState = root.AddState("KO_LightBack");
            koLightBackState.motion = deathLightBackClip ?? koClip;

            var koHeavyFrontState = root.AddState("KO_HeavyFront");
            koHeavyFrontState.motion = dyingFrontHeavyClip ?? koClip;

            var koLeftLightState = root.AddState("KO_LeftLight");
            koLeftLightState.motion = dyingLeftLightClip ?? koClip;

            var koRightLightState = root.AddState("KO_RightLight");
            koRightLightState.motion = dyingRightLightClip ?? koClip;

            // Idle <-> StandBy (entra imediatamente em StandBy quando parado)
            var toStandBy = idleState.AddTransition(standByState);
            toStandBy.hasExitTime = false;
            toStandBy.duration = 0.15f;
            toStandBy.AddCondition(AnimatorConditionMode.Less, 0.1f, "MoveSpeed");

            var standByToWalk = standByState.AddTransition(walkState);
            standByToWalk.hasExitTime = false;
            standByToWalk.duration = 0.15f;
            standByToWalk.AddCondition(AnimatorConditionMode.Greater, 0.1f, "MoveSpeed");

            // Idle <-> Walk (usa Running)
            var idleToWalk = idleState.AddTransition(walkState);
            idleToWalk.hasExitTime = false;
            idleToWalk.duration = 0.12f;
            idleToWalk.AddCondition(AnimatorConditionMode.Greater, 0.1f, "MoveSpeed");

            var walkToIdle = walkState.AddTransition(idleState);
            walkToIdle.hasExitTime = false;
            walkToIdle.duration = 0.15f;
            walkToIdle.AddCondition(AnimatorConditionMode.Less, 0.1f, "MoveSpeed");

            // Walk <-> Run (duplo toque W/A/S/D usa Sprint)
            var walkToRun = walkState.AddTransition(runState);
            walkToRun.hasExitTime = false;
            walkToRun.duration = 0.12f;
            walkToRun.AddCondition(AnimatorConditionMode.If, 0f, "IsRunning");

            var runToWalk = runState.AddTransition(walkState);
            runToWalk.hasExitTime = false;
            runToWalk.duration = 0.15f;
            runToWalk.AddCondition(AnimatorConditionMode.IfNot, 0f, "IsRunning");

            var runToIdle = runState.AddTransition(idleState);
            runToIdle.hasExitTime = false;
            runToIdle.duration = 0.15f;
            runToIdle.AddCondition(AnimatorConditionMode.Less, 0.1f, "MoveSpeed");

            // AnyState -> LightAttack (Punch left)
            var anyToPunch = root.AddAnyStateTransition(lightAttackState);
            anyToPunch.hasExitTime = false;
            anyToPunch.duration = 0.05f;
            anyToPunch.AddCondition(AnimatorConditionMode.If, 0f, "LightAttack");

            var punchToIdle = lightAttackState.AddTransition(idleState);
            punchToIdle.hasExitTime = true;
            punchToIdle.exitTime = 0.78f;
            punchToIdle.duration = 0.08f;

            // AnyState -> LightAttack2 (Right Punching 2)
            var anyToPunch2 = root.AddAnyStateTransition(lightAttack2State);
            anyToPunch2.hasExitTime = false;
            anyToPunch2.duration = 0.05f;
            anyToPunch2.AddCondition(AnimatorConditionMode.If, 0f, "LightAttack2");

            var punch2ToIdle = lightAttack2State.AddTransition(idleState);
            punch2ToIdle.hasExitTime = true;
            punch2ToIdle.exitTime = 0.78f;
            punch2ToIdle.duration = 0.08f;

            // AnyState -> LightAttack3 (Left Roundhouse Kick)
            var anyToKick = root.AddAnyStateTransition(lightAttack3State);
            anyToKick.hasExitTime = false;
            anyToKick.duration = 0.05f;
            anyToKick.AddCondition(AnimatorConditionMode.If, 0f, "LightAttack3");

            var kickToIdle = lightAttack3State.AddTransition(idleState);
            kickToIdle.hasExitTime = true;
            kickToIdle.exitTime = 0.82f;
            kickToIdle.duration = 0.10f;

            // AnyState -> LightAttack4 (Inside Crescent Kick Four)
            var anyToCrescent = root.AddAnyStateTransition(lightAttack4State);
            anyToCrescent.hasExitTime = false;
            anyToCrescent.duration = 0.05f;
            anyToCrescent.AddCondition(AnimatorConditionMode.If, 0f, "LightAttack4");

            var crescentToIdle = lightAttack4State.AddTransition(idleState);
            crescentToIdle.hasExitTime = true;
            crescentToIdle.exitTime = 0.85f;
            crescentToIdle.duration = 0.10f;

            // AnyState -> Launcher (Uppercut para Heavy Attack e Launcher)
            var anyToLauncher = root.AddAnyStateTransition(launcherState);
            anyToLauncher.hasExitTime = false;
            anyToLauncher.duration = 0.05f;
            anyToLauncher.AddCondition(AnimatorConditionMode.If, 0f, "Launcher");

            var anyHeavyToLauncher = root.AddAnyStateTransition(launcherState);
            anyHeavyToLauncher.hasExitTime = false;
            anyHeavyToLauncher.duration = 0.05f;
            anyHeavyToLauncher.AddCondition(AnimatorConditionMode.If, 0f, "HeavyAttack");

            var launcherToIdle = launcherState.AddTransition(idleState);
            launcherToIdle.hasExitTime = true;
            launcherToIdle.exitTime = 0.85f;
            launcherToIdle.duration = 0.10f;

            // AnyState -> UppercutHit (quando atingido por Uppercut / Heavy / Juggle no ar)
            var anyToUppercutHit = root.AddAnyStateTransition(uppercutHitState);
            anyToUppercutHit.hasExitTime = false;
            anyToUppercutHit.canTransitionToSelf = true;
            anyToUppercutHit.duration = 0.04f;
            anyToUppercutHit.AddCondition(AnimatorConditionMode.If, 0f, "UppercutHit");

            var uppercutHitToStandUp = uppercutHitState.AddTransition(standingUpState);
            uppercutHitToStandUp.hasExitTime = true;
            uppercutHitToStandUp.exitTime = 0.85f;
            uppercutHitToStandUp.duration = 0.10f;

            // AnyState -> StandingUp (quando cai no chão após ser lançado)
            var anyToStandUp = root.AddAnyStateTransition(standingUpState);
            anyToStandUp.hasExitTime = false;
            anyToStandUp.duration = 0.08f;
            anyToStandUp.AddCondition(AnimatorConditionMode.If, 0f, "StandUp");

            var standUpToIdle = standingUpState.AddTransition(idleState);
            standUpToIdle.hasExitTime = true;
            standUpToIdle.exitTime = 0.85f;
            standUpToIdle.duration = 0.08f;

            // AnyState -> RunningJump (quando pula em movimento)
            var anyToRunningJump = root.AddAnyStateTransition(runningJumpState);
            anyToRunningJump.hasExitTime = false;
            anyToRunningJump.duration = 0.05f;
            anyToRunningJump.AddCondition(AnimatorConditionMode.If, 0f, "RunningJump");

            var jumpToWalk = runningJumpState.AddTransition(walkState);
            jumpToWalk.hasExitTime = true;
            jumpToWalk.exitTime = 0.85f;
            jumpToWalk.duration = 0.10f;
            jumpToWalk.AddCondition(AnimatorConditionMode.Greater, 0.1f, "MoveSpeed");

            var jumpToIdle = runningJumpState.AddTransition(idleState);
            jumpToIdle.hasExitTime = true;
            jumpToIdle.exitTime = 0.85f;
            jumpToIdle.duration = 0.10f;
            jumpToIdle.AddCondition(AnimatorConditionMode.Less, 0.1f, "MoveSpeed");

            // AnyState -> StandingJump (quando pula parado)
            var anyToStandingJump = root.AddAnyStateTransition(standingJumpState);
            anyToStandingJump.hasExitTime = false;
            anyToStandingJump.duration = 0.05f;
            anyToStandingJump.AddCondition(AnimatorConditionMode.If, 0f, "StandingJump");

            var standingJumpToWalk = standingJumpState.AddTransition(walkState);
            standingJumpToWalk.hasExitTime = true;
            standingJumpToWalk.exitTime = 0.85f;
            standingJumpToWalk.duration = 0.10f;
            standingJumpToWalk.AddCondition(AnimatorConditionMode.Greater, 0.1f, "MoveSpeed");

            var standingJumpToIdle = standingJumpState.AddTransition(idleState);
            standingJumpToIdle.hasExitTime = true;
            standingJumpToIdle.exitTime = 0.85f;
            standingJumpToIdle.duration = 0.10f;
            standingJumpToIdle.AddCondition(AnimatorConditionMode.Less, 0.1f, "MoveSpeed");

            // AnyState -> Hit (Taking Left Punch)
            var anyToHit = root.AddAnyStateTransition(hitState);
            anyToHit.hasExitTime = false;
            anyToHit.duration = 0.04f;
            anyToHit.AddCondition(AnimatorConditionMode.If, 0f, "Hit");

            var hitToIdle = hitState.AddTransition(idleState);
            hitToIdle.hasExitTime = true;
            hitToIdle.exitTime = 0.85f;
            hitToIdle.duration = 0.10f;

            // AnyState -> HitRight (Taking Right Punch)
            var anyToHitRight = root.AddAnyStateTransition(hitRightState);
            anyToHitRight.hasExitTime = false;
            anyToHitRight.duration = 0.04f;
            anyToHitRight.AddCondition(AnimatorConditionMode.If, 0f, "HitRight");

            var hitRightToIdle = hitRightState.AddTransition(idleState);
            hitRightToIdle.hasExitTime = true;
            hitRightToIdle.exitTime = 0.85f;
            hitRightToIdle.duration = 0.10f;

            // AnyState -> Hit3 (Taking 3 golpe)
            var anyToHit3 = root.AddAnyStateTransition(hit3State);
            anyToHit3.hasExitTime = false;
            anyToHit3.duration = 0.04f;
            anyToHit3.AddCondition(AnimatorConditionMode.If, 0f, "Hit3");

            var hit3ToIdle = hit3State.AddTransition(idleState);
            hit3ToIdle.hasExitTime = true;
            hit3ToIdle.exitTime = 0.85f;
            hit3ToIdle.duration = 0.10f;

            // AnyState -> KO (para imediatamente qualquer movimento ao zerar HP)
            var anyToKO = root.AddAnyStateTransition(koState);
            anyToKO.hasExitTime = false;
            anyToKO.duration = 0.08f;
            anyToKO.AddCondition(AnimatorConditionMode.If, 0f, "KO");

            var anyToKOHeavyBack = root.AddAnyStateTransition(koHeavyBackState);
            anyToKOHeavyBack.hasExitTime = false;
            anyToKOHeavyBack.duration = 0.05f;
            anyToKOHeavyBack.AddCondition(AnimatorConditionMode.If, 0f, "KO_HeavyBack");

            var anyToKOLightBack = root.AddAnyStateTransition(koLightBackState);
            anyToKOLightBack.hasExitTime = false;
            anyToKOLightBack.duration = 0.05f;
            anyToKOLightBack.AddCondition(AnimatorConditionMode.If, 0f, "KO_LightBack");

            var anyToKOHeavyFront = root.AddAnyStateTransition(koHeavyFrontState);
            anyToKOHeavyFront.hasExitTime = false;
            anyToKOHeavyFront.duration = 0.05f;
            anyToKOHeavyFront.AddCondition(AnimatorConditionMode.If, 0f, "KO_HeavyFront");

            var anyToKOLeftLight = root.AddAnyStateTransition(koLeftLightState);
            anyToKOLeftLight.hasExitTime = false;
            anyToKOLeftLight.duration = 0.05f;
            anyToKOLeftLight.AddCondition(AnimatorConditionMode.If, 0f, "KO_LeftLight");

            var anyToKORightLight = root.AddAnyStateTransition(koRightLightState);
            anyToKORightLight.hasExitTime = false;
            anyToKORightLight.duration = 0.05f;
            anyToKORightLight.AddCondition(AnimatorConditionMode.If, 0f, "KO_RightLight");

            EditorUtility.SetDirty(controller);
            AssetDatabase.SaveAssets();
            return controller;
        }

        private static void ConfigureAnimationClipsInFolder(string folderPath)
        {
            string[] modelGuids = AssetDatabase.FindAssets("t:Model", new[] { folderPath });
            foreach (string guid in modelGuids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (AssetImporter.GetAtPath(path) is ModelImporter importer)
                {
                    bool changed = false;
                    if (importer.animationType != ModelImporterAnimationType.Human)
                    {
                        importer.animationType = ModelImporterAnimationType.Human;
                        changed = true;
                    }

                    string lower = path.ToLowerInvariant();
                    bool shouldLoop = lower.Contains("start walking") || lower.Contains("stand by") || lower.Contains("walk") || lower.Contains("run") || lower.Contains("sprint");
                    if (lower.Contains("running to turn") || lower.Contains("dying") || lower.Contains("death") || lower.Contains("jump")) shouldLoop = false;

                    bool isAttackClip = lower.Contains("punch")
                                     || lower.Contains("right punching")
                                     || lower.Contains("roundhouse")
                                     || lower.Contains("crescent")
                                     || lower.Contains("light kick")
                                     || (lower.Contains("uppercut") && !lower.Contains("received"));
                    bool isDeathClip = lower.Contains("dying") || lower.Contains("death");

                    ModelImporterClipAnimation[] clips = importer.clipAnimations;
                    if (clips == null || clips.Length == 0)
                    {
                        clips = importer.defaultClipAnimations;
                    }

                    if (clips != null && clips.Length > 0)
                    {
                        for (int i = 0; i < clips.Length; i++)
                        {
                            if (clips[i].loopTime != shouldLoop)
                            {
                                clips[i].loopTime = shouldLoop;
                                changed = true;
                            }

                            if (isAttackClip)
                            {
                                if (!clips[i].lockRootRotation || !clips[i].keepOriginalOrientation)
                                {
                                    clips[i].lockRootRotation = true;
                                    clips[i].keepOriginalOrientation = true; // Original = mantém o mesmo +Z do Running/StandBy
                                    changed = true;
                                }
                            }
                            else if (isDeathClip)
                            {
                                if (!clips[i].lockRootHeightY || !clips[i].keepOriginalPositionY)
                                {
                                    clips[i].lockRootHeightY = true;
                                    clips[i].keepOriginalPositionY = true;
                                    changed = true;
                                }
                            }
                            else
                            {
                                if (clips[i].lockRootRotation || clips[i].lockRootPositionXZ)
                                {
                                    clips[i].lockRootRotation = false;
                                    clips[i].lockRootPositionXZ = false;
                                    changed = true;
                                }

                                if (!clips[i].lockRootHeightY || !clips[i].keepOriginalPositionY)
                                {
                                    clips[i].lockRootHeightY = true;
                                    clips[i].keepOriginalPositionY = true;
                                    changed = true;
                                }
                            }
                        }
                        if (changed) importer.clipAnimations = clips;
                    }

                    if (changed)
                    {
                        importer.SaveAndReimport();
                    }
                }
            }
        }

        private static AnimationClip FindClipByKeywords(string modelPath, string keyword, string excludeKeywords = null)
        {
            string[] excludes = string.IsNullOrEmpty(excludeKeywords) ? System.Array.Empty<string>() : excludeKeywords.Split('|');

            bool Matches(string text)
            {
                if (!text.Contains(keyword)) return false;
                foreach (string ex in excludes)
                {
                    if (!string.IsNullOrEmpty(ex) && text.Contains(ex)) return false;
                }
                return true;
            }

            if (!string.IsNullOrEmpty(modelPath))
            {
                foreach (Object subAsset in AssetDatabase.LoadAllAssetsAtPath(modelPath))
                {
                    if (subAsset is AnimationClip clip && !clip.name.StartsWith("__preview__") &&
                        Matches(clip.name.ToLowerInvariant()))
                    {
                        return clip;
                    }
                }
            }

            string[] searchFolders = new[] { MemphisAnimationsFolder };
            string lowerModel = string.IsNullOrEmpty(modelPath) ? "" : modelPath.ToLowerInvariant();
            if (lowerModel.Contains("charlene") && AssetDatabase.FindAssets("t:AnimationClip", new[] { CharleneAnimationsFolder }).Length > 0)
            {
                searchFolders = new[] { CharleneAnimationsFolder, MemphisAnimationsFolder };
            }
            else if (lowerModel.Contains("enemiejack") && AssetDatabase.FindAssets("t:AnimationClip", new[] { EnemyJackAnimationsFolder }).Length > 0)
            {
                searchFolders = new[] { EnemyJackAnimationsFolder, MemphisAnimationsFolder };
            }

            foreach (string folder in searchFolders)
            {
                if (!AssetDatabase.IsValidFolder(folder)) continue;
                string[] animGuids = AssetDatabase.FindAssets("t:AnimationClip", new[] { folder });
                foreach (string guid in animGuids)
                {
                    string path = AssetDatabase.GUIDToAssetPath(guid);
                    string combined = (path + " " + System.IO.Path.GetFileNameWithoutExtension(path)).ToLowerInvariant();
                    foreach (Object subAsset in AssetDatabase.LoadAllAssetsAtPath(path))
                    {
                        if (subAsset is AnimationClip clip && !clip.name.StartsWith("__preview__") &&
                            (Matches(combined) || Matches(clip.name.ToLowerInvariant())))
                        {
                            return clip;
                        }
                    }
                }
            }

            return null;
        }

        private static Sprite GetFallbackWhiteSprite()
        {
            Texture2D tex = Texture2D.whiteTexture;
            return Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f));
        }
    }
}
#endif
