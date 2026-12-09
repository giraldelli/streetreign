using UnityEngine;

namespace StreetsReign.Core
{
    /// <summary>
    /// Ponto de entrada inicial do jogo. Configura frame rate e parâmetros básicos para Desktop e Mobile.
    /// </summary>
    public class GameBootstrap : MonoBehaviour
    {
        [Header("Performance")]
        [SerializeField] private int targetFrameRate = 60;

        private void Awake()
        {
            Application.targetFrameRate = targetFrameRate;
            DontDestroyOnLoad(gameObject);
        }
    }
}
