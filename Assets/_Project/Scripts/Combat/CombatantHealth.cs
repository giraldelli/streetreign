using System;
using UnityEngine;

namespace StreetsReign.Combat
{
    /// <summary>
    /// Gerencia vida, dano, hitstun, invulnerabilidade e estado de nocaute de lutadores.
    /// </summary>
    public class CombatantHealth : MonoBehaviour
    {
        [SerializeField] private float maxHealth = 100f;
        [SerializeField] private float maxEnergy = 100f;
        [SerializeField] private float energyRegenPerSecond = 4f;
        [SerializeField] private string displayName = "Fighter";
        [SerializeField] private int teamId = 0;

        public float MaxHealth => maxHealth;
        public float CurrentHealth { get; private set; }
        public float MaxEnergy => maxEnergy;
        public float CurrentEnergy { get; private set; }
        public string DisplayName => displayName;
        public int TeamId => teamId;
        public bool IsDead => CurrentHealth <= 0f;
        public bool IsInvulnerable { get; set; }
        public MoveData LastHitMove { get; private set; }
        public bool LastHitFromBehind { get; private set; }

        public event Action<float, float> OnHealthChanged;
        public event Action<float, float> OnEnergyChanged;
        public event Action<CombatantHealth, MoveData, Vector3> OnHitReceived;
        public event Action<BodyRegion, float> OnRegionHit;
        public event Action<CombatantHealth> OnDefeated;

        private void Awake()
        {
            CurrentHealth = maxHealth;
            CurrentEnergy = maxEnergy * 0.2f; // Começa com 2 barras como no Urban Reign
        }

        private void Update()
        {
            if (IsDead || energyRegenPerSecond <= 0f || CurrentEnergy >= maxEnergy) return;
            GainEnergy(energyRegenPerSecond * Time.deltaTime);
        }

        public void Configure(string fighterName, float maxHp, float maxEn = 100f, int team = 0)
        {
            displayName = fighterName;
            maxHealth = Mathf.Max(1f, maxHp);
            maxEnergy = Mathf.Max(1f, maxEn);
            teamId = team;
            CurrentHealth = maxHealth;
            CurrentEnergy = maxEnergy * 0.2f;
            OnHealthChanged?.Invoke(CurrentHealth, maxHealth);
            OnEnergyChanged?.Invoke(CurrentEnergy, maxEnergy);
        }

        public void GainEnergy(float amount)
        {
            if (IsDead || amount <= 0f) return;
            float next = Mathf.Min(maxEnergy, CurrentEnergy + amount);
            if (!Mathf.Approximately(next, CurrentEnergy))
            {
                CurrentEnergy = next;
                OnEnergyChanged?.Invoke(CurrentEnergy, maxEnergy);
            }
        }

        public bool TrySpendEnergy(float amount)
        {
            if (CurrentEnergy < amount) return false;
            CurrentEnergy = Mathf.Max(0f, CurrentEnergy - amount);
            OnEnergyChanged?.Invoke(CurrentEnergy, maxEnergy);
            return true;
        }

        public void ResetHealth()
        {
            CurrentHealth = maxHealth;
            OnHealthChanged?.Invoke(CurrentHealth, maxHealth);
        }

        public bool TakeHit(float damage, MoveData move, Vector3 knockbackImpulse, BodyRegion hitRegion = BodyRegion.Torso, bool hitFromBehind = false)
        {
            if (IsDead || IsInvulnerable) return false;

            LastHitMove = move;
            LastHitFromBehind = hitFromBehind;
            CurrentHealth = Mathf.Max(0f, CurrentHealth - Mathf.Max(0f, damage));
            OnHealthChanged?.Invoke(CurrentHealth, maxHealth);
            OnRegionHit?.Invoke(hitRegion, damage);
            OnHitReceived?.Invoke(this, move, knockbackImpulse);

            if (CurrentHealth <= 0f)
            {
                OnDefeated?.Invoke(this);
            }

            return true;
        }
    }
}
