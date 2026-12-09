using System.Collections;
using UnityEngine;
using StreetsReign.Camera;

namespace StreetsReign.Combat
{
    /// <summary>
    /// Gerencia freeze-frames (Hitstop) e tremor de câmera para dar peso aos impactos estilo Tekken / Urban Reign.
    /// </summary>
    public class HitstopController : MonoBehaviour
    {
        private static HitstopController _instance;
        private Coroutine _hitstopRoutine;
        private ArenaCameraController _camera;

        public static void Trigger(float duration, float cameraShake = 0f)
        {
            if (duration <= 0f) return;

            if (_instance == null)
            {
                GameObject obj = new GameObject("HitstopController");
                _instance = obj.AddComponent<HitstopController>();
                DontDestroyOnLoad(obj);
            }

            _instance.RunHitstop(duration, cameraShake);
        }

        private void RunHitstop(float duration, float cameraShake)
        {
            if (_camera == null && UnityEngine.Camera.main != null)
            {
                _camera = UnityEngine.Camera.main.GetComponent<ArenaCameraController>();
            }

            if (_camera != null && cameraShake > 0f)
            {
                _camera.TriggerShake(cameraShake, Mathf.Max(0.12f, duration * 1.5f));
            }

            if (_hitstopRoutine != null)
            {
                StopCoroutine(_hitstopRoutine);
                Time.timeScale = 1f;
            }

            _hitstopRoutine = StartCoroutine(HitstopRoutine(duration));
        }

        private IEnumerator HitstopRoutine(float duration)
        {
            Time.timeScale = 0.02f;
            yield return new WaitForSecondsRealtime(duration);
            Time.timeScale = 1f;
            _hitstopRoutine = null;
        }
    }
}
