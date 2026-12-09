using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using StreetsReign.Core;

namespace StreetsReign.UI
{
    /// <summary>
    /// Controla o fluxo completo do Menu: Introdução (60s pulável) -> Logo -> Menu Principal -> Modos / Galeria 3D.
    /// </summary>
    public class MainMenuController : MonoBehaviour
    {
        public enum MenuScreen
        {
            Intro,
            Logo,
            Main,
            SinglePlayer,
            Multiplayer,
            Characters
        }

        [Header("Screens")]
        [SerializeField] private GameObject introPanel;
        [SerializeField] private GameObject logoPanel;
        [SerializeField] private GameObject mainMenuPanel;
        [SerializeField] private GameObject singlePlayerPanel;
        [SerializeField] private GameObject multiplayerPanel;
        [SerializeField] private GameObject charactersPanel;

        [Header("Intro Settings")]
        [SerializeField] private float introDuration = 60f;
        [SerializeField] private Text introCaptionText;
        [SerializeField] private Text introTimerText;
        [SerializeField] private Transform introCameraTarget;

        [Header("Single Player UI")]
        [SerializeField] private Text spSelectedCharText;

        [Header("Multiplayer UI")]
        [SerializeField] private Text mpModeText;
        [SerializeField] private Text mpSizeText;
        [SerializeField] private Text mpCharText;

        [Header("Characters Gallery 3D")]
        [SerializeField] private Transform galleryStage;
        [SerializeField] private GameObject[] galleryCharacterModels;
        [SerializeField] private Text galleryNameText;
        [SerializeField] private Text galleryStatsText;
        [SerializeField] private Text galleryStoryText;
        [SerializeField] private float galleryRotateSpeed = 0.45f;

        [Header("Scene Names")]
        [SerializeField] private string gameplaySceneName = "Arena_Prototype";

        private MenuScreen _currentScreen = MenuScreen.Intro;
        private float _introElapsed;
        private int _selectedCharIndex;
        private int _selectedMpModeIndex; // 0 = Teamfight, 1 = Free For All
        private int _selectedMpTeamSize = 1; // 1..4
        private Vector3 _lastDragPos;
        private bool _isDraggingGallery;

        private static readonly string[] IntroCaptions =
        {
            "Por anos, um único chefão manteve as gangues da cidade sob controle...",
            "Mas ontem, a operação policial o colocou atrás das grades.",
            "Sem liderança, cada esquina virou território de guerra. As ruas entraram em caos.",
            "Gangues rivais disputam o poder na força bruta — e ninguém está seguro.",
            "Agora, as ruas precisam de um novo chefe. Você tem o que é preciso para reinar?"
        };

        public void ConfigureReferences(
            GameObject intro, GameObject logo, GameObject main, GameObject sp, GameObject mp, GameObject chars,
            Text introCap, Text introTimer, Transform camTarget,
            Text spChar, Text mpMode, Text mpSize, Text mpChar,
            Transform stage, GameObject[] models, Text galName, Text galStats, Text galStory)
        {
            introPanel = intro;
            logoPanel = logo;
            mainMenuPanel = main;
            singlePlayerPanel = sp;
            multiplayerPanel = mp;
            charactersPanel = chars;
            introCaptionText = introCap;
            introTimerText = introTimer;
            introCameraTarget = camTarget;
            spSelectedCharText = spChar;
            mpModeText = mpMode;
            mpSizeText = mpSize;
            mpCharText = mpChar;
            galleryStage = stage;
            galleryCharacterModels = models;
            galleryNameText = galName;
            galleryStatsText = galStats;
            galleryStoryText = galStory;
        }

        private void Start()
        {
            Time.timeScale = 1f;
            ShowScreen(MenuScreen.Intro);
            RefreshSelectionTexts();
            RefreshGallery();
        }

        private void Update()
        {
            bool spacePressed = WasSpacePressed();

            switch (_currentScreen)
            {
                case MenuScreen.Intro:
                    UpdateIntro(spacePressed);
                    break;
                case MenuScreen.Logo:
                    if (spacePressed || WasPointerClicked())
                    {
                        ShowScreen(MenuScreen.Main);
                    }
                    break;
                case MenuScreen.SinglePlayer:
                    if (spacePressed)
                    {
                        LaunchSinglePlayerMatch();
                    }
                    break;
                case MenuScreen.Multiplayer:
                    if (spacePressed)
                    {
                        LaunchMultiplayerMatch();
                    }
                    break;
                case MenuScreen.Characters:
                    UpdateGalleryRotation();
                    break;
            }
        }

        private void UpdateIntro(bool skipPressed)
        {
            _introElapsed += Time.deltaTime;

            if (introCameraTarget != null)
            {
                float t = _introElapsed / Mathf.Max(1f, introDuration);
                introCameraTarget.position = new Vector3(Mathf.Sin(t * Mathf.PI * 2f) * 3f, 2.2f, -6f + t * 4f);
                introCameraTarget.LookAt(new Vector3(0f, 1.1f, 0f));
            }

            if (introCaptionText != null)
            {
                int idx = Mathf.Clamp(Mathf.FloorToInt((_introElapsed / introDuration) * IntroCaptions.Length), 0, IntroCaptions.Length - 1);
                introCaptionText.text = IntroCaptions[idx];
            }

            if (introTimerText != null)
            {
                int remaining = Mathf.Max(0, Mathf.CeilToInt(introDuration - _introElapsed));
                introTimerText.text = $"INTRODUÇÃO  {remaining}s   |   Pressione ESPAÇO para pular";
            }

            if (skipPressed || _introElapsed >= introDuration)
            {
                ShowScreen(MenuScreen.Logo);
            }
        }

        private void UpdateGalleryRotation()
        {
            if (galleryStage == null) return;

            bool isDown = false;
            bool isHeld = false;
            Vector2 pointerPos = Vector2.zero;

            Mouse mouse = Mouse.current;
            if (mouse != null)
            {
                isDown = mouse.leftButton.wasPressedThisFrame;
                isHeld = mouse.leftButton.isPressed;
                pointerPos = mouse.position.ReadValue();
            }
#if ENABLE_LEGACY_INPUT_MANAGER
            else
            {
                isDown = UnityEngine.Input.GetMouseButtonDown(0);
                isHeld = UnityEngine.Input.GetMouseButton(0);
                pointerPos = UnityEngine.Input.mousePosition;
            }
#endif

            if (isDown)
            {
                _isDraggingGallery = true;
                _lastDragPos = pointerPos;
            }
            else if (!isHeld)
            {
                _isDraggingGallery = false;
            }

            if (_isDraggingGallery)
            {
                float deltaX = pointerPos.x - _lastDragPos.x;
                galleryStage.Rotate(Vector3.up, -deltaX * galleryRotateSpeed, Space.World);
                _lastDragPos = pointerPos;
            }
            else
            {
                galleryStage.Rotate(Vector3.up, 18f * Time.deltaTime, Space.World);
            }
        }

        public void ShowScreen(MenuScreen screen)
        {
            _currentScreen = screen;
            if (introPanel != null) introPanel.SetActive(screen == MenuScreen.Intro);
            if (logoPanel != null) logoPanel.SetActive(screen == MenuScreen.Logo);
            if (mainMenuPanel != null) mainMenuPanel.SetActive(screen == MenuScreen.Main);
            if (singlePlayerPanel != null) singlePlayerPanel.SetActive(screen == MenuScreen.SinglePlayer);
            if (multiplayerPanel != null) multiplayerPanel.SetActive(screen == MenuScreen.Multiplayer);
            if (charactersPanel != null) charactersPanel.SetActive(screen == MenuScreen.Characters);

            if (galleryStage != null)
            {
                galleryStage.gameObject.SetActive(screen == MenuScreen.Characters);
            }
        }

        // Botões do Menu Principal
        public void OpenSinglePlayer() => ShowScreen(MenuScreen.SinglePlayer);
        public void OpenMultiplayer() => ShowScreen(MenuScreen.Multiplayer);
        public void OpenCharacters()
        {
            ShowScreen(MenuScreen.Characters);
            RefreshGallery();
        }
        public void BackToMainMenu() => ShowScreen(MenuScreen.Main);
        public void SkipIntro() => ShowScreen(MenuScreen.Logo);
        public void ContinueFromLogo() => ShowScreen(MenuScreen.Main);

        public void QuitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        // Seleção de Personagem
        public void SelectCharacterByIndex(int index)
        {
            _selectedCharIndex = Mathf.Clamp(index, 0, GameMatchConfig.Profiles.Length - 1);
            RefreshSelectionTexts();
            RefreshGallery();
        }

        public void NextCharacter() => SelectCharacterByIndex((_selectedCharIndex + 1) % GameMatchConfig.Profiles.Length);
        public void PrevCharacter() => SelectCharacterByIndex((_selectedCharIndex - 1 + GameMatchConfig.Profiles.Length) % GameMatchConfig.Profiles.Length);

        // Seleção Multiplayer
        public void SelectMultiplayerMode(int modeIndex)
        {
            _selectedMpModeIndex = Mathf.Clamp(modeIndex, 0, 1);
            RefreshSelectionTexts();
        }

        public void SelectMultiplayerSize(int size)
        {
            _selectedMpTeamSize = Mathf.Clamp(size, 1, 4);
            RefreshSelectionTexts();
        }

        public void LaunchSinglePlayerMatch()
        {
            GameMatchConfig.SelectedCharacter = GameMatchConfig.Profiles[_selectedCharIndex].id;
            GameMatchConfig.SelectedMode = GameModeType.SinglePlayerStory;
            GameMatchConfig.TeamSize = 1;
            GameMatchConfig.HasCustomSelection = true;
            SceneManager.LoadScene(gameplaySceneName);
        }

        public void LaunchMultiplayerMatch()
        {
            GameMatchConfig.SelectedCharacter = GameMatchConfig.Profiles[_selectedCharIndex].id;
            GameMatchConfig.SelectedMode = _selectedMpModeIndex == 0
                ? GameModeType.MultiplayerTeamfight
                : GameModeType.MultiplayerFreeForAll;
            GameMatchConfig.TeamSize = _selectedMpTeamSize;
            GameMatchConfig.HasCustomSelection = true;
            SceneManager.LoadScene(gameplaySceneName);
        }

        private void RefreshSelectionTexts()
        {
            CharacterProfile profile = GameMatchConfig.Profiles[_selectedCharIndex];
            if (spSelectedCharText != null)
            {
                spSelectedCharText.text = $"PERSONAGEM SELECIONADO: {profile.displayName.ToUpperInvariant()} ({profile.heightLabel})\nEstilo: {profile.fightingStyle}";
            }

            if (mpModeText != null)
            {
                mpModeText.text = _selectedMpModeIndex == 0 ? "MODO: TEAMFIGHT" : "MODO: FREE FOR ALL";
            }

            if (mpSizeText != null)
            {
                mpSizeText.text = $"TAMANHO: {_selectedMpTeamSize}x{_selectedMpTeamSize}";
            }

            if (mpCharText != null)
            {
                mpCharText.text = $"LUTADOR: {profile.displayName.ToUpperInvariant()}";
            }
        }

        private void RefreshGallery()
        {
            if (galleryCharacterModels != null)
            {
                for (int i = 0; i < galleryCharacterModels.Length; i++)
                {
                    if (galleryCharacterModels[i] != null)
                    {
                        galleryCharacterModels[i].SetActive(i == _selectedCharIndex);
                    }
                }
            }

            CharacterProfile profile = GameMatchConfig.Profiles[_selectedCharIndex];
            if (galleryNameText != null) galleryNameText.text = profile.displayName.ToUpperInvariant();
            if (galleryStatsText != null) galleryStatsText.text = $"Altura: {profile.heightLabel}   |   HP: {profile.baseHp}\nEstilo: {profile.fightingStyle}";
            if (galleryStoryText != null) galleryStoryText.text = profile.biography;
        }

        private static bool WasSpacePressed()
        {
            Keyboard kb = Keyboard.current;
            if (kb != null) return kb.spaceKey.wasPressedThisFrame;
#if ENABLE_LEGACY_INPUT_MANAGER
            return UnityEngine.Input.GetKeyDown(KeyCode.Space);
#else
            return false;
#endif
        }

        private static bool WasPointerClicked()
        {
            Mouse mouse = Mouse.current;
            if (mouse != null) return mouse.leftButton.wasPressedThisFrame;
#if ENABLE_LEGACY_INPUT_MANAGER
            return UnityEngine.Input.GetMouseButtonDown(0);
#else
            return false;
#endif
        }
    }
}
