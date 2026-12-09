using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using StreetsReign.Combat;

namespace StreetsReign.UI
{
    /// <summary>
    /// Mapa corporal na HUD que pisca e acumula cor de dano ao vivo na região atingida.
    /// </summary>
    public class BodyDamageMapUI : MonoBehaviour
    {
        [SerializeField] private Image headImage;
        [SerializeField] private Image torsoImage;
        [SerializeField] private Image leftArmImage;
        [SerializeField] private Image rightArmImage;
        [SerializeField] private Image leftLegImage;
        [SerializeField] private Image rightLegImage;
        [SerializeField] private Text lastHitRegionText;

        [SerializeField] private float flashDuration = 0.45f;
        [SerializeField] private float regionMaxWearDamage = 45f;

        private CombatantHealth _boundHealth;
        private readonly Dictionary<BodyRegion, Image> _regionImages = new Dictionary<BodyRegion, Image>();
        private readonly Dictionary<BodyRegion, float> _regionDamage = new Dictionary<BodyRegion, float>();
        private readonly Dictionary<BodyRegion, float> _flashTimers = new Dictionary<BodyRegion, float>();

        private static readonly Color HealthyColor = new Color(0.28f, 0.85f, 0.45f, 0.9f);
        private static readonly Color WarnColor = new Color(1f, 0.78f, 0.2f, 0.95f);
        private static readonly Color CriticalColor = new Color(0.92f, 0.22f, 0.22f, 0.95f);
        private static readonly Color FlashColor = new Color(1f, 0.95f, 0.35f, 1f);

        public void Configure(
            Image head,
            Image torso,
            Image leftArm,
            Image rightArm,
            Image leftLeg,
            Image rightLeg,
            Text regionLabel)
        {
            headImage = head;
            torsoImage = torso;
            leftArmImage = leftArm;
            rightArmImage = rightArm;
            leftLegImage = leftLeg;
            rightLegImage = rightLeg;
            lastHitRegionText = regionLabel;
            RebuildLookup();
        }

        private void Awake()
        {
            RebuildLookup();
        }

        private void OnDestroy()
        {
            Unbind();
        }

        private void RebuildLookup()
        {
            _regionImages.Clear();
            if (headImage != null) _regionImages[BodyRegion.Head] = headImage;
            if (torsoImage != null) _regionImages[BodyRegion.Torso] = torsoImage;
            if (leftArmImage != null) _regionImages[BodyRegion.LeftArm] = leftArmImage;
            if (rightArmImage != null) _regionImages[BodyRegion.RightArm] = rightArmImage;
            if (leftLegImage != null) _regionImages[BodyRegion.LeftLeg] = leftLegImage;
            if (rightLegImage != null) _regionImages[BodyRegion.RightLeg] = rightLegImage;

            foreach (BodyRegion region in System.Enum.GetValues(typeof(BodyRegion)))
            {
                if (!_regionDamage.ContainsKey(region)) _regionDamage[region] = 0f;
                if (!_flashTimers.ContainsKey(region)) _flashTimers[region] = 0f;
            }
        }

        public void Bind(CombatantHealth health)
        {
            if (_boundHealth == health) return;

            Unbind();
            _boundHealth = health;
            ResetMap();

            if (_boundHealth != null)
            {
                _boundHealth.OnRegionHit += HandleRegionHit;
            }
        }

        private void Unbind()
        {
            if (_boundHealth != null)
            {
                _boundHealth.OnRegionHit -= HandleRegionHit;
                _boundHealth = null;
            }
        }

        public void ResetMap()
        {
            RebuildLookup();
            foreach (BodyRegion region in System.Enum.GetValues(typeof(BodyRegion)))
            {
                _regionDamage[region] = 0f;
                _flashTimers[region] = 0f;
                UpdateRegionColor(region);
            }

            if (lastHitRegionText != null)
            {
                lastHitRegionText.text = "";
            }
        }

        private void HandleRegionHit(BodyRegion region, float damage)
        {
            if (!_regionDamage.ContainsKey(region)) _regionDamage[region] = 0f;
            _regionDamage[region] += damage;
            _flashTimers[region] = flashDuration;

            if (lastHitRegionText != null)
            {
                lastHitRegionText.text = $"{GetRegionLabel(region)} (-{Mathf.RoundToInt(damage)})";
            }

            UpdateRegionColor(region);
        }

        private void Update()
        {
            foreach (BodyRegion region in _regionImages.Keys)
            {
                if (_flashTimers.TryGetValue(region, out float timer) && timer > 0f)
                {
                    _flashTimers[region] = Mathf.Max(0f, timer - Time.deltaTime);
                    UpdateRegionColor(region);
                }
            }
        }

        private void UpdateRegionColor(BodyRegion region)
        {
            if (!_regionImages.TryGetValue(region, out Image img) || img == null) return;

            float wear = Mathf.Clamp01(_regionDamage[region] / Mathf.Max(1f, regionMaxWearDamage));
            Color baseWear = wear < 0.5f
                ? Color.Lerp(HealthyColor, WarnColor, wear * 2f)
                : Color.Lerp(WarnColor, CriticalColor, (wear - 0.5f) * 2f);

            float flashT = _flashTimers.TryGetValue(region, out float timer) ? timer / Mathf.Max(0.01f, flashDuration) : 0f;
            img.color = Color.Lerp(baseWear, FlashColor, flashT);
        }

        private static string GetRegionLabel(BodyRegion region)
        {
            return region switch
            {
                BodyRegion.Head => "CABEÇA",
                BodyRegion.Torso => "TRONCO",
                BodyRegion.LeftArm => "BRAÇO ESQ.",
                BodyRegion.RightArm => "BRAÇO DIR.",
                BodyRegion.LeftLeg => "PERNA ESQ.",
                BodyRegion.RightLeg => "PERNA DIR.",
                _ => "CORPO"
            };
        }
    }
}
