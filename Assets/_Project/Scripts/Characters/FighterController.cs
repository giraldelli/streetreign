using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using StreetsReign.Combat;
using StreetsReign.Input;

namespace StreetsReign.Characters
{
    public enum FighterState
    {
        IdleMove,
        Attacking,
        Grabbing,
        Grabbed,
        Hitstun,
        Dodging,
        KO
    }

    [RequireComponent(typeof(CharacterController))]
    [RequireComponent(typeof(CombatantHealth))]
    public class FighterController : MonoBehaviour
    {
        [Header("Movement & Physics")]
        [SerializeField] private float moveSpeed = 4.2f;
        [SerializeField] private float runSpeed = 7.0f;
        [SerializeField] private float doubleTapWindow = 0.32f;
        [SerializeField] private float rotationSpeed = 14f;
        [SerializeField] private float jumpForce = 8.5f;
        [SerializeField] private float gravity = -28f;
        [SerializeField] private float juggleGravityScale = 0.68f;
        [SerializeField] private float dodgeSpeed = 12f;
        [SerializeField] private float dodgeDuration = 0.22f;

        [Header("Combat")]
        [SerializeField] private LayerMask targetMask = ~0;
        [SerializeField] private Transform cameraTransform;
        [SerializeField] private bool isPlayer = false;
        [SerializeField] private float damageMultiplier = 1f;

        public FighterState State { get; private set; } = FighterState.IdleMove;
        public CombatantHealth Health { get; private set; }
        public bool IsGrounded => _controller.isGrounded;

        public event Action<string> OnMoveStarted;
        public event Action<int, MoveData, CombatantHealth> OnHitLanded;
        public event Action<CombatantHealth> OnTargetChanged;

        public FighterController LockedTarget { get; private set; }

        private CharacterController _controller;
        private PlayerInputReader _input;
        private Renderer _renderer;
        private Animator _animator;
        private Transform _visualTransform;
        private Vector3 _baseVisualLocalPos;
        private float _calibratedLocalY;
        private bool _hasCalibratedGroundY;
        private Transform _leftFootBone;
        private Transform _rightFootBone;
        private Transform _leftToeBone;
        private Transform _rightToeBone;
        private Color _baseColor = Color.white;

        private Vector3 _velocity;
        private Vector3 _externalVelocity;
        private Vector3 _aiMoveDirection;

        private int _lightComboStep;
        private float _comboResetTimer;
        private bool _queuedNextLight;
        private Coroutine _activeActionCoroutine;
        private int _comboCounter;
        private float _comboDisplayTimer;
        private bool _canWallSplat;
        private bool _canGroundBounce;
        private bool _wasGroundedLastFrame;
        private bool _isRunning;
        private readonly float[] _lastDirectionTapTime = { -1f, -1f, -1f, -1f };
        private readonly bool[] _wasDirectionPressed = new bool[4];
        private float _idleTimer;
        private float _turnCooldown;
        private Vector3 _preTurnForward;
        private float _preTurnTimer;
        private float _wallBounceCooldown;
        private Dictionary<HitboxLimb, AttackHitbox> _hitboxes;
        private GameObject _lockOnMarker;
        private bool _autoLockEnabled = true;

        private static readonly int AnimMoveSpeed = Animator.StringToHash("MoveSpeed");
        private static readonly int AnimIsRunning = Animator.StringToHash("IsRunning");
        private static readonly int AnimIdleTime = Animator.StringToHash("IdleTime");
        private static readonly int AnimTurnBack = Animator.StringToHash("TurnBack");
        private static readonly int AnimIsGrounded = Animator.StringToHash("IsGrounded");
        private static readonly int AnimIsAirborneHit = Animator.StringToHash("IsAirborneHit");
        private static readonly int AnimComboStep = Animator.StringToHash("ComboStep");
        private static readonly int AnimLightAttack = Animator.StringToHash("LightAttack");
        private static readonly int AnimHeavyAttack = Animator.StringToHash("HeavyAttack");
        private static readonly int AnimLauncher = Animator.StringToHash("Launcher");
        private static readonly int AnimGrab = Animator.StringToHash("Grab");
        private static readonly int AnimHit = Animator.StringToHash("Hit");
        private static readonly int AnimHitRight = Animator.StringToHash("HitRight");
        private static readonly int AnimUppercutHit = Animator.StringToHash("UppercutHit");
        private static readonly int AnimUppercutHitState = Animator.StringToHash("UppercutHit");
        private static readonly int AnimStandUp = Animator.StringToHash("StandUp");
        private static readonly int AnimRunningJump = Animator.StringToHash("RunningJump");
        private static readonly int AnimStandingJump = Animator.StringToHash("StandingJump");
        private static readonly int AnimDodge = Animator.StringToHash("Dodge");
        private static readonly int AnimKO = Animator.StringToHash("KO");
        private static readonly int AnimKOHeavyBack = Animator.StringToHash("KO_HeavyBack");
        private static readonly int AnimKOLightBack = Animator.StringToHash("KO_LightBack");
        private static readonly int AnimKOHeavyFront = Animator.StringToHash("KO_HeavyFront");
        private static readonly int AnimKOLeftLight = Animator.StringToHash("KO_LeftLight");
        private static readonly int AnimKORightLight = Animator.StringToHash("KO_RightLight");

        private void Awake()
        {
            _controller = GetComponent<CharacterController>();
            _controller.radius = 0.32f;
            _controller.skinWidth = 0.02f;
            _controller.minMoveDistance = 0f;
            Health = GetComponent<CombatantHealth>();
            _input = GetComponent<PlayerInputReader>();
            _renderer = GetComponentInChildren<Renderer>();
            _animator = GetComponentInChildren<Animator>();

            Hurtbox.EnsureHurtboxes(gameObject);
            _hitboxes = AttackHitbox.EnsureHitboxes(gameObject);
            CacheVisualGrounding();

            if (_renderer != null)
            {
                _baseColor = _renderer.material.color;
            }

            if (cameraTransform == null && UnityEngine.Camera.main != null)
            {
                cameraTransform = UnityEngine.Camera.main.transform;
            }
        }

        private void OnEnable()
        {
            if (_input != null)
            {
                _input.OnLightAttackPressed += HandleLightAttack;
                _input.OnHeavyAttackPressed += HandleHeavyAttack;
                _input.OnGrabPressed += HandleGrab;
                _input.OnJumpPressed += HandleJump;
                _input.OnDodgePressed += HandleDodge;
                _input.OnCycleTargetPressed += CycleLockTarget;
                _input.OnClearTargetPressed += ClearLockTarget;
            }

            Health.OnHitReceived += HandleHitReceived;
            Health.OnDefeated += HandleDefeated;
        }

        private void Start()
        {
            if (isPlayer && _autoLockEnabled)
            {
                AcquireNearestEnemy();
            }
        }

        private void OnDisable()
        {
            if (_input != null)
            {
                _input.OnLightAttackPressed -= HandleLightAttack;
                _input.OnHeavyAttackPressed -= HandleHeavyAttack;
                _input.OnGrabPressed -= HandleGrab;
                _input.OnJumpPressed -= HandleJump;
                _input.OnDodgePressed -= HandleDodge;
                _input.OnCycleTargetPressed -= CycleLockTarget;
                _input.OnClearTargetPressed -= ClearLockTarget;
            }

            Health.OnHitReceived -= HandleHitReceived;
            Health.OnDefeated -= HandleDefeated;
        }

        private void Update()
        {
            if (State == FighterState.KO) return;

            UpdateTimers();
            HandleMovementAndGravity();
            if (isPlayer) UpdateLockOnMarker();
        }

        private void UpdateTimers()
        {
            if (State != FighterState.Attacking && _comboResetTimer > 0f)
            {
                _comboResetTimer -= Time.deltaTime;
                if (_comboResetTimer <= 0f)
                {
                    _lightComboStep = 0;
                }
            }

            if (_comboDisplayTimer > 0f)
            {
                _comboDisplayTimer -= Time.deltaTime;
                if (_comboDisplayTimer <= 0f)
                {
                    _comboCounter = 0;
                }
            }

            if (_turnCooldown > 0f)
            {
                _turnCooldown -= Time.deltaTime;
            }

            if (_preTurnTimer > 0f)
            {
                _preTurnTimer -= Time.deltaTime;
            }

            if (_wallBounceCooldown > 0f)
            {
                _wallBounceCooldown -= Time.deltaTime;
            }

            if (isPlayer)
            {
                UpdateDoubleTapSprint();
            }
        }

        private void UpdateDoubleTapSprint()
        {
            bool[] currentPressed = ReadWasdPressed();
            bool anyHeld = false;

            for (int i = 0; i < 4; i++)
            {
                if (currentPressed[i]) anyHeld = true;

                if (currentPressed[i] && !_wasDirectionPressed[i])
                {
                    if (Time.time - _lastDirectionTapTime[i] <= doubleTapWindow)
                    {
                        _isRunning = true;
                    }
                    _lastDirectionTapTime[i] = Time.time;
                }

                _wasDirectionPressed[i] = currentPressed[i];
            }

            if (!anyHeld && (_input == null || _input.MoveInput.sqrMagnitude < 0.05f))
            {
                _isRunning = false;
            }
        }

        private bool[] ReadWasdPressed()
        {
            var kb = UnityEngine.InputSystem.Keyboard.current;
            if (kb != null)
            {
                return new[]
                {
                    kb.wKey.isPressed,
                    kb.aKey.isPressed,
                    kb.sKey.isPressed,
                    kb.dKey.isPressed
                };
            }

#if ENABLE_LEGACY_INPUT_MANAGER
            return new[]
            {
                UnityEngine.Input.GetKey(KeyCode.W),
                UnityEngine.Input.GetKey(KeyCode.A),
                UnityEngine.Input.GetKey(KeyCode.S),
                UnityEngine.Input.GetKey(KeyCode.D)
            };
#else
            return new bool[4];
#endif
        }

        private void HandleMovementAndGravity()
        {
            if (State == FighterState.Grabbed) return;

            Vector3 moveDir = Vector3.zero;
            if (State == FighterState.IdleMove)
            {
                moveDir = isPlayer && _input != null
                    ? _input.GetWorldMoveDirection(cameraTransform)
                    : _aiMoveDirection;

                if (moveDir.sqrMagnitude > 0.01f)
                {
                    if (Vector3.Dot(transform.forward, moveDir.normalized) <= -0.45f && _preTurnTimer <= 0f)
                    {
                        _preTurnForward = transform.forward;
                        _preTurnTimer = 0.28f;
                    }

                    Quaternion targetRot = Quaternion.LookRotation(moveDir);
                    transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, rotationSpeed * Time.deltaTime);
                    _idleTimer = 0f;
                }
                else
                {
                    _idleTimer += Time.deltaTime;
                    if (isPlayer && LockedTarget != null && LockedTarget.State != FighterState.KO)
                    {
                        Vector3 toTarget = LockedTarget.transform.position - transform.position;
                        toTarget.y = 0f;
                        if (toTarget.sqrMagnitude > 0.01f)
                        {
                            Quaternion lockRot = Quaternion.LookRotation(toTarget.normalized);
                            transform.rotation = Quaternion.Slerp(transform.rotation, lockRot, rotationSpeed * Time.deltaTime);
                        }
                    }
                }
            }
            else
            {
                _idleTimer = 0f;
            }

            float activeGravity = (State == FighterState.Hitstun && !_controller.isGrounded)
                ? gravity * juggleGravityScale
                : gravity;

            if (_controller.isGrounded && _velocity.y < 0f)
            {
                if (_canGroundBounce && State == FighterState.Hitstun && !_wasGroundedLastFrame)
                {
                    _canGroundBounce = false;
                    _velocity.y = 6.2f;
                    HitstopController.Trigger(0.05f, 0.14f);
                }
                else
                {
                    _velocity.y = -4f;
                }
            }
            else
            {
                _velocity.y += activeGravity * Time.deltaTime;
            }

            _wasGroundedLastFrame = _controller.isGrounded;
            float knockbackDamping = State == FighterState.Hitstun ? 2.2f : 7.5f;
            _externalVelocity = Vector3.Lerp(_externalVelocity, Vector3.zero, knockbackDamping * Time.deltaTime);

            float currentSpeed = _isRunning ? runSpeed : moveSpeed;
            Vector3 horizontal = moveDir * currentSpeed + _externalVelocity;
            Vector3 finalMove = new Vector3(horizontal.x, _velocity.y, horizontal.z);
            _controller.Move(finalMove * Time.deltaTime);

            UpdateAnimatorLocomotion(moveDir.magnitude);
        }

        private void OnControllerColliderHit(ControllerColliderHit hit)
        {
            if (_wallBounceCooldown > 0f) return;
            if (State != FighterState.Hitstun && State != FighterState.KO) return;

            // Detecta colisão lateral com paredes da arena (normal quase horizontal) e aplica reflexão de bilhar
            if (Mathf.Abs(hit.normal.y) < 0.35f && _externalVelocity.sqrMagnitude > 4f)
            {
                Vector3 wallNormal = new Vector3(hit.normal.x, 0f, hit.normal.z).normalized;
                if (Vector3.Dot(_externalVelocity, wallNormal) >= 0f) return;

                _wallBounceCooldown = 0.14f;
                Vector3 reflected = Vector3.Reflect(_externalVelocity, wallNormal);
                _externalVelocity = reflected * 0.80f;

                if (_canWallSplat)
                {
                    _canWallSplat = false;
                    _velocity.y = Mathf.Max(_velocity.y, 4.2f);
                    HitstopController.Trigger(0.07f, 0.22f);
                    if (State != FighterState.KO)
                    {
                        Health.TakeHit(10f, null, Vector3.zero, BodyRegion.Torso, false);
                    }
                }
            }
        }

        public void RefreshVisualReferences()
        {
            _renderer = GetComponentInChildren<Renderer>(false);
            _animator = GetComponentInChildren<Animator>(false);
            if (_renderer != null)
            {
                _baseColor = _renderer.material.color;
            }
            Hurtbox.EnsureHurtboxes(gameObject);
            _hitboxes = AttackHitbox.EnsureHitboxes(gameObject);
            CacheVisualGrounding();
        }

        private void CacheVisualGrounding()
        {
            _visualTransform = _animator != null ? _animator.transform : null;
            _baseVisualLocalPos = _visualTransform != null ? _visualTransform.localPosition : Vector3.zero;
            _calibratedLocalY = _baseVisualLocalPos.y;
            _hasCalibratedGroundY = false;
            _leftFootBone = null;
            _rightFootBone = null;
            _leftToeBone = null;
            _rightToeBone = null;

            if (_animator != null && _animator.isHuman)
            {
                _leftFootBone = _animator.GetBoneTransform(HumanBodyBones.LeftFoot);
                _rightFootBone = _animator.GetBoneTransform(HumanBodyBones.RightFoot);
                _leftToeBone = _animator.GetBoneTransform(HumanBodyBones.LeftToes);
                _rightToeBone = _animator.GetBoneTransform(HumanBodyBones.RightToes);
            }
        }

        private void LateUpdate()
        {
            GroundVisualFeet();
        }

        /// <summary>
        /// Calibrates and maintains the visual root Y offset so feet rest on the floor in Idle
        /// without snapping frame-by-frame to heel/toe roll during walk/run steps.
        /// </summary>
        private void GroundVisualFeet()
        {
            if (_visualTransform == null || _animator == null || !_animator.isHuman) return;
            if (_leftFootBone == null && _rightFootBone == null && _leftToeBone == null && _rightToeBone == null) return;

            Vector3 localPos = _visualTransform.localPosition;
            bool shouldGround = _controller != null && _controller.enabled && _controller.isGrounded && State != FighterState.KO && _velocity.y <= 0.1f;

            if (shouldGround)
            {
                bool isIdleOrSettling = State == FighterState.IdleMove && _animator.GetFloat(AnimMoveSpeed) < 0.15f;
                if (!_hasCalibratedGroundY || isIdleOrSettling)
                {
                    float groundY = transform.position.y - _controller.skinWidth;
                    float lowestSoleY = float.MaxValue;

                    if (_leftFootBone != null) lowestSoleY = Mathf.Min(lowestSoleY, _leftFootBone.position.y - 0.06f);
                    if (_rightFootBone != null) lowestSoleY = Mathf.Min(lowestSoleY, _rightFootBone.position.y - 0.06f);
                    if (_leftToeBone != null) lowestSoleY = Mathf.Min(lowestSoleY, _leftToeBone.position.y - 0.02f);
                    if (_rightToeBone != null) lowestSoleY = Mathf.Min(lowestSoleY, _rightToeBone.position.y - 0.02f);

                    if (lowestSoleY < float.MaxValue)
                    {
                        float deltaY = groundY - lowestSoleY;
                        if (Mathf.Abs(deltaY) > 0.008f || !_hasCalibratedGroundY)
                        {
                            float desiredY = Mathf.Clamp(localPos.y + deltaY, _baseVisualLocalPos.y - 0.60f, _baseVisualLocalPos.y + 0.40f);
                            _calibratedLocalY = _hasCalibratedGroundY
                                ? Mathf.Lerp(_calibratedLocalY, desiredY, 10f * Time.deltaTime)
                                : desiredY;
                            _hasCalibratedGroundY = true;
                        }
                    }
                }

                localPos.y = Mathf.Lerp(localPos.y, _calibratedLocalY, 14f * Time.deltaTime);
            }
            else
            {
                localPos.y = Mathf.Lerp(localPos.y, _baseVisualLocalPos.y, 12f * Time.deltaTime);
            }

            _visualTransform.localPosition = localPos;
        }

        public void ApplyProfileModifiers(float speedMult, float dmgMult)
        {
            moveSpeed *= Mathf.Max(0.5f, speedMult);
            runSpeed *= Mathf.Max(0.5f, speedMult);
            damageMultiplier = Mathf.Max(0.5f, dmgMult);
        }

        public void SetAIMoveDirection(Vector3 worldDir)
        {
            _aiMoveDirection = worldDir.sqrMagnitude > 0.01f ? worldDir.normalized : Vector3.zero;
        }

        public void TriggerAILightAttack() => HandleLightAttack();
        public void TriggerAIHeavyAttack() => HandleHeavyAttack();

        private void HandleJump()
        {
            if (State != FighterState.IdleMove || !_controller.isGrounded) return;
            _velocity.y = jumpForce;

            bool isMoving = (isPlayer && _input != null && _input.MoveInput.sqrMagnitude > 0.05f)
                         || _aiMoveDirection.sqrMagnitude > 0.05f;
            if (isMoving)
            {
                SetAnimTrigger(AnimRunningJump);
            }
            else
            {
                SetAnimTrigger(AnimStandingJump);
            }
        }

        private void HandleDodge()
        {
            if (State != FighterState.IdleMove || !_controller.isGrounded) return;

            Vector3 dodgeDir = isPlayer && _input != null
                ? _input.GetWorldMoveDirection(cameraTransform)
                : _aiMoveDirection;

            if (dodgeDir.sqrMagnitude < 0.05f)
            {
                dodgeDir = -transform.forward;
            }

            StartActionCoroutine(DodgeRoutine(dodgeDir.normalized));
        }

        private void HandleLightAttack()
        {
            if (State == FighterState.Attacking)
            {
                _queuedNextLight = true;
                return;
            }

            if (State != FighterState.IdleMove) return;

            if (!_controller.isGrounded)
            {
                ExecuteMove(DefaultMoveset.AirLight, true);
                return;
            }

            // W + Light Attack executa diretamente o 3º golpe (Left Roundhouse Kick)
            if (isPlayer && _input != null && _input.MoveInput.y > 0.25f)
            {
                _lightComboStep = 0;
                ExecuteMove(DefaultMoveset.LightCombo[2], false);
                return;
            }

            // A ou D + Light Attack executa diretamente o Right Punching
            if (isPlayer && _input != null && Mathf.Abs(_input.MoveInput.x) > 0.25f)
            {
                _lightComboStep = 0;
                ExecuteMove(DefaultMoveset.LightCombo[1], false);
                return;
            }

            DirectionalContext dir = GetCurrentDirectionalContext();
            if (dir == DirectionalContext.Forward && _lightComboStep == 0)
            {
                ExecuteMove(DefaultMoveset.ForwardLight, false);
                return;
            }

            if (dir == DirectionalContext.Back && _lightComboStep == 0)
            {
                ExecuteMove(DefaultMoveset.BackLight, false);
                return;
            }

            MoveData comboMove = DefaultMoveset.LightCombo[_lightComboStep % DefaultMoveset.LightCombo.Length];
            _lightComboStep = (_lightComboStep + 1) % DefaultMoveset.LightCombo.Length;
            _comboResetTimer = 0.85f;
            ExecuteMove(comboMove, false);
        }

        private void HandleHeavyAttack()
        {
            if (State != FighterState.IdleMove) return;

            if (!_controller.isGrounded)
            {
                ExecuteMove(DefaultMoveset.AirHeavySlam, true);
                return;
            }

            DirectionalContext dir = GetCurrentDirectionalContext();
            MoveData move = dir switch
            {
                DirectionalContext.Back => DefaultMoveset.ForwardHeavyLauncher,
                DirectionalContext.Forward => DefaultMoveset.BackHeavySweep,
                _ => DefaultMoveset.NeutralHeavy
            };

            _lightComboStep = 0;
            ExecuteMove(move, false);
        }

        private void HandleGrab()
        {
            if (State != FighterState.IdleMove || !_controller.isGrounded) return;

            FighterController victim = FindBestTarget(DefaultMoveset.GrabThrow.range, DefaultMoveset.GrabThrow.hitRadius);
            if (victim == null || victim.State == FighterState.KO || victim.State == FighterState.Grabbed) return;

            StartActionCoroutine(GrabThrowRoutine(victim));
        }

        private DirectionalContext GetCurrentDirectionalContext()
        {
            if (isPlayer && _input != null)
            {
                if (_preTurnTimer > 0f && _input.MoveInput.sqrMagnitude >= 0.15f)
                {
                    Vector3 worldInput = _input.GetWorldMoveDirection(cameraTransform);
                    if (worldInput.sqrMagnitude > 0.01f && Vector3.Dot(_preTurnForward, worldInput.normalized) <= -0.45f)
                    {
                        return DirectionalContext.Back;
                    }
                }

                return _input.GetDirectionalContext(transform, cameraTransform);
            }

            return DirectionalContext.Neutral;
        }

        private void ExecuteMove(MoveData move, bool isAirMove)
        {
            if (isPlayer && LockedTarget != null && LockedTarget.State != FighterState.KO)
            {
                Vector3 toTarget = LockedTarget.transform.position - transform.position;
                toTarget.y = 0f;
                if (toTarget.sqrMagnitude > 0.01f)
                {
                    transform.rotation = Quaternion.LookRotation(toTarget.normalized);
                }
            }
            StartActionCoroutine(AttackRoutine(move, isAirMove));
        }

        public void CycleLockTarget()
        {
            _autoLockEnabled = true;
            FighterController[] all = FindObjectsByType<FighterController>(FindObjectsSortMode.None);
            var enemies = new List<FighterController>();
            foreach (FighterController c in all)
            {
                if (c != null && c != this && c.State != FighterState.KO && c.Health.TeamId != Health.TeamId)
                {
                    enemies.Add(c);
                }
            }

            if (enemies.Count == 0)
            {
                SetLockedTarget(null);
                return;
            }

            enemies.Sort((a, b) =>
                Vector3.Distance(transform.position, a.transform.position)
                .CompareTo(Vector3.Distance(transform.position, b.transform.position)));

            if (LockedTarget == null || LockedTarget.State == FighterState.KO)
            {
                SetLockedTarget(enemies[0]);
                return;
            }

            int idx = enemies.IndexOf(LockedTarget);
            int nextIdx = (idx + 1) % enemies.Count;
            SetLockedTarget(enemies[nextIdx]);
        }

        public void ClearLockTarget()
        {
            _autoLockEnabled = false;
            SetLockedTarget(null);
        }

        private void AcquireNearestEnemy()
        {
            FighterController[] all = FindObjectsByType<FighterController>(FindObjectsSortMode.None);
            FighterController nearest = null;
            float bestDist = float.MaxValue;

            foreach (FighterController c in all)
            {
                if (c == null || c == this || c.State == FighterState.KO || c.Health.TeamId == Health.TeamId) continue;
                float d = Vector3.Distance(transform.position, c.transform.position);
                if (d < bestDist)
                {
                    bestDist = d;
                    nearest = c;
                }
            }

            SetLockedTarget(nearest);
        }

        private void SetLockedTarget(FighterController target)
        {
            LockedTarget = target;
            OnTargetChanged?.Invoke(target != null ? target.Health : null);
        }

        private void UpdateLockOnMarker()
        {
            if (LockedTarget != null && LockedTarget.State == FighterState.KO)
            {
                if (_autoLockEnabled) AcquireNearestEnemy();
                else SetLockedTarget(null);
            }

            if (LockedTarget == null)
            {
                if (_lockOnMarker != null) _lockOnMarker.SetActive(false);
                return;
            }

            if (_lockOnMarker == null)
            {
                _lockOnMarker = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                _lockOnMarker.name = "LockOnMarker";
                Destroy(_lockOnMarker.GetComponent<Collider>());
                _lockOnMarker.transform.localScale = new Vector3(0.28f, 0.14f, 0.28f);
                Renderer rend = _lockOnMarker.GetComponent<Renderer>();
                if (rend != null)
                {
                    Material mat = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard"));
                    mat.color = new Color(1f, 0.2f, 0.2f, 1f);
                    rend.material = mat;
                }
            }

            _lockOnMarker.SetActive(true);
            float bob = Mathf.Sin(Time.time * 5f) * 0.08f;
            _lockOnMarker.transform.position = LockedTarget.transform.position + Vector3.up * (2.25f + bob);
            _lockOnMarker.transform.Rotate(0f, 140f * Time.deltaTime, 0f);
        }

        private void FaceNearestTarget(float searchRadius)
        {
            FighterController target = FindBestTarget(searchRadius, searchRadius);
            if (target == null) return;

            Vector3 dir = target.transform.position - transform.position;
            dir.y = 0f;
            if (dir.sqrMagnitude > 0.01f)
            {
                transform.rotation = Quaternion.LookRotation(dir.normalized);
            }
        }

        private void StartActionCoroutine(IEnumerator routine)
        {
            if (_activeActionCoroutine != null)
            {
                StopCoroutine(_activeActionCoroutine);
            }

            _activeActionCoroutine = StartCoroutine(routine);
        }

        private IEnumerator AttackRoutine(MoveData move, bool isAirMove)
        {
            State = FighterState.Attacking;
            _queuedNextLight = false;
            OnMoveStarted?.Invoke(move.moveName);
            SetFlashColor(new Color(1f, 0.85f, 0.25f));
            TriggerAnimatorAttack(move);

            if (!isAirMove)
            {
                _externalVelocity = Vector3.zero;
                if (move.attackJumpForce > 0f && _controller.isGrounded)
                {
                    _velocity.y = move.attackJumpForce;
                }
            }

            if (isAirMove && _velocity.y < 2f)
            {
                _velocity.y = 2.5f; // Pequena suspensão aérea estilo beat 'em up
            }

            yield return new WaitForSeconds(move.startupTime);

            AttackHitbox activeHitbox = null;
            if (_hitboxes != null && move.hitboxLimb != HitboxLimb.BodyForward)
            {
                _hitboxes.TryGetValue(move.hitboxLimb, out activeHitbox);
            }
            activeHitbox?.SetActive(true);

            HashSet<CombatantHealth> hitTargets = new HashSet<CombatantHealth>();
            float elapsed = 0f;
            while (elapsed < move.activeTime)
            {
                CheckHitbox(move, activeHitbox, hitTargets);
                elapsed += Time.deltaTime;
                yield return null;
            }

            activeHitbox?.SetActive(false);
            SetFlashColor(_baseColor);
            yield return new WaitForSeconds(move.recoveryTime);

            if (_animator != null && _animator.runtimeAnimatorController != null)
            {
                float waitTimeout = 1.5f;
                while (waitTimeout > 0f)
                {
                    var stateInfo = _animator.GetCurrentAnimatorStateInfo(0);
                    bool inAttackAnim = _animator.IsInTransition(0)
                                     || stateInfo.IsName("LightAttack")
                                     || stateInfo.IsName("LightAttack2")
                                     || stateInfo.IsName("LightAttack3")
                                     || stateInfo.IsName("LightAttack4")
                                     || stateInfo.IsName("Launcher")
                                     || stateInfo.IsName("HeavyAttack");
                    if (!inAttackAnim) break;
                    waitTimeout -= Time.deltaTime;
                    yield return null;
                }
            }

            State = FighterState.IdleMove;
            _activeActionCoroutine = null;

            if (_queuedNextLight && move.category == AttackCategory.Light && _controller.isGrounded)
            {
                HandleLightAttack();
            }
        }

        private void CheckHitbox(MoveData move, AttackHitbox limbHitbox, HashSet<CombatantHealth> alreadyHit)
        {
            Vector3 center = limbHitbox != null
                ? limbHitbox.transform.position
                : transform.position + transform.forward * (move.range * 0.65f) + Vector3.up * 1.0f;
            float radius = limbHitbox != null ? limbHitbox.WorldRadius : move.hitRadius;

            Collider[] hits = Physics.OverlapSphere(center, radius, targetMask);

            foreach (Collider col in hits)
            {
                if (col.transform == transform) continue;

                Hurtbox hurtbox = col.GetComponent<Hurtbox>();
                CombatantHealth targetHealth = hurtbox != null
                    ? hurtbox.OwnerHealth
                    : col.GetComponentInParent<CombatantHealth>();

                if (targetHealth == null || targetHealth == Health || targetHealth.TeamId == Health.TeamId || alreadyHit.Contains(targetHealth)) continue;

                BodyRegion hitRegion = hurtbox != null ? hurtbox.Region : BodyRegion.Torso;
                float finalDamage = (hurtbox != null ? move.damage * hurtbox.DamageMultiplier : move.damage) * damageMultiplier;
                Vector3 knockDir = targetHealth.transform.position - transform.position;
                knockDir.y = 0f;
                if (knockDir.sqrMagnitude < 0.001f) knockDir = transform.forward;

                Vector3 dirToAttacker = transform.position - targetHealth.transform.position;
                dirToAttacker.y = 0f;
                bool hitFromBehind = dirToAttacker.sqrMagnitude > 0.001f
                    && Vector3.Dot(targetHealth.transform.forward, dirToAttacker.normalized) < -0.15f;

                Vector3 impulse = knockDir.normalized * move.horizontalKnockback + Vector3.up * move.verticalLaunch;
                if (targetHealth.TakeHit(finalDamage, move, impulse, hitRegion, hitFromBehind))
                {
                    alreadyHit.Add(targetHealth);
                    _comboCounter++;
                    _comboDisplayTimer = 2.0f;
                    Health.GainEnergy(move.category == AttackCategory.Light ? 10f : 16f);
                    OnHitLanded?.Invoke(_comboCounter, move, targetHealth);

                    float shake = move.category == AttackCategory.Light ? 0.06f : 0.16f;
                    HitstopController.Trigger(move.hitstopDuration, shake);

                    if (move.keepAirborneOnHit && !_controller.isGrounded)
                    {
                        _velocity.y = Mathf.Max(_velocity.y, 4.2f);
                    }
                }
            }
        }

        private void OnDrawGizmosSelected()
        {
            // Mostra o alcance curto do hitbox de ataque na Scene View
            Gizmos.color = new Color(1f, 0.2f, 0.2f, 0.4f);
            Vector3 jabCenter = transform.position + transform.forward * (0.90f * 0.65f) + Vector3.up * 1.0f;
            Gizmos.DrawWireSphere(jabCenter, 0.45f);
        }

        private IEnumerator GrabThrowRoutine(FighterController victim)
        {
            State = FighterState.Grabbing;
            victim.EnterGrabbedState(transform);
            OnMoveStarted?.Invoke(DefaultMoveset.GrabThrow.moveName);
            SetFlashColor(new Color(0.9f, 0.35f, 1f));
            SetAnimTrigger(AnimGrab);

            Vector3 dirToVictim = victim.transform.position - transform.position;
            dirToVictim.y = 0f;
            if (dirToVictim.sqrMagnitude > 0.01f)
            {
                transform.rotation = Quaternion.LookRotation(dirToVictim.normalized);
            }

            yield return new WaitForSeconds(DefaultMoveset.GrabThrow.startupTime);

            victim.ExitGrabbedState();
            Vector3 throwImpulse = transform.forward * DefaultMoveset.GrabThrow.horizontalKnockback
                                 + Vector3.up * DefaultMoveset.GrabThrow.verticalLaunch;

            if (victim.Health.TakeHit(DefaultMoveset.GrabThrow.damage, DefaultMoveset.GrabThrow, throwImpulse))
            {
                _comboCounter++;
                _comboDisplayTimer = 2.0f;
                OnHitLanded?.Invoke(_comboCounter, DefaultMoveset.GrabThrow, victim.Health);
                HitstopController.Trigger(DefaultMoveset.GrabThrow.hitstopDuration, 0.2f);
            }

            SetFlashColor(_baseColor);
            yield return new WaitForSeconds(DefaultMoveset.GrabThrow.recoveryTime);

            State = FighterState.IdleMove;
            _activeActionCoroutine = null;
        }

        private IEnumerator DodgeRoutine(Vector3 dodgeDir)
        {
            State = FighterState.Dodging;
            Health.IsInvulnerable = true;
            SetFlashColor(new Color(0.3f, 0.9f, 1f));
            SetAnimTrigger(AnimDodge);
            _externalVelocity = dodgeDir * dodgeSpeed;

            yield return new WaitForSeconds(dodgeDuration);

            Health.IsInvulnerable = false;
            SetFlashColor(_baseColor);
            State = FighterState.IdleMove;
            _activeActionCoroutine = null;
        }

        public void EnterGrabbedState(Transform grabber)
        {
            if (_activeActionCoroutine != null)
            {
                StopCoroutine(_activeActionCoroutine);
                _activeActionCoroutine = null;
            }

            State = FighterState.Grabbed;
            Health.IsInvulnerable = false;
            _externalVelocity = Vector3.zero;
            _velocity = Vector3.zero;
            SetFlashColor(new Color(1f, 0.45f, 0.8f));

            Vector3 holdPos = grabber.position + grabber.forward * 1.15f;
            _controller.enabled = false;
            transform.position = holdPos;
            transform.rotation = Quaternion.LookRotation(-grabber.forward);
            _controller.enabled = true;
        }

        public void ExitGrabbedState()
        {
            if (State == FighterState.Grabbed)
            {
                State = FighterState.IdleMove;
                SetFlashColor(_baseColor);
            }
        }

        private void DeactivateAllHitboxes()
        {
            if (_hitboxes == null) return;
            foreach (AttackHitbox hb in _hitboxes.Values)
            {
                if (hb != null) hb.SetActive(false);
            }
        }

        private void HandleHitReceived(CombatantHealth _, MoveData move, Vector3 impulse)
        {
            if (State == FighterState.KO) return;

            DeactivateAllHitboxes();

            if (_activeActionCoroutine != null)
            {
                StopCoroutine(_activeActionCoroutine);
                _activeActionCoroutine = null;
            }

            bool wasAirborne = !_controller.isGrounded;
            Health.IsInvulnerable = false;
            if (impulse.sqrMagnitude > 0.01f)
            {
                _externalVelocity = new Vector3(impulse.x, 0f, impulse.z);
            }

            if (wasAirborne && impulse.y >= 0f)
            {
                // Juggle no ar: reimpulsiona para o alto (menor que o Uppercut de 10.2) para permitir combos aéreos
                _velocity.y = Mathf.Max(impulse.y, 6.2f);
            }
            else if (Mathf.Abs(impulse.y) > 0.1f)
            {
                _velocity.y = impulse.y;
            }

            if (move != null)
            {
                _canWallSplat = move.causesWallSplat;
                _canGroundBounce = move.causesGroundBounce;
            }

            if (wasAirborne && _animator != null && _animator.runtimeAnimatorController != null)
            {
                // Reinicia a animação Uppercut received a cada golpe acertado no ar
                _animator.CrossFadeInFixedTime(AnimUppercutHitState, 0.05f, 0, 0f);
            }
            else if (move != null && (move.category == AttackCategory.Launcher || move.category == AttackCategory.Heavy))
            {
                SetAnimTrigger(AnimUppercutHit);
            }
            else if (move != null && !string.IsNullOrEmpty(move.hitReactionTrigger))
            {
                if (_animator != null && _animator.runtimeAnimatorController != null)
                {
                    _animator.SetTrigger(move.hitReactionTrigger);
                }
            }
            else
            {
                SetAnimTrigger(AnimHit);
            }
            StartActionCoroutine(HitstunRoutine(move != null ? move.hitstunDuration : 0.35f));
        }

        private IEnumerator HitstunRoutine(float duration)
        {
            State = FighterState.Hitstun;
            SetFlashColor(new Color(1f, 0.25f, 0.25f));
            yield return new WaitForSeconds(duration);

            bool wasAirborneKnockdown = !_controller.isGrounded;
            // Aguarda tocar o chão antes de devolver controle (evita inimigo andar no ar após Uppercut)
            while (State != FighterState.KO && !_controller.isGrounded)
            {
                wasAirborneKnockdown = true;
                yield return null;
            }

            // Se caiu no chão após ser lançado e a animação de queda já acabou, toca StandingUp
            if (State != FighterState.KO && wasAirborneKnockdown && _animator != null && _animator.runtimeAnimatorController != null)
            {
                var info = _animator.GetCurrentAnimatorStateInfo(0);
                if (!info.IsName("UppercutHit") && !info.IsName("StandingUp"))
                {
                    _animator.SetTrigger(AnimStandUp);
                    yield return null;
                }
            }

            // Aguarda a animação de impacto e de levantar (StandingUp) terminar antes de permitir movimento
            if (_animator != null && _animator.runtimeAnimatorController != null)
            {
                float waitTimeout = 3.2f;
                while (State != FighterState.KO && waitTimeout > 0f)
                {
                    var stateInfo = _animator.GetCurrentAnimatorStateInfo(0);
                    bool inHitAnim = _animator.IsInTransition(0)
                                  || stateInfo.IsName("UppercutHit")
                                  || stateInfo.IsName("StandingUp")
                                  || stateInfo.IsName("Hit")
                                  || stateInfo.IsName("HitRight")
                                  || stateInfo.IsName("Hit3");
                    if (!inHitAnim) break;
                    waitTimeout -= Time.deltaTime;
                    yield return null;
                }
            }

            if (State != FighterState.KO)
            {
                SetFlashColor(_baseColor);
                State = FighterState.IdleMove;
            }

            _activeActionCoroutine = null;
        }

        private void HandleDefeated(CombatantHealth _)
        {
            if (_activeActionCoroutine != null)
            {
                StopCoroutine(_activeActionCoroutine);
                _activeActionCoroutine = null;
            }

            State = FighterState.KO;
            _aiMoveDirection = Vector3.zero;
            _isRunning = false;

            bool keepKnockbackSlide = false;
            if (_animator != null && _animator.runtimeAnimatorController != null)
            {
                _animator.SetFloat(AnimMoveSpeed, 0f);
                _animator.SetBool(AnimIsRunning, false);

                MoveData fatalMove = Health.LastHitMove;
                bool fromBehind = Health.LastHitFromBehind;
                bool isHeavyOrFourthLight = fatalMove != null && (
                    fatalMove.category == AttackCategory.Heavy ||
                    fatalMove.category == AttackCategory.Launcher ||
                    fatalMove.category == AttackCategory.GrabThrow ||
                    fatalMove.attackTrigger == "LightAttack4");

                bool isFrontHeavyOrFourthLight = fatalMove != null && (
                    fatalMove.category == AttackCategory.Heavy ||
                    fatalMove.attackTrigger == "LightAttack4");

                if (fromBehind && isHeavyOrFourthLight)
                {
                    keepKnockbackSlide = true;
                    if (_externalVelocity.sqrMagnitude < 16f)
                    {
                        _externalVelocity = transform.forward * 7.5f;
                    }
                    _animator.SetTrigger(AnimKOHeavyBack);
                }
                else if (fromBehind && fatalMove != null && fatalMove.category == AttackCategory.Light)
                {
                    _animator.SetTrigger(AnimKOLightBack);
                }
                else if (!fromBehind && isFrontHeavyOrFourthLight)
                {
                    keepKnockbackSlide = true;
                    if (fatalMove.attackTrigger == "LightAttack4")
                    {
                        Vector3 dir = _externalVelocity.sqrMagnitude > 0.01f ? _externalVelocity.normalized : -transform.forward;
                        _externalVelocity = dir * 16.5f;
                        _velocity.y = Mathf.Max(_velocity.y, 4.8f);
                    }
                    else if (_externalVelocity.sqrMagnitude < 16f)
                    {
                        _externalVelocity = -transform.forward * 6.5f;
                    }
                    _animator.SetTrigger(AnimKOHeavyFront);
                }
                else if (!fromBehind && fatalMove != null && fatalMove.attackTrigger == "LightAttack")
                {
                    _animator.SetTrigger(AnimKOLeftLight);
                }
                else if (!fromBehind && fatalMove != null && fatalMove.attackTrigger == "LightAttack2")
                {
                    _animator.SetTrigger(AnimKORightLight);
                }
                else
                {
                    _animator.SetTrigger(AnimKO);
                }
            }
            else
            {
                Transform visual = transform.Find("Visual");
                if (visual != null)
                {
                    visual.localPosition = new Vector3(visual.localPosition.x, 0.45f, visual.localPosition.z);
                    visual.localRotation = Quaternion.Euler(90f, 0f, 0f);
                }
                else
                {
                    transform.rotation = Quaternion.Euler(90f, transform.eulerAngles.y, 0f);
                }
            }

            if (!keepKnockbackSlide)
            {
                _externalVelocity = Vector3.zero;
            }

            SetFlashColor(new Color(0.25f, 0.25f, 0.25f));
            StartCoroutine(KoFallToGroundRoutine(keepKnockbackSlide));
        }

        private IEnumerator KoFallToGroundRoutine(bool slideWithKnockback)
        {
            if (_controller != null && _controller.enabled)
            {
                float maxSlideTime = 1.6f;
                while (maxSlideTime > 0f && (!_controller.isGrounded || (slideWithKnockback && _externalVelocity.sqrMagnitude > 0.05f)))
                {
                    if (_controller.isGrounded && _velocity.y < 0f)
                    {
                        _velocity.y = -2f;
                    }
                    else
                    {
                        _velocity.y += gravity * Time.deltaTime;
                    }

                    Vector3 move = new Vector3(_externalVelocity.x, _velocity.y, _externalVelocity.z);
                    _controller.Move(move * Time.deltaTime);
                    _externalVelocity = Vector3.Lerp(_externalVelocity, Vector3.zero, 3.2f * Time.deltaTime);
                    if (_wallBounceCooldown > 0f) _wallBounceCooldown -= Time.deltaTime;
                    maxSlideTime -= Time.deltaTime;
                    yield return null;
                }

                _controller.enabled = false;
            }

            Vector3 pos = transform.position;
            pos.y = 0f;
            transform.position = pos;
            _externalVelocity = Vector3.zero;
            _velocity = Vector3.zero;
        }

        private void UpdateAnimatorLocomotion(float moveMagnitude)
        {
            if (_animator == null || _animator.runtimeAnimatorController == null) return;
            _animator.SetFloat(AnimMoveSpeed, moveMagnitude, 0.08f, Time.deltaTime);
            _animator.SetBool(AnimIsRunning, _isRunning && moveMagnitude > 0.1f);
            _animator.SetFloat(AnimIdleTime, _idleTimer);
            _animator.SetBool(AnimIsGrounded, _controller.isGrounded);
            _animator.SetBool(AnimIsAirborneHit, State == FighterState.Hitstun && !_controller.isGrounded);
        }

        private void TriggerAnimatorAttack(MoveData move)
        {
            if (_animator == null || _animator.runtimeAnimatorController == null) return;
            _animator.SetInteger(AnimComboStep, _lightComboStep);
            if (!string.IsNullOrEmpty(move.attackTrigger))
            {
                _animator.SetTrigger(move.attackTrigger);
            }
            else if (move.category == AttackCategory.Launcher)
            {
                _animator.SetTrigger(AnimLauncher);
            }
            else if (move.category == AttackCategory.Heavy || move.category == AttackCategory.AirAttack)
            {
                _animator.SetTrigger(AnimHeavyAttack);
            }
            else
            {
                _animator.SetTrigger(AnimLightAttack);
            }
        }

        private void SetAnimTrigger(int triggerHash)
        {
            if (_animator != null && _animator.runtimeAnimatorController != null)
            {
                _animator.SetTrigger(triggerHash);
            }
        }

        private FighterController FindBestTarget(float range, float radius)
        {
            Vector3 origin = transform.position + Vector3.up * 1.0f;
            Collider[] hits = Physics.OverlapSphere(origin, range + radius, targetMask);
            FighterController best = null;
            float bestDist = float.MaxValue;

            foreach (Collider col in hits)
            {
                FighterController candidate = col.GetComponentInParent<FighterController>();
                if (candidate == null || candidate == this || candidate.State == FighterState.KO || candidate.Health.TeamId == Health.TeamId) continue;

                float dist = Vector3.Distance(transform.position, candidate.transform.position);
                if (dist < bestDist)
                {
                    bestDist = dist;
                    best = candidate;
                }
            }

            return best;
        }

        private void SetFlashColor(Color color)
        {
            if (_renderer != null)
            {
                _renderer.material.color = color;
            }
        }
    }
}
