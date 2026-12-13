using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace WoodChop
{
    /// <summary>
    /// 島の木をすべて切り倒したときのクリア画面。
    /// タイム・獲得した総ログ・使った金額を出し、「もう一度」でシーンを初期化する。
    /// </summary>
    public sealed class ClearView : MonoBehaviour
    {
        private const float PanelWidth = 780f;
        private const float PanelHeight = 560f;

        [SerializeField] private PlayerState playerState;
        [SerializeField] private PlayerLook playerLook;
        [SerializeField] private PlayerMotor playerMotor;
        [SerializeField] private ChopController chopController;
        [SerializeField] private ShopView shopView;
        [SerializeField] private GameHud hud;

        private GameObject _root;
        private Font _font;
        private Text _timeValue;
        private Text _logsValue;
        private Text _spentValue;
        private bool _shown;

        private void Awake()
        {
            BuildUI();
            _root.SetActive(false);
        }

        private void Start()
        {
            if (playerState != null)
            {
                playerState.Changed += OnStateChanged;
            }
        }

        private void OnDestroy()
        {
            if (playerState != null)
            {
                playerState.Changed -= OnStateChanged;
            }
        }

        private void OnStateChanged()
        {
            if (_shown || playerState == null || playerState.Progress == null)
            {
                return;
            }

            if (playerState.Progress.IsCleared)
            {
                Show();
            }
        }

        private void Show()
        {
            _shown = true;
            _root.SetActive(true);

            if (hud != null)
            {
                hud.SetPrompt(HudPrompt.None);
            }

            if (playerLook != null)
            {
                playerLook.LookEnabled = false;
            }

            if (playerMotor != null)
            {
                playerMotor.enabled = false;
            }

            if (chopController != null)
            {
                chopController.enabled = false;
            }

            if (shopView != null)
            {
                shopView.enabled = false;
            }

            RunStats stats = playerState != null ? playerState.Stats : null;
            if (stats == null)
            {
                return;
            }

            _timeValue.text = ClearMath.FormatTime(stats.ElapsedSeconds);
            _logsValue.text = stats.LogsGained + " ログ";
            _spentValue.text = "$" + stats.MoneySpent;
        }

        private void Restart()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            string sceneName = SceneManager.GetActiveScene().name;
            if (string.IsNullOrEmpty(sceneName))
            {
                return;
            }

            SceneManager.LoadScene(sceneName);
        }

        private void BuildUI()
        {
            _font = HudFont.Get();

            _root = new GameObject(
                "ClearCanvas",
                typeof(RectTransform),
                typeof(Canvas),
                typeof(CanvasScaler),
                typeof(GraphicRaycaster));

            Canvas canvas = _root.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 30;

            CanvasScaler scaler = _root.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            GameObject backdrop = CreateChild("Backdrop", _root.transform);
            Stretch(backdrop.GetComponent<RectTransform>());
            Image backdropImage = backdrop.AddComponent<Image>();
            backdropImage.color = new Color(0f, 0f, 0f, 0.65f);

            GameObject panel = CreateChild("Panel", _root.transform);
            RectTransform panelRect = panel.GetComponent<RectTransform>();
            panelRect.anchorMin = new Vector2(0.5f, 0.5f);
            panelRect.anchorMax = new Vector2(0.5f, 0.5f);
            panelRect.pivot = new Vector2(0.5f, 0.5f);
            panelRect.sizeDelta = new Vector2(PanelWidth, PanelHeight);
            panelRect.anchoredPosition = Vector2.zero;
            Image panelImage = panel.AddComponent<Image>();
            panelImage.color = new Color(0.10f, 0.13f, 0.18f, 0.98f);

            Text title = CreateText(panel.transform, "Title", "クリア！", 64, TextAnchor.MiddleCenter);
            PlaceTopCenter(title.rectTransform, new Vector2(0f, -44f), new Vector2(600f, 80f));

            Text subtitle = CreateText(
                panel.transform,
                "Subtitle",
                "島の木をすべて切り倒しました",
                26,
                TextAnchor.MiddleCenter);
            subtitle.color = new Color(0.72f, 0.76f, 0.82f);
            PlaceTopCenter(subtitle.rectTransform, new Vector2(0f, -132f), new Vector2(700f, 40f));

            _timeValue = CreateStatRow(panel.transform, "タイム", -216f, "0:00");
            _logsValue = CreateStatRow(panel.transform, "獲得した総ログ", -284f, "0 ログ");
            _spentValue = CreateStatRow(panel.transform, "使った金額", -352f, "$0");

            Button restart = CreateButton(panel.transform, "もう一度");
            RectTransform restartRect = restart.GetComponent<RectTransform>();
            restartRect.anchorMin = new Vector2(0.5f, 0f);
            restartRect.anchorMax = new Vector2(0.5f, 0f);
            restartRect.pivot = new Vector2(0.5f, 0f);
            restartRect.anchoredPosition = new Vector2(0f, 56f);
            restartRect.sizeDelta = new Vector2(300f, 72f);
            restart.onClick.AddListener(Restart);

            EnsureEventSystem();
        }

        private Text CreateStatRow(Transform parent, string label, float y, string value)
        {
            Text labelText = CreateText(parent, "Label", label, 30, TextAnchor.MiddleLeft);
            labelText.color = new Color(0.72f, 0.76f, 0.82f);
            PlaceTopLeft(labelText.rectTransform, new Vector2(80f, y), new Vector2(400f, 48f));

            Text valueText = CreateText(parent, "Value", value, 32, TextAnchor.MiddleRight);
            PlaceTopRight(valueText.rectTransform, new Vector2(-80f, y), new Vector2(400f, 48f));
            return valueText;
        }

        private Button CreateButton(Transform parent, string label)
        {
            GameObject go = new GameObject(
                "Button",
                typeof(RectTransform),
                typeof(CanvasRenderer),
                typeof(Image),
                typeof(Button));

            go.transform.SetParent(parent, false);

            Image image = go.GetComponent<Image>();
            image.color = new Color(0.22f, 0.42f, 0.78f, 1f);

            Button button = go.GetComponent<Button>();
            button.targetGraphic = image;

            ColorBlock colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(0.85f, 0.9f, 1f);
            colors.pressedColor = new Color(0.7f, 0.75f, 0.9f);
            button.colors = colors;

            Text text = CreateText(go.transform, "Label", label, 30, TextAnchor.MiddleCenter);
            Stretch(text.rectTransform);

            return button;
        }

        private Text CreateText(Transform parent, string name, string value, int size, TextAnchor anchor)
        {
            GameObject go = new GameObject(
                name,
                typeof(RectTransform),
                typeof(CanvasRenderer),
                typeof(Text));

            go.transform.SetParent(parent, false);
            Text text = go.GetComponent<Text>();
            text.font = _font;
            text.fontSize = size;
            text.color = Color.white;
            text.alignment = anchor;
            text.raycastTarget = false;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.text = value;
            return text;
        }

        private static GameObject CreateChild(string name, Transform parent)
        {
            GameObject go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return go;
        }

        private static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        private static void PlaceTopCenter(RectTransform rect, Vector2 position, Vector2 size)
        {
            rect.anchorMin = new Vector2(0.5f, 1f);
            rect.anchorMax = new Vector2(0.5f, 1f);
            rect.pivot = new Vector2(0.5f, 1f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
        }

        private static void PlaceTopLeft(RectTransform rect, Vector2 position, Vector2 size)
        {
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0f, 1f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
        }

        private static void PlaceTopRight(RectTransform rect, Vector2 position, Vector2 size)
        {
            rect.anchorMin = new Vector2(1f, 1f);
            rect.anchorMax = new Vector2(1f, 1f);
            rect.pivot = new Vector2(1f, 1f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
        }

        private static void EnsureEventSystem()
        {
            if (EventSystem.current != null)
            {
                return;
            }

            GameObject eventSystem = new GameObject(
                "EventSystem",
                typeof(EventSystem),
                typeof(InputSystemUIInputModule));

            eventSystem.transform.SetParent(null);
        }
    }
}
