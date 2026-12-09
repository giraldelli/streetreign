using UnityEngine;
using StreetsReign.Combat;

namespace StreetsReign.Characters
{
    /// <summary>
    /// IA de parceiro de equipe (estilo Urban Reign): acompanha o Player atrás em formação e ataca inimigos próximos.
    /// </summary>
    [RequireComponent(typeof(FighterController))]
    public class AllyAIController : MonoBehaviour
    {
        [SerializeField] private Transform leader;
        [SerializeField] private Vector3 followOffset = new Vector3(-1.35f, 0f, -1.6f);
        [SerializeField] private float engageDistance = 7.5f;
        [SerializeField] private float attackRange = 1.05f;
        [SerializeField] private float attackCooldownMin = 1.0f;
        [SerializeField] private float attackCooldownMax = 2.0f;

        private FighterController _fighter;
        private float _attackTimer;

        private void Awake()
        {
            _fighter = GetComponent<FighterController>();
            _attackTimer = Random.Range(attackCooldownMin, attackCooldownMax);
        }

        public void SetLeader(Transform playerTransform)
        {
            leader = playerTransform;
        }

        private void Update()
        {
            if (_fighter.State == FighterState.KO)
            {
                _fighter.SetAIMoveDirection(Vector3.zero);
                return;
            }

            if (_fighter.State != FighterState.IdleMove || !_fighter.IsGrounded)
            {
                _fighter.SetAIMoveDirection(Vector3.zero);
                return;
            }

            CombatantHealth nearestEnemy = FindNearestEnemy();
            if (nearestEnemy != null)
            {
                Vector3 toEnemy = nearestEnemy.transform.position - transform.position;
                toEnemy.y = 0f;
                float dist = toEnemy.magnitude;

                if (dist <= engageDistance)
                {
                    if (dist > attackRange)
                    {
                        _fighter.SetAIMoveDirection(toEnemy.normalized);
                    }
                    else
                    {
                        _fighter.SetAIMoveDirection(Vector3.zero);
                        _attackTimer -= Time.deltaTime;
                        if (_attackTimer <= 0f)
                        {
                            if (Random.value < 0.72f)
                            {
                                _fighter.TriggerAILightAttack();
                            }
                            else
                            {
                                _fighter.TriggerAIHeavyAttack();
                            }
                            _attackTimer = Random.Range(attackCooldownMin, attackCooldownMax);
                        }
                    }
                    return;
                }
            }

            // Sem inimigo por perto: mantém formação atrás do Memphis
            if (leader != null)
            {
                Vector3 targetSlot = leader.TransformPoint(followOffset);
                Vector3 toSlot = targetSlot - transform.position;
                toSlot.y = 0f;

                if (toSlot.magnitude > 0.65f)
                {
                    _fighter.SetAIMoveDirection(toSlot.normalized);
                }
                else
                {
                    _fighter.SetAIMoveDirection(Vector3.zero);
                }
            }
        }

        private CombatantHealth FindNearestEnemy()
        {
            CombatantHealth[] all = FindObjectsByType<CombatantHealth>(FindObjectsSortMode.None);
            CombatantHealth best = null;
            float bestDist = float.MaxValue;

            foreach (CombatantHealth candidate in all)
            {
                if (candidate == null || candidate.IsDead || candidate.TeamId == _fighter.Health.TeamId) continue;
                float dist = Vector3.Distance(transform.position, candidate.transform.position);
                if (dist < bestDist)
                {
                    bestDist = dist;
                    best = candidate;
                }
            }

            return best;
        }
    }
}
