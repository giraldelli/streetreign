using System.Collections.Generic;
using UnityEngine;
using StreetsReign.Characters;

namespace StreetsReign.Camera
{
    /// <summary>
    /// Câmera de arena 3D estilo Urban Reign com acompanhamento suave, zoom e transparência em obstáculos.
    /// </summary>
    public class ArenaCameraController : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 offset = new Vector3(0f, 2.8f, -5.5f);
        [SerializeField] private float followSmoothness = 8f;
        [SerializeField] private float lookAtHeight = 1.15f;

        [Header("Zoom")]
        [SerializeField] private float minZoomDistance = 2.6f;
        [SerializeField] private float maxZoomDistance = 12f;
        [SerializeField] private float zoomSpeed = 1.2f;
        [SerializeField] private float zoomSmoothness = 10f;

        [Header("Occlusion Transparency")]
        [SerializeField] private LayerMask occlusionMask = ~0;
        [SerializeField] private float occludedAlpha = 0.28f;

        private struct SavedMaterialState
        {
            public Material material;
            public Color originalColor;
            public float originalSurface;
            public int originalRenderQueue;
            public int originalZWrite;
        }

        private readonly Dictionary<Renderer, SavedMaterialState[]> _occludedRenderers = new Dictionary<Renderer, SavedMaterialState[]>();
        private readonly HashSet<Renderer> _currentFrameOccluding = new HashSet<Renderer>();
        private readonly List<Renderer> _toRestore = new List<Renderer>();

        private float _shakeTimer;
        private float _shakeIntensity;
        private float _targetDistance;
        private float _currentDistance;
        private Vector3 _offsetDirection;

        private void Awake()
        {
            _offsetDirection = offset.sqrMagnitude > 0.001f ? offset.normalized : new Vector3(0f, 0.66f, -0.75f).normalized;
            _currentDistance = Mathf.Clamp(offset.magnitude, minZoomDistance, maxZoomDistance);
            _targetDistance = _currentDistance;
        }

        public void SetTarget(Transform playerTransform)
        {
            target = playerTransform;
        }

        public void TriggerShake(float intensity, float duration)
        {
            _shakeIntensity = Mathf.Max(_shakeIntensity, intensity);
            _shakeTimer = Mathf.Max(_shakeTimer, duration);
        }

        private void Update()
        {
            float scroll = ReadMouseScroll();
            if (Mathf.Abs(scroll) > 0.01f)
            {
                _targetDistance = Mathf.Clamp(_targetDistance - scroll * zoomSpeed, minZoomDistance, maxZoomDistance);
            }

            _currentDistance = Mathf.Lerp(_currentDistance, _targetDistance, zoomSmoothness * Time.deltaTime);
        }

        private static float ReadMouseScroll()
        {
            var mouse = UnityEngine.InputSystem.Mouse.current;
            if (mouse != null)
            {
                return mouse.scroll.ReadValue().y / 120f;
            }

#if ENABLE_LEGACY_INPUT_MANAGER
            return UnityEngine.Input.mouseScrollDelta.y;
#else
            return 0f;
#endif
        }

        private void LateUpdate()
        {
            if (target == null) return;

            Vector3 desiredPos = target.position + _offsetDirection * _currentDistance;
            Vector3 smoothedPos = Vector3.Lerp(transform.position, desiredPos, followSmoothness * Time.deltaTime);

            if (_shakeTimer > 0f)
            {
                _shakeTimer -= Time.deltaTime;
                smoothedPos += Random.insideUnitSphere * _shakeIntensity;
                if (_shakeTimer <= 0f)
                {
                    _shakeIntensity = 0f;
                }
            }

            transform.position = smoothedPos;
            transform.LookAt(target.position + Vector3.up * lookAtHeight);

            UpdateOcclusionTransparency();
        }

        private void OnDisable()
        {
            foreach (var kvp in _occludedRenderers)
            {
                RestoreRenderer(kvp.Value);
            }
            _occludedRenderers.Clear();
        }

        private void UpdateOcclusionTransparency()
        {
            _currentFrameOccluding.Clear();

            Vector3 focusPoint = target.position + Vector3.up * lookAtHeight;
            Vector3 dir = focusPoint - transform.position;
            float dist = dir.magnitude;

            if (dist > 0.5f)
            {
                RaycastHit[] hits = Physics.SphereCastAll(
                    transform.position,
                    0.22f,
                    dir.normalized,
                    dist - 0.35f,
                    occlusionMask,
                    QueryTriggerInteraction.Ignore);

                foreach (RaycastHit hit in hits)
                {
                    if (hit.collider == null) continue;
                    if (hit.collider.GetComponentInParent<FighterController>() != null) continue;
                    if (hit.collider.gameObject.name.Contains("Floor")) continue;

                    Renderer rend = hit.collider.GetComponentInChildren<Renderer>();
                    if (rend != null)
                    {
                        _currentFrameOccluding.Add(rend);
                        if (!_occludedRenderers.ContainsKey(rend))
                        {
                            _occludedRenderers[rend] = MakeTransparent(rend, occludedAlpha);
                        }
                    }
                }
            }

            _toRestore.Clear();
            foreach (Renderer rend in _occludedRenderers.Keys)
            {
                if (rend == null || !_currentFrameOccluding.Contains(rend))
                {
                    _toRestore.Add(rend);
                }
            }

            foreach (Renderer rend in _toRestore)
            {
                RestoreRenderer(_occludedRenderers[rend]);
                _occludedRenderers.Remove(rend);
            }
        }

        private static SavedMaterialState[] MakeTransparent(Renderer rend, float alpha)
        {
            Material[] mats = rend.materials;
            SavedMaterialState[] states = new SavedMaterialState[mats.Length];

            for (int i = 0; i < mats.Length; i++)
            {
                Material mat = mats[i];
                Color origColor = mat.HasProperty("_BaseColor") ? mat.GetColor("_BaseColor") : mat.color;
                states[i] = new SavedMaterialState
                {
                    material = mat,
                    originalColor = origColor,
                    originalSurface = mat.HasProperty("_Surface") ? mat.GetFloat("_Surface") : 0f,
                    originalRenderQueue = mat.renderQueue,
                    originalZWrite = mat.HasProperty("_ZWrite") ? mat.GetInt("_ZWrite") : 1
                };

                // Suporte URP Lit + Standard
                if (mat.HasProperty("_Surface"))
                {
                    mat.SetFloat("_Surface", 1f);
                    mat.SetFloat("_Blend", 0f);
                }
                if (mat.HasProperty("_Mode"))
                {
                    mat.SetFloat("_Mode", 2f);
                }

                mat.SetOverrideTag("RenderType", "Transparent");
                mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
                mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                mat.SetInt("_ZWrite", 0);
                mat.DisableKeyword("_ALPHATEST_ON");
                mat.EnableKeyword("_ALPHABLEND_ON");
                mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                mat.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;

                Color faded = origColor;
                faded.a = alpha;
                if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", faded);
                mat.color = faded;
            }

            return states;
        }

        private static void RestoreRenderer(SavedMaterialState[] states)
        {
            if (states == null) return;
            foreach (SavedMaterialState s in states)
            {
                if (s.material == null) continue;
                if (s.material.HasProperty("_Surface")) s.material.SetFloat("_Surface", s.originalSurface);
                if (s.material.HasProperty("_Mode")) s.material.SetFloat("_Mode", 0f);
                s.material.SetOverrideTag("RenderType", "Opaque");
                s.material.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.One);
                s.material.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.Zero);
                s.material.SetInt("_ZWrite", s.originalZWrite);
                s.material.DisableKeyword("_ALPHABLEND_ON");
                s.material.DisableKeyword("_SURFACE_TYPE_TRANSPARENT");
                s.material.renderQueue = s.originalRenderQueue;
                if (s.material.HasProperty("_BaseColor")) s.material.SetColor("_BaseColor", s.originalColor);
                s.material.color = s.originalColor;
            }
        }
    }
}
