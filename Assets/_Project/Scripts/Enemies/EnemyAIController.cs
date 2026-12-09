using UnityEngine;
using StreetsReign.Characters;

namespace StreetsReign.Enemies
{
    /// <summary>
    /// IA básica de briga de rua em arena: aproxima-se do jogador, circula e alterna ataques leves e pesados.
    /// </summary>
    [RequireComponent(typeof(FighterController))]
    public class EnemyAIController : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private float attackRange = 1.05f;
        [SerializeField] private float preferredSpacing = 0.90f;
        [SerializeField] private float attackCooldownMin = 1.1f;
        [SerializeField] private float attackCooldownMax = 2.2f;
        [SerializeField] private float strafeSpeedFactor = 0.45f;

        private FighterController _fighter;
        private float _attackTimer;
        private float _strafeSign = 1f;
        private float _strafeChangeTimer;

        private void Awake()
        {
            _fighter = GetComponent<FighterController>();
            _attackTimer = Random.Range(attackCooldownMin, attackCooldownMax);
            _strafeSign = Random.value > 0.5f ? 1f : -1f;
        }

        public void SetTarget(Transform playerTransform)
        {
            target = playerTransform;
        }

        private void Update()
        {
            if (target == null || _fighter.State == FighterState.KO)
            {
                _fighter.SetAIMoveDirection(Vector3.zero);
                return;
            }

            if (_fighter.State != FighterState.IdleMove || !_fighter.IsGrounded)
            {
                _fighter.SetAIMoveDirection(Vector3.zero);
                return;
            }

            Vector3 toTarget = target.position - transform.position;
            toTarget.y = 0f;
            float distance = toTarget.magnitude;

            _strafeChangeTimer -= Time.deltaTime;
            if (_strafeChangeTimer <= 0f)
            {
                _strafeSign = -_strafeSign;
                _strafeChangeTimer = Random.Range(1.5f, 3.0f);
            }

            if (distance > attackRange)
            {
                _fighter.SetAIMoveDirection(toTarget.normalized);
            }
            else
            {
                Vector3 strafeDir = Vector3.Cross(Vector3.up, toTarget.normalized) * _strafeSign * strafeSpeedFactor;
                Vector3 spacingDir = distance < preferredSpacing * 0.8f ? -toTarget.normalized * 0.5f : Vector3.zero;
                _fighter.SetAIMoveDirection(strafeDir + spacingDir);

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
        }
    }
}
