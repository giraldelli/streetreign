using UnityEngine;
using UnityEngine.UI;
using StreetsReign.Characters;
using StreetsReign.Combat;

namespace StreetsReign.UI
{
    /// <summary>
    /// HUD de combate: barra de vida do jogador, barra do alvo, contador de combos e nome do golpe.
    /// </summary>
    public class CombatHUD : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private FighterController player;
        [SerializeField] private Image playerHpFill;
        [SerializeField] private Text playerHpText;
        [SerializeField] private Image[] playerEnergySegments;
        [SerializeField] private BodyDamageMapUI playerBodyMap;
        [SerializeField] private GameObject targetPanel;
        [SerializeField] private Text targetNameText;
        [SerializeField] private Image targetHpFill;
        [SerializeField] private Image[] targetEnergySegments;
        [SerializeField] private BodyDamageMapUI targetBodyMap;
        [SerializeField] private Text comboText;
        [SerializeField] private Text moveNameText;

        private static readonly Color EnergyFilledColor = new Color(0.95f, 0.96f, 0.98f, 1f);
        private static readonly Color EnergyEmptyColor = new Color(0.16f, 0.17f, 0.2f, 0.9f);

        private CombatantHealth _currentTarget;
        private float _comboFadeTimer;

        public void Bind(
            FighterController playerFighter,
            Image playerFill,
            Text playerText,
            GameObject enemyPanel,
            Text enemyName,
            Image enemyFill,
            Text comboLabel,
            Text moveLabel,
            BodyDamageMapUI pBodyMap = null,
            BodyDamageMapUI tBodyMap = null,
            Image[] pEnergySegs = null,
            Image[] tEnergySegs = null)
        {
            player = playerFighter;
            playerHpFill = playerFill;
            playerHpText = playerText;
            playerBodyMap = pBodyMap;
            playerEnergySegments = pEnergySegs;
            targetPanel = enemyPanel;
            targetNameText = enemyName;
            targetHpFill = enemyFill;
            targetBodyMap = tBodyMap;
            targetEnergySegments = tEnergySegs;
            comboText = comboLabel;
            moveNameText = moveLabel;
        }

        private void Start()
        {
            if (targetPanel != null) targetPanel.SetActive(false);
            if (comboText != null) comboText.text = "";
            if (moveNameText != null) moveNameText.text = "";

            if (player != null)
            {
                player.Health.OnHealthChanged += UpdatePlayerHealth;
                player.Health.OnEnergyChanged += UpdatePlayerEnergy;
                player.OnMoveStarted += HandleMoveStarted;
                player.OnHitLanded += HandleHitLanded;
                player.OnTargetChanged += HandleTargetChanged;
                UpdatePlayerHealth(player.Health.CurrentHealth, player.Health.MaxHealth);
                UpdatePlayerEnergy(player.Health.CurrentEnergy, player.Health.MaxEnergy);
                if (playerBodyMap != null) playerBodyMap.Bind(player.Health);
                if (playerHpText != null) playerHpText.text = player.Health.DisplayName.ToUpperInvariant();
            }
        }

        private void OnDestroy()
        {
            if (player != null)
            {
                player.Health.OnHealthChanged -= UpdatePlayerHealth;
                player.Health.OnEnergyChanged -= UpdatePlayerEnergy;
                player.OnMoveStarted -= HandleMoveStarted;
                player.OnHitLanded -= HandleHitLanded;
                player.OnTargetChanged -= HandleTargetChanged;
            }

            if (_currentTarget != null)
            {
                _currentTarget.OnHealthChanged -= UpdateTargetHealth;
                _currentTarget.OnEnergyChanged -= UpdateTargetEnergy;
            }
        }

        private void Update()
        {
            if (_comboFadeTimer > 0f)
            {
                _comboFadeTimer -= Time.deltaTime;
                if (_comboFadeTimer <= 0f)
                {
                    if (comboText != null) comboText.text = "";
                    if (moveNameText != null) moveNameText.text = "";
                }
            }
        }

        private void UpdatePlayerHealth(float current, float max)
        {
            if (playerHpFill != null) playerHpFill.fillAmount = max > 0f ? current / max : 0f;
            if (playerHpText != null && player != null)
            {
                playerHpText.text = player.Health.DisplayName.ToUpperInvariant();
            }
        }

        private void UpdatePlayerEnergy(float current, float max)
        {
            UpdateEnergySegments(playerEnergySegments, current, max);
        }

        private void UpdateTargetEnergy(float current, float max)
        {
            UpdateEnergySegments(targetEnergySegments, current, max);
        }

        private static void UpdateEnergySegments(Image[] segments, float current, float max)
        {
            if (segments == null || segments.Length == 0 || max <= 0f) return;
            float ratio = Mathf.Clamp01(current / max);
            int litCount = Mathf.FloorToInt(ratio * segments.Length + 0.001f);
            for (int i = 0; i < segments.Length; i++)
            {
                if (segments[i] != null)
                {
                    segments[i].color = i < litCount ? EnergyFilledColor : EnergyEmptyColor;
                }
            }
        }

        private void HandleMoveStarted(string moveName)
        {
            if (moveNameText != null)
            {
                moveNameText.text = moveName.ToUpperInvariant();
                _comboFadeTimer = 1.6f;
            }
        }

        private void HandleTargetChanged(CombatantHealth newTarget)
        {
            if (_currentTarget != null)
            {
                _currentTarget.OnHealthChanged -= UpdateTargetHealth;
                _currentTarget.OnEnergyChanged -= UpdateTargetEnergy;
            }

            _currentTarget = newTarget;

            if (_currentTarget == null)
            {
                if (targetPanel != null) targetPanel.SetActive(false);
                if (targetBodyMap != null) targetBodyMap.Bind(null);
                return;
            }

            _currentTarget.OnHealthChanged += UpdateTargetHealth;
            _currentTarget.OnEnergyChanged += UpdateTargetEnergy;
            if (targetPanel != null) targetPanel.SetActive(true);
            if (targetNameText != null) targetNameText.text = _currentTarget.DisplayName.ToUpperInvariant();
            if (targetBodyMap != null) targetBodyMap.Bind(_currentTarget);
            UpdateTargetHealth(_currentTarget.CurrentHealth, _currentTarget.MaxHealth);
            UpdateTargetEnergy(_currentTarget.CurrentEnergy, _currentTarget.MaxEnergy);
        }

        private void HandleHitLanded(int comboCount, MoveData move, CombatantHealth target)
        {
            if (comboText != null)
            {
                comboText.text = comboCount > 1 ? $"{comboCount} HITS!" : "HIT!";
            }

            if (moveNameText != null && move != null)
            {
                moveNameText.text = move.moveName.ToUpperInvariant();
            }

            _comboFadeTimer = 2.0f;

            if (target != null && target != _currentTarget)
            {
                if (_currentTarget != null)
                {
                    _currentTarget.OnHealthChanged -= UpdateTargetHealth;
                    _currentTarget.OnEnergyChanged -= UpdateTargetEnergy;
                }

                _currentTarget = target;
                _currentTarget.OnHealthChanged += UpdateTargetHealth;
                _currentTarget.OnEnergyChanged += UpdateTargetEnergy;
            }

            if (_currentTarget != null)
            {
                if (targetPanel != null) targetPanel.SetActive(true);
                if (targetNameText != null) targetNameText.text = _currentTarget.DisplayName.ToUpperInvariant();
                if (targetBodyMap != null) targetBodyMap.Bind(_currentTarget);
                UpdateTargetHealth(_currentTarget.CurrentHealth, _currentTarget.MaxHealth);
                UpdateTargetEnergy(_currentTarget.CurrentEnergy, _currentTarget.MaxEnergy);
            }
        }

        private void UpdateTargetHealth(float current, float max)
        {
            if (targetHpFill != null) targetHpFill.fillAmount = max > 0f ? current / max : 0f;
        }
    }
}
