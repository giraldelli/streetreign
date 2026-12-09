using UnityEngine;
using UnityEngine.EventSystems;
using StreetsReign.Input;

namespace StreetsReign.UI
{
    /// <summary>
    /// Joystick virtual e controle de visibilidade para botões Mobile.
    /// </summary>
    public class MobileVirtualStick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        [SerializeField] private PlayerInputReader inputReader;
        [SerializeField] private RectTransform background;
        [SerializeField] private RectTransform handle;
        [SerializeField] private float maxRadius = 60f;

        public void Configure(PlayerInputReader reader, RectTransform bg, RectTransform knob)
        {
            inputReader = reader;
            background = bg;
            handle = knob;
        }

        public void OnPointerDown(PointerEventData eventData) => OnDrag(eventData);

        public void OnDrag(PointerEventData eventData)
        {
            if (background == null || inputReader == null) return;

            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                background, eventData.position, eventData.pressEventCamera, out Vector2 localPos))
            {
                Vector2 clamped = Vector2.ClampMagnitude(localPos, maxRadius);
                if (handle != null) handle.anchoredPosition = clamped;
                inputReader.SetVirtualMove(clamped / maxRadius);
            }
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (handle != null) handle.anchoredPosition = Vector2.zero;
            if (inputReader != null) inputReader.SetVirtualMove(Vector2.zero);
        }
    }

    public class MobileControlsUI : MonoBehaviour
    {
        [SerializeField] private GameObject controlsRoot;
        [SerializeField] private bool showOnDesktopForTesting = true;

        public void Configure(GameObject root, bool showInEditor = true)
        {
            controlsRoot = root;
            showOnDesktopForTesting = showInEditor;
            RefreshVisibility();
        }

        private void Start() => RefreshVisibility();

        public void ToggleMobileControls()
        {
            showOnDesktopForTesting = !showOnDesktopForTesting;
            RefreshVisibility();
        }

        private void RefreshVisibility()
        {
            if (controlsRoot == null) return;
            bool visible = Application.isMobilePlatform || showOnDesktopForTesting;
            controlsRoot.SetActive(visible);
        }
    }
}
