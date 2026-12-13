using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace WoodChop
{
    /// <summary>
    /// Tab で開くショップ。道具と能力の 2 タブを実行時に組み立てる。
    /// 開いている間は移動・視点・伐採を止めてカーソルを解放する。
    /// </summary>
    public sealed class ShopView : MonoBehaviour
    {
        private const float PanelWidth = 1040f;
        private const float PanelHeight = 700f;
        private const float RowHeight = 96f;

        [SerializeField] private PlayerInputReader input;
        [SerializeField] private PlayerState playerState;
        [SerializeField] private PlayerLook playerLook;
        [SerializeField] private PlayerMotor playerMotor;
        [SerializeField] private ChopController chopController;
        [SerializeField] private PlayerProgression progression;
        [SerializeField] private GameHud hud;

        private GameObject _root;
        private GameObject _toolPanel;
        private GameObject _abilityPanel;
        private GameObject _toolTab;
        private GameObject _abilityTab;
        private Text _moneyText;
        private Font _font;
        private bool _isOpen;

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

        private void Update()
        {
            if (input == null)
            {
                return;
            }

            if (input.ToggleShopPressed)
            {
                if (_isOpen)
                {
                    Close();
                }
                else
                {
                    Open();
                }

                return;
            }

            if (_isOpen && input.ClosePressed)
            {
                Close();
            }
        }

        private void Open()
        {
            if (_root == null)
            {
                return;
            }

            _isOpen = true;
            _root.SetActive(true);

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

            if (hud != null)
            {
                hud.SetPrompt(HudPrompt.None);
            }

            ShowTab(true);
        }

        private void Close()
        {
            _isOpen = false;

            if (_root != null)
            {
                _root.SetActive(false);
            }

            if (playerLook != null)
            {
                playerLook.LookEnabled = true;
            }

            if (playerMotor != null)
            {
                playerMotor.enabled = true;
            }

            if (chopController != null)
            {
                chopController.enabled = true;
            }
        }

        private void OnStateChanged()
        {
            if (_isOpen)
            {
                Refresh();
            }
        }

        private void ShowTab(bool showTools)
        {
            if (_toolPanel != null)
            {
                _toolPanel.SetActive(showTools);
            }

            if (_abilityPanel != null)
            {
                _abilityPanel.SetActive(!showTools);
            }

            SetTabColor(_toolTab, showTools);
            SetTabColor(_abilityTab, !showTools);
            Refresh();
        }

        private void Refresh()
        {
            if (!_isOpen || progression == null || playerState == null || _moneyText == null)
            {
                return;
            }

            _moneyText.text = "所持金 $" + playerState.Wallet.Money;
            BuildToolRows();
            BuildAbilityRows();
        }

        private void BuildToolRows()
        {
            ClearChildren(_toolPanel.transform);
            ToolDefinition[] tools = progression.Catalog != null ? progression.Catalog.Tools : null;
            if (tools == null)
            {
                return;
            }

            for (int i = 0; i < tools.Length; i++)
            {
                ToolDefinition tool = tools[i];
                if (tool == null)
                {
                    continue;
                }

                bool owned = progression.Loadout.IsOwned(tool);
                bool equipped = progression.Loadout.Equipped == tool;
                bool affordable = playerState.Wallet.Money >= tool.Price;

                string title = tool.DisplayName + (equipped ? "（装備中）" : string.Empty);
                string subtitle = "ダメージ " + tool.Damage
                    + " / 間隔 " + tool.Interval.ToString("0.##") + " 秒"
                    + " / リーチ " + tool.Range.ToString("0.#") + "m";
                Transform row = CreateRow(_toolPanel.transform, i, title, subtitle);

                string label;
                bool canBuy = !owned && affordable;
                if (owned)
                {
                    label = "購入済み";
                }
                else if (affordable)
                {
                    label = "購入 $" + tool.Price;
                }
                else
                {
                    label = "お金不足";
                }

                Button button = CreateButton(row, label, canBuy);
                if (canBuy)
                {
                    ToolDefinition captured = tool;
                    button.onClick.AddListener(delegate { BuyTool(captured); });
                }
            }
        }

        private void BuildAbilityRows()
        {
            ClearChildren(_abilityPanel.transform);
            AbilityDefinition[] abilities = progression.Catalog != null ? progression.Catalog.Abilities : null;
            if (abilities == null)
            {
                return;
            }

            for (int i = 0; i < abilities.Length; i++)
            {
                AbilityDefinition ability = abilities[i];
                if (ability == null)
                {
                    continue;
                }

                int level = progression.Abilities.GetLevel(ability.Kind);
                int cost = ShopMath.Cost(ability.BasePrice, ability.PriceGrowth, level);
                bool affordable = playerState.Wallet.Money >= cost;

                string title = ability.DisplayName + "  Lv." + level;
                string subtitle = ability.Description + " / 次の強化 $" + cost;
                Transform row = CreateRow(_abilityPanel.transform, i, title, subtitle);

                string label = affordable ? "強化 $" + cost : "お金不足";
                Button button = CreateButton(row, label, affordable);
                if (affordable)
                {
                    AbilityDefinition captured = ability;
                    button.onClick.AddListener(delegate { BuyAbility(captured); });
                }
            }
        }

        private void BuyTool(ToolDefinition tool)
        {
            if (progression != null && progression.BuyTool(tool))
            {
                Refresh();
            }
        }

        private void BuyAbility(AbilityDefinition ability)
        {
            if (progression != null && progression.BuyAbility(ability))
            {
                Refresh();
            }
        }

        private void BuildUI()
        {
            _font = HudFont.Get();

            _root = new GameObject(
                "ShopCanvas",
                typeof(RectTransform),
                typeof(Canvas),
                typeof(CanvasScaler),
                typeof(GraphicRaycaster));

            Canvas canvas = _root.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 20;

            CanvasScaler scaler = _root.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            GameObject backdrop = CreateChild("Backdrop", _root.transform);
            Stretch(backdrop.GetComponent<RectTransform>());
            Image backdropImage = backdrop.AddComponent<Image>();
            backdropImage.color = new Color(0f, 0f, 0f, 0.55f);

            GameObject panel = CreateChild("Panel", _root.transform);
            RectTransform panelRect = panel.GetComponent<RectTransform>();
            panelRect.anchorMin = new Vector2(0.5f, 0.5f);
            panelRect.anchorMax = new Vector2(0.5f, 0.5f);
            panelRect.pivot = new Vector2(0.5f, 0.5f);
            panelRect.sizeDelta = new Vector2(PanelWidth, PanelHeight);
            panelRect.anchoredPosition = Vector2.zero;
            Image panelImage = panel.AddComponent<Image>();
            panelImage.color = new Color(0.10f, 0.13f, 0.18f, 0.98f);

            Text title = CreateText(panel.transform, "Title", "ショップ", 40, TextAnchor.UpperLeft);
            PlaceTopLeft(title.rectTransform, new Vector2(36f, -24f), new Vector2(400f, 56f));

            _moneyText = CreateText(panel.transform, "Money", "", 32, TextAnchor.UpperRight);
            PlaceTopRight(_moneyText.rectTransform, new Vector2(-36f, -28f), new Vector2(500f, 48f));

            _toolTab = CreateTab(panel.transform, "道具", new Vector2(36f, -96f), true);
            _abilityTab = CreateTab(panel.transform, "能力", new Vector2(196f, -96f), false);

            _toolPanel = CreateContent(panel.transform);
            _abilityPanel = CreateContent(panel.transform);

            Button close = CreateButton(panel.transform, "閉じる (Esc)", true);
            RectTransform closeRect = close.GetComponent<RectTransform>();
            closeRect.anchorMin = new Vector2(1f, 0f);
            closeRect.anchorMax = new Vector2(1f, 0f);
            closeRect.pivot = new Vector2(1f, 0f);
            closeRect.anchoredPosition = new Vector2(-36f, 28f);
            close.onClick.AddListener(Close);

            EnsureEventSystem();
        }

        private GameObject CreateContent(Transform parent)
        {
            GameObject content = CreateChild("Content", parent);
            RectTransform rect = content.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0f, 0f);
            rect.anchorMax = new Vector2(1f, 1f);
            rect.offsetMin = new Vector2(0f, 0f);
            rect.offsetMax = new Vector2(0f, -160f);
            return content;
        }

        private GameObject CreateTab(Transform parent, string label, Vector2 position, bool tools)
        {
            GameObject tab = new GameObject(
                "Tab",
                typeof(RectTransform),
                typeof(CanvasRenderer),
                typeof(Image),
                typeof(Button));

            tab.transform.SetParent(parent, false);
            RectTransform rect = tab.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0f, 1f);
            rect.anchoredPosition = position;
            rect.sizeDelta = new Vector2(150f, 48f);

            Image image = tab.GetComponent<Image>();
            image.color = new Color(0.22f, 0.42f, 0.78f, 1f);

            Button button = tab.GetComponent<Button>();
            button.targetGraphic = image;

            Text text = CreateText(tab.transform, "Label", label, 26, TextAnchor.MiddleCenter);
            Stretch(text.rectTransform);

            button.onClick.AddListener(delegate { ShowTab(tools); });
            return tab;
        }

        private Transform CreateRow(Transform parent, int index, string title, string subtitle)
        {
            GameObject row = CreateChild("Row", parent);
            RectTransform rect = row.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0f, 1f);
            rect.anchoredPosition = new Vector2(24f, -8f - index * RowHeight);
            rect.sizeDelta = new Vector2(PanelWidth - 72f, RowHeight - 8f);

            Text nameText = CreateText(row.transform, "Name", title, 28, TextAnchor.UpperLeft);
            PlaceTopLeft(nameText.rectTransform, Vector2.zero, new Vector2(620f, 36f));

            Text effectText = CreateText(row.transform, "Effect", subtitle, 22, TextAnchor.UpperLeft);
            effectText.color = new Color(0.72f, 0.76f, 0.82f);
            PlaceTopLeft(effectText.rectTransform, new Vector2(0f, -40f), new Vector2(680f, 30f));

            return row.transform;
        }

        private Button CreateButton(Transform parent, string label, bool interactable)
        {
            GameObject go = new GameObject(
                "Button",
                typeof(RectTransform),
                typeof(CanvasRenderer),
                typeof(Image),
                typeof(Button));

            go.transform.SetParent(parent, false);
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(1f, 0.5f);
            rect.anchorMax = new Vector2(1f, 0.5f);
            rect.pivot = new Vector2(1f, 0.5f);
            rect.anchoredPosition = new Vector2(-16f, 0f);
            rect.sizeDelta = new Vector2(240f, 56f);

            Image image = go.GetComponent<Image>();
            image.color = new Color(0.22f, 0.42f, 0.78f, 1f);

            Button button = go.GetComponent<Button>();
            button.targetGraphic = image;
            button.interactable = interactable;

            ColorBlock colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(0.85f, 0.9f, 1f);
            colors.pressedColor = new Color(0.7f, 0.75f, 0.9f);
            colors.disabledColor = new Color(0.42f, 0.42f, 0.42f);
            button.colors = colors;

            Text text = CreateText(go.transform, "Label", label, 24, TextAnchor.MiddleCenter);
            text.color = interactable ? Color.white : new Color(0.72f, 0.72f, 0.72f);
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

        private static void SetTabColor(GameObject tab, bool active)
        {
            if (tab == null)
            {
                return;
            }

            Image image = tab.GetComponent<Image>();
            image.color = active
                ? new Color(0.22f, 0.42f, 0.78f, 1f)
                : new Color(0.18f, 0.22f, 0.3f, 1f);
        }

        private static void ClearChildren(Transform parent)
        {
            for (int i = parent.childCount - 1; i >= 0; i--)
            {
                Transform child = parent.GetChild(i);
                child.SetParent(null, false);
                Destroy(child.gameObject);
            }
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
