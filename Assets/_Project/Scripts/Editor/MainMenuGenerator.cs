#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;
using StreetsReign.Core;
using StreetsReign.UI;

namespace StreetsReign.Editor
{
    public static class MainMenuGenerator
    {
        private const string MainMenuScenePath = "Assets/_Project/Scenes/MainMenu.unity";
        private const string ArenaScenePath = "Assets/_Project/Scenes/Arena_Prototype.unity";
        private const string AnimatorControllerPath = "Assets/_Project/Art/Animations/Memphiscouro/FighterAnimatorController.controller";
        private const string CharleneAnimatorControllerPath = "Assets/_Project/Art/Animations/CharleneCampos/CharleneAnimatorController.controller";

        [MenuItem("StreetsReign/Setup Main Menu Scene")]
        public static void CreateMainMenuScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            CreateLighting();
            CreateStreetIntroBackdrop();
            Transform camTransform = CreateCamera();
            CreateEventSystem();

            (Transform stage, GameObject[] galleryModels) = CreateCharacterGalleryStage();
            CreateMenuCanvas(camTransform, stage, galleryModels);

            System.IO.Directory.CreateDirectory("Assets/_Project/Scenes");
            EditorSceneManager.SaveScene(scene, MainMenuScenePath);
            RegisterScenesInBuildSettings();
            AssetDatabase.Refresh();

            Debug.Log($"[StreetsReign] Cena MainMenu criada em {MainMenuScenePath} e registrada nas Build Settings!");
        }

        private static void RegisterScenesInBuildSettings()
        {
            var scenes = new List<EditorBuildSettingsScene>();
            if (System.IO.File.Exists(MainMenuScenePath))
                scenes.Add(new EditorBuildSettingsScene(MainMenuScenePath, true));
            if (System.IO.File.Exists(ArenaScenePath))
                scenes.Add(new EditorBuildSettingsScene(ArenaScenePath, true));
            EditorBuildSettings.scenes = scenes.ToArray();
        }

        private static void CreateLighting()
        {
            GameObject dirLight = new GameObject("Directional Light");
            Light l = dirLight.AddComponent<Light>();
            l.type = LightType.Directional;
            l.intensity = 1.15f;
            l.color = new Color(1f, 0.94f, 0.86f);
            dirLight.transform.rotation = Quaternion.Euler(42f, -30f, 0f);
        }

        private static Transform CreateCamera()
        {
            GameObject camObj = new GameObject("Main Camera");
            camObj.tag = "MainCamera";
            UnityEngine.Camera cam = camObj.AddComponent<UnityEngine.Camera>();
            cam.backgroundColor = new Color(0.06f, 0.06f, 0.09f);
            cam.clearFlags = CameraClearFlags.SolidColor;
            camObj.AddComponent<AudioListener>();
            camObj.transform.position = new Vector3(0f, 2.2f, -6f);
            camObj.transform.LookAt(new Vector3(0f, 1.1f, 0f));
            return camObj.transform;
        }

        private static void CreateStreetIntroBackdrop()
        {
            GameObject street = new GameObject("Street_Backdrop");

            GameObject road = GameObject.CreatePrimitive(PrimitiveType.Cube);
            road.name = "Asphalt_Road";
            road.transform.SetParent(street.transform);
            road.transform.position = new Vector3(0f, -0.5f, 0f);
            road.transform.localScale = new Vector3(30f, 1f, 30f);
            SetColor(road, new Color(0.12f, 0.13f, 0.15f));

            // Silhuetas de prédios urbanos ao fundo para a introdução das ruas
            CreateBlock(street.transform, "Building_Left", new Vector3(-7f, 4f, 6f), new Vector3(5f, 8f, 6f), new Color(0.18f, 0.18f, 0.22f));
            CreateBlock(street.transform, "Building_Right", new Vector3(7f, 4.5f, 6f), new Vector3(5f, 9f, 6f), new Color(0.16f, 0.17f, 0.21f));
            CreateBlock(street.transform, "Building_Back", new Vector3(0f, 5f, 10f), new Vector3(12f, 10f, 4f), new Color(0.14f, 0.14f, 0.18f));
            CreateBlock(street.transform, "Crate_01", new Vector3(-3.2f, 0.6f, 2.5f), new Vector3(1.2f, 1.2f, 1.2f), new Color(0.45f, 0.30f, 0.18f));
            CreateBlock(street.transform, "Crate_02", new Vector3(3.4f, 0.5f, 2.0f), new Vector3(1.0f, 1.0f, 1.0f), new Color(0.35f, 0.22f, 0.15f));
        }

        private static void CreateBlock(Transform parent, string blockName, Vector3 pos, Vector3 scale, Color color)
        {
            GameObject b = GameObject.CreatePrimitive(PrimitiveType.Cube);
            b.name = blockName;
            b.transform.SetParent(parent);
            b.transform.position = pos;
            b.transform.localScale = scale;
            SetColor(b, color);
        }

        private static (Transform stage, GameObject[] models) CreateCharacterGalleryStage()
        {
            GameObject stageObj = new GameObject("CharacterGalleryStage");
            stageObj.transform.position = new Vector3(-1.35f, 0.1f, -2.5f);
            stageObj.transform.rotation = Quaternion.Euler(0f, 180f, 0f);

            RuntimeAnimatorController defaultCtrl = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(AnimatorControllerPath);
            RuntimeAnimatorController charleneCtrl = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(CharleneAnimatorControllerPath);
            CharacterProfile[] profiles = GameMatchConfig.Profiles;
            GameObject[] models = new GameObject[profiles.Length];

            for (int i = 0; i < profiles.Length; i++)
            {
                CharacterProfile profile = profiles[i];
                if (string.IsNullOrEmpty(profile.modelFolder) || !AssetDatabase.IsValidFolder(profile.modelFolder)) continue;

                string[] guids = AssetDatabase.FindAssets("t:Model", new[] { profile.modelFolder });
                if (guids != null && guids.Length > 0)
                {
                    string path = AssetDatabase.GUIDToAssetPath(guids[0]);
                    if (AssetImporter.GetAtPath(path) is ModelImporter mi && mi.animationType != ModelImporterAnimationType.Human)
                    {
                        mi.animationType = ModelImporterAnimationType.Human;
                        mi.SaveAndReimport();
                    }

                    GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                    if (prefab != null)
                    {
                        GameObject inst = (GameObject)PrefabUtility.InstantiatePrefab(prefab, stageObj.transform);
                        inst.name = $"GalleryModel_{profile.id}";
                        inst.transform.localPosition = Vector3.zero;
                        inst.transform.localRotation = Quaternion.identity;

                        Animator anim = inst.GetComponent<Animator>();
                        if (anim == null) anim = inst.AddComponent<Animator>();
                        anim.applyRootMotion = false;
                        RuntimeAnimatorController ctrl = profile.id == PlayableCharacterId.CharleneCampos && charleneCtrl != null
                            ? charleneCtrl
                            : defaultCtrl;
                        if (ctrl != null) anim.runtimeAnimatorController = ctrl;

                        ScaleToHeight(inst, anim, profile.targetHeight, stageObj.transform.position.y);
                        ApplyCharacterMaterial(inst, profile.modelFolder, profile.materialPath);
                        inst.SetActive(i == 0);
                        models[i] = inst;
                    }
                }
            }

            stageObj.SetActive(false);
            return (stageObj.transform, models);
        }

        private static void ScaleToHeight(GameObject inst, Animator anim, float targetHeight, float groundY)
        {
            Renderer[] rends = inst.GetComponentsInChildren<Renderer>();
            if (rends.Length == 0) return;

            float measured = 0f;
            if (anim != null && anim.isHuman)
            {
                Transform head = anim.GetBoneTransform(HumanBodyBones.Head);
                Transform foot = anim.GetBoneTransform(HumanBodyBones.LeftFoot) ?? anim.GetBoneTransform(HumanBodyBones.RightFoot);
                if (head != null && foot != null) measured = (head.position.y - foot.position.y) + 0.22f;
            }

            if (measured <= 0.05f)
            {
                Bounds b = rends[0].bounds;
                for (int i = 1; i < rends.Length; i++) b.Encapsulate(rends[i].bounds);
                measured = b.size.y;
            }

            if (measured > 0.01f)
            {
                inst.transform.localScale *= targetHeight / measured;
                Physics.SyncTransforms();
            }

            Bounds sb = rends[0].bounds;
            for (int i = 1; i < rends.Length; i++) sb.Encapsulate(rends[i].bounds);
            inst.transform.position += new Vector3(0f, groundY - sb.min.y, 0f);
        }

        private static void ApplyCharacterMaterial(GameObject inst, string folderPath, string matPath)
        {
            string[] existingTex = AssetDatabase.FindAssets("t:Texture2D", new[] { folderPath });
            if (existingTex == null || existingTex.Length == 0)
            {
                string[] modelGuids = AssetDatabase.FindAssets("t:Model", new[] { folderPath });
                if (modelGuids != null && modelGuids.Length > 0)
                {
                    string mp = AssetDatabase.GUIDToAssetPath(modelGuids[0]);
                    if (AssetImporter.GetAtPath(mp) is ModelImporter mi)
                    {
                        string texOutDir = folderPath + "/Textures";
                        System.IO.Directory.CreateDirectory(texOutDir);
                        mi.ExtractTextures(texOutDir);
                        mi.SaveAndReimport();
                    }
                }
            }

            Material mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            if (mat == null)
            {
                string[] texGuids = AssetDatabase.FindAssets("t:Texture2D", new[] { folderPath });
                Texture2D baseColor = null;
                Texture2D fallbackColor = null;
                Texture2D normalMap = null;
                foreach (string guid in texGuids)
                {
                    string p = AssetDatabase.GUIDToAssetPath(guid);
                    string lower = p.ToLowerInvariant();
                    if (lower.Contains("basecolor") || lower.Contains("albedo") || lower.Contains("diffuse"))
                        baseColor = AssetDatabase.LoadAssetAtPath<Texture2D>(p);
                    else if (lower.Contains("normal"))
                        normalMap = AssetDatabase.LoadAssetAtPath<Texture2D>(p);
                    else if (!lower.Contains("metallic") && !lower.Contains("roughness") && !lower.Contains("_rm."))
                        fallbackColor = AssetDatabase.LoadAssetAtPath<Texture2D>(p);
                }

                if (baseColor == null) baseColor = fallbackColor;
                if (baseColor != null)
                {
                    System.IO.Directory.CreateDirectory("Assets/_Project/Art/Materials");
                    mat = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard"));
                    mat.color = Color.white;
                    if (mat.HasProperty("_BaseMap")) mat.SetTexture("_BaseMap", baseColor);
                    if (mat.HasProperty("_MainTex")) mat.SetTexture("_MainTex", baseColor);
                    if (normalMap != null && mat.HasProperty("_BumpMap"))
                    {
                        mat.SetTexture("_BumpMap", normalMap);
                        mat.EnableKeyword("_NORMALMAP");
                    }
                    AssetDatabase.CreateAsset(mat, matPath);
                    AssetDatabase.SaveAssets();
                }
            }

            if (mat != null)
            {
                foreach (Renderer rend in inst.GetComponentsInChildren<Renderer>())
                {
                    if (rend.sharedMaterial == null || rend.sharedMaterial.mainTexture == null)
                    {
                        rend.sharedMaterial = mat;
                    }
                }
            }
        }

        private static void CreateEventSystem()
        {
            GameObject ev = new GameObject("EventSystem");
            ev.AddComponent<EventSystem>();
            ev.AddComponent<InputSystemUIInputModule>();
        }

        private static void CreateMenuCanvas(Transform camTransform, Transform galleryStage, GameObject[] galleryModels)
        {
            GameObject canvasObj = new GameObject("MainMenu_Canvas");
            Canvas canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            canvasObj.AddComponent<GraphicRaycaster>();

            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            Sprite sprite = Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, 4, 4), Vector2.one * 0.5f);

            MainMenuController controller = canvasObj.AddComponent<MainMenuController>();

            // 1. INTRO PANEL (60s pulável com Espaço)
            GameObject introPanel = CreateFullScreenPanel(canvasObj.transform, "Intro_Panel", new Color(0f, 0f, 0f, 0.35f), sprite);
            CreatePanel(introPanel.transform, "Letterbox_Top", new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -55f), new Vector2(0f, 110f), Color.black, sprite);
            CreatePanel(introPanel.transform, "Letterbox_Bottom", new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0f, 75f), new Vector2(0f, 150f), Color.black, sprite);
            Text introCap = CreateText(introPanel.transform, "IntroCaption", "", font, 34, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.14f), new Vector2(1400f, 110f));
            Text introTimer = CreateText(introPanel.transform, "IntroTimer", "Pressione ESPAÇO para pular", font, 20, TextAnchor.MiddleRight, new Vector2(0.5f, 0.94f), new Vector2(1700f, 40f));
            introTimer.color = new Color(1f, 0.85f, 0.25f);
            Button skipBtn = CreateButton(introPanel.transform, "Btn_SkipIntro", "PULAR (ESPAÇO)", new Vector2(0.88f, 0.07f), new Vector2(260f, 54f), new Color(0.85f, 0.2f, 0.2f, 0.9f), font, sprite);
            UnityEventTools.AddPersistentListener(skipBtn.onClick, controller.SkipIntro);

            // 2. LOGO PANEL (STREET REIGN)
            GameObject logoPanel = CreateFullScreenPanel(canvasObj.transform, "Logo_Panel", new Color(0.05f, 0.05f, 0.08f, 0.88f), sprite);
            Image logoBadge = CreatePanel(logoPanel.transform, "Logo_Emblem", new Vector2(0.5f, 0.58f), new Vector2(0.5f, 0.58f), Vector2.zero, new Vector2(820f, 220f), new Color(0.75f, 0.12f, 0.12f, 0.95f), sprite);
            Text logoTitle = CreateText(logoBadge.transform, "Logo_Title", "STREET REIGN", font, 92, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.56f), new Vector2(800f, 140f));
            logoTitle.fontStyle = FontStyle.Bold;
            logoTitle.color = new Color(1f, 0.88f, 0.25f);
            Text logoSub = CreateText(logoBadge.transform, "Logo_Subtitle", "THE STREETS NEED A NEW BOSS", font, 26, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.18f), new Vector2(760f, 45f));
            Text logoPrompt = CreateText(logoPanel.transform, "Logo_Prompt", "Pressione ESPAÇO ou clique para continuar", font, 28, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.25f), new Vector2(900f, 60f));
            Button logoContinueBtn = CreateButton(logoPanel.transform, "Btn_LogoContinue", "ENTRAR", new Vector2(0.5f, 0.16f), new Vector2(280f, 64f), new Color(0.2f, 0.55f, 0.9f, 0.95f), font, sprite);
            UnityEventTools.AddPersistentListener(logoContinueBtn.onClick, controller.ContinueFromLogo);

            // 3. MAIN MENU PANEL
            GameObject mainPanel = CreateFullScreenPanel(canvasObj.transform, "MainMenu_Panel", new Color(0.05f, 0.05f, 0.08f, 0.78f), sprite);
            Text mainTitle = CreateText(mainPanel.transform, "Menu_Header", "STREET REIGN", font, 64, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.82f), new Vector2(800f, 90f));
            mainTitle.fontStyle = FontStyle.Bold;
            mainTitle.color = new Color(1f, 0.85f, 0.25f);

            Button spBtn = CreateButton(mainPanel.transform, "Btn_SinglePlayer", "SINGLE PLAYER (MODO HISTÓRIA)", new Vector2(0.5f, 0.62f), new Vector2(520f, 70f), new Color(0.16f, 0.45f, 0.82f, 0.95f), font, sprite);
            Button mpBtn = CreateButton(mainPanel.transform, "Btn_Multiplayer", "MULTIPLAYER (BATTLE ROYALE)", new Vector2(0.5f, 0.50f), new Vector2(520f, 70f), new Color(0.82f, 0.28f, 0.16f, 0.95f), font, sprite);
            Button charsBtn = CreateButton(mainPanel.transform, "Btn_Characters", "PERSONAGENS", new Vector2(0.5f, 0.38f), new Vector2(520f, 70f), new Color(0.22f, 0.65f, 0.42f, 0.95f), font, sprite);
            Button quitBtn = CreateButton(mainPanel.transform, "Btn_Quit", "SAIR", new Vector2(0.5f, 0.24f), new Vector2(520f, 64f), new Color(0.28f, 0.28f, 0.32f, 0.95f), font, sprite);

            UnityEventTools.AddPersistentListener(spBtn.onClick, controller.OpenSinglePlayer);
            UnityEventTools.AddPersistentListener(mpBtn.onClick, controller.OpenMultiplayer);
            UnityEventTools.AddPersistentListener(charsBtn.onClick, controller.OpenCharacters);
            UnityEventTools.AddPersistentListener(quitBtn.onClick, controller.QuitGame);

            // 4. SINGLE PLAYER PANEL
            GameObject spPanel = CreateFullScreenPanel(canvasObj.transform, "SinglePlayer_Panel", new Color(0.05f, 0.05f, 0.08f, 0.85f), sprite);
            CreateText(spPanel.transform, "SP_Title", "SINGLE PLAYER — ESCOLHA SEU LUTADOR", font, 44, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.85f), new Vector2(1100f, 70f));
            CreateCharacterPickerRow(spPanel.transform, controller, font, sprite, 0.62f);
            Text spSelectedText = CreateText(spPanel.transform, "SP_SelectedInfo", "", font, 28, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.40f), new Vector2(1000f, 100f));
            spSelectedText.color = new Color(1f, 0.88f, 0.3f);
            CreateText(spPanel.transform, "SP_SpaceHint", "Pressione ESPAÇO para iniciar a partida", font, 26, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.25f), new Vector2(800f, 50f));
            Button spStartBtn = CreateButton(spPanel.transform, "Btn_SP_Start", "INICIAR (ESPAÇO)", new Vector2(0.60f, 0.14f), new Vector2(280f, 64f), new Color(0.2f, 0.72f, 0.35f, 0.95f), font, sprite);
            Button spBackBtn = CreateButton(spPanel.transform, "Btn_SP_Back", "VOLTAR", new Vector2(0.40f, 0.14f), new Vector2(220f, 64f), new Color(0.35f, 0.35f, 0.4f, 0.95f), font, sprite);
            UnityEventTools.AddPersistentListener(spStartBtn.onClick, controller.LaunchSinglePlayerMatch);
            UnityEventTools.AddPersistentListener(spBackBtn.onClick, controller.BackToMainMenu);

            // 5. MULTIPLAYER PANEL (Teamfight / Free For All + 1x1..4x4)
            GameObject mpPanel = CreateFullScreenPanel(canvasObj.transform, "Multiplayer_Panel", new Color(0.05f, 0.05f, 0.08f, 0.85f), sprite);
            CreateText(mpPanel.transform, "MP_Title", "MULTIPLAYER (BATTLE ROYALE)", font, 44, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.88f), new Vector2(1000f, 70f));

            Button tfBtn = CreateButton(mpPanel.transform, "Btn_Teamfight", "TEAMFIGHT", new Vector2(0.38f, 0.72f), new Vector2(280f, 60f), new Color(0.2f, 0.5f, 0.85f, 0.95f), font, sprite);
            Button ffaBtn = CreateButton(mpPanel.transform, "Btn_FreeForAll", "FREE FOR ALL", new Vector2(0.62f, 0.72f), new Vector2(280f, 60f), new Color(0.85f, 0.3f, 0.2f, 0.95f), font, sprite);
            UnityEventTools.AddIntPersistentListener(tfBtn.onClick, controller.SelectMultiplayerMode, 0);
            UnityEventTools.AddIntPersistentListener(ffaBtn.onClick, controller.SelectMultiplayerMode, 1);

            for (int size = 1; size <= 4; size++)
            {
                float x = 0.29f + (size - 1) * 0.14f;
                Button sBtn = CreateButton(mpPanel.transform, $"Btn_Size_{size}x{size}", $"{size}x{size}", new Vector2(x, 0.58f), new Vector2(180f, 56f), new Color(0.25f, 0.28f, 0.34f, 0.95f), font, sprite);
                UnityEventTools.AddIntPersistentListener(sBtn.onClick, controller.SelectMultiplayerSize, size);
            }

            CreateCharacterPickerRow(mpPanel.transform, controller, font, sprite, 0.43f);
            Text mpModeTxt = CreateText(mpPanel.transform, "MP_ModeText", "MODO: TEAMFIGHT", font, 24, TextAnchor.MiddleCenter, new Vector2(0.32f, 0.29f), new Vector2(420f, 45f));
            Text mpSizeTxt = CreateText(mpPanel.transform, "MP_SizeText", "TAMANHO: 1x1", font, 24, TextAnchor.MiddleCenter, new Vector2(0.50f, 0.29f), new Vector2(360f, 45f));
            Text mpCharTxt = CreateText(mpPanel.transform, "MP_CharText", "LUTADOR: MEMPHIS", font, 24, TextAnchor.MiddleCenter, new Vector2(0.68f, 0.29f), new Vector2(420f, 45f));
            CreateText(mpPanel.transform, "MP_SpaceHint", "Pressione ESPAÇO para entrar na partida", font, 26, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.20f), new Vector2(800f, 45f));
            Button mpStartBtn = CreateButton(mpPanel.transform, "Btn_MP_Start", "ENTRAR (ESPAÇO)", new Vector2(0.60f, 0.11f), new Vector2(280f, 64f), new Color(0.2f, 0.72f, 0.35f, 0.95f), font, sprite);
            Button mpBackBtn = CreateButton(mpPanel.transform, "Btn_MP_Back", "VOLTAR", new Vector2(0.40f, 0.11f), new Vector2(220f, 64f), new Color(0.35f, 0.35f, 0.4f, 0.95f), font, sprite);
            UnityEventTools.AddPersistentListener(mpStartBtn.onClick, controller.LaunchMultiplayerMatch);
            UnityEventTools.AddPersistentListener(mpBackBtn.onClick, controller.BackToMainMenu);

            // 6. CHARACTERS GALLERY PANEL (3D à esquerda + História à direita)
            GameObject charsPanel = CreateFullScreenPanel(canvasObj.transform, "Characters_Panel", new Color(0f, 0f, 0f, 0.05f), sprite);
            CreateText(charsPanel.transform, "Gal_RotateHint", "Arraste com o mouse para girar o modelo 3D", font, 22, TextAnchor.MiddleCenter, new Vector2(0.28f, 0.12f), new Vector2(560f, 45f));
            Image storyBox = CreatePanel(charsPanel.transform, "Story_Box", new Vector2(0.72f, 0.54f), new Vector2(0.72f, 0.54f), Vector2.zero, new Vector2(760f, 580f), new Color(0.08f, 0.08f, 0.12f, 0.92f), sprite);
            Text galName = CreateText(storyBox.transform, "Gal_Name", "MEMPHIS", font, 42, TextAnchor.UpperLeft, new Vector2(0.5f, 0.88f), new Vector2(680f, 70f));
            galName.fontStyle = FontStyle.Bold;
            galName.color = new Color(1f, 0.85f, 0.25f);
            Text galStats = CreateText(storyBox.transform, "Gal_Stats", "", font, 24, TextAnchor.UpperLeft, new Vector2(0.5f, 0.74f), new Vector2(680f, 80f));
            Text galStory = CreateText(storyBox.transform, "Gal_Story", "", font, 25, TextAnchor.UpperLeft, new Vector2(0.5f, 0.38f), new Vector2(680f, 320f));

            Button prevCharBtn = CreateButton(charsPanel.transform, "Btn_PrevChar", "< ANTERIOR", new Vector2(0.58f, 0.14f), new Vector2(210f, 60f), new Color(0.22f, 0.45f, 0.78f, 0.95f), font, sprite);
            Button nextCharBtn = CreateButton(charsPanel.transform, "Btn_NextChar", "PRÓXIMO >", new Vector2(0.72f, 0.14f), new Vector2(210f, 60f), new Color(0.22f, 0.45f, 0.78f, 0.95f), font, sprite);
            Button galBackBtn = CreateButton(charsPanel.transform, "Btn_GalBack", "VOLTAR", new Vector2(0.86f, 0.14f), new Vector2(200f, 60f), new Color(0.35f, 0.35f, 0.4f, 0.95f), font, sprite);
            UnityEventTools.AddPersistentListener(prevCharBtn.onClick, controller.PrevCharacter);
            UnityEventTools.AddPersistentListener(nextCharBtn.onClick, controller.NextCharacter);
            UnityEventTools.AddPersistentListener(galBackBtn.onClick, controller.BackToMainMenu);

            controller.ConfigureReferences(
                introPanel, logoPanel, mainPanel, spPanel, mpPanel, charsPanel,
                introCap, introTimer, camTransform,
                spSelectedText, mpModeTxt, mpSizeTxt, mpCharTxt,
                galleryStage, galleryModels, galName, galStats, galStory);
        }

        private static void CreateCharacterPickerRow(Transform parent, MainMenuController controller, Font font, Sprite sprite, float yAnchor)
        {
            CharacterProfile[] profiles = GameMatchConfig.Profiles;
            int cols = 3;
            float colSpacing = 0.24f;
            float rowSpacing = 0.068f;
            float startX = 0.26f;
            float topY = yAnchor + 0.07f;

            for (int i = 0; i < profiles.Length; i++)
            {
                int row = i / cols;
                int col = i % cols;
                float x = startX + col * colSpacing;
                float y = topY - row * rowSpacing;
                Button btn = CreateButton(parent, $"Btn_Char_{i}", profiles[i].displayName.ToUpperInvariant(), new Vector2(x, y), new Vector2(330f, 50f), new Color(0.18f, 0.22f, 0.3f, 0.95f), font, sprite);
                UnityEventTools.AddIntPersistentListener(btn.onClick, controller.SelectCharacterByIndex, i);
            }
        }

        private static GameObject CreateFullScreenPanel(Transform parent, string name, Color color, Sprite sprite)
        {
            Image img = CreatePanel(parent, name, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, color, sprite);
            img.rectTransform.offsetMin = Vector2.zero;
            img.rectTransform.offsetMax = Vector2.zero;
            return img.gameObject;
        }

        private static Image CreatePanel(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, Vector2 pos, Vector2 size, Color color, Sprite sprite)
        {
            GameObject obj = new GameObject(name);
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

        private static Text CreateText(Transform parent, string name, string content, Font font, int size, TextAnchor align, Vector2 anchor, Vector2 boxSize)
        {
            GameObject obj = new GameObject(name);
            obj.transform.SetParent(parent, false);
            Text txt = obj.AddComponent<Text>();
            txt.text = content;
            txt.font = font;
            txt.fontSize = size;
            txt.alignment = align;
            txt.color = Color.white;
            txt.rectTransform.anchorMin = anchor;
            txt.rectTransform.anchorMax = anchor;
            txt.rectTransform.anchoredPosition = Vector2.zero;
            txt.rectTransform.sizeDelta = boxSize;
            return txt;
        }

        private static Button CreateButton(Transform parent, string name, string label, Vector2 anchor, Vector2 size, Color color, Font font, Sprite sprite)
        {
            Image img = CreatePanel(parent, name, anchor, anchor, Vector2.zero, size, color, sprite);
            Button btn = img.gameObject.AddComponent<Button>();
            Text txt = CreateText(img.transform, "Label", label, font, 22, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), size);
            txt.fontStyle = FontStyle.Bold;
            return btn;
        }

        private static void SetColor(GameObject obj, Color color)
        {
            Renderer rend = obj.GetComponent<Renderer>();
            if (rend != null)
            {
                Material mat = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard"));
                mat.color = color;
                rend.sharedMaterial = mat;
            }
        }
    }
}
#endif
