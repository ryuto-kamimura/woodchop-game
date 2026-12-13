using UnityEngine;
using UnityEngine.UI;

namespace WoodChop
{
    /// <summary>画面に出す操作案内。表示は状態が変わったときだけ更新する。</summary>
    public enum HudPrompt
    {
        None,
        Chop,
        Full,
        Sell,
    }

    /// <summary>
    /// お金・運搬量・残りの木を表示する HUD。
    /// 日本語を出すため、起動時に OS のフォントへ差し替える。
    /// </summary>
    public sealed class GameHud : MonoBehaviour
    {
        private const float StatsTopOffset = 32f;
        private const float ProgressGap = 10f;

        [SerializeField] private PlayerState playerState;
        [SerializeField] private Text statsText;
        [SerializeField] private Text promptText;
        [SerializeField] private RectTransform progressBar;
        [SerializeField] private RectTransform progressFill;
        [SerializeField] private float progressFillSeconds = 0.35f;
        [SerializeField] private float toastSeconds = 2f;

        private HudPrompt _prompt = HudPrompt.None;
        private string _toast;
        private float _toastUntil;
        private float _targetFill;
        private float _displayedFill;
        private bool _barPlaced;

        private void Awake()
        {
            Font font = HudFont.Get();
            if (font == null)
            {
                return;
            }

            if (statsText != null)
            {
                statsText.font = font;
            }

            if (promptText != null)
            {
                promptText.font = font;
            }
        }

        private void Start()
        {
            if (playerState != null)
            {
                playerState.Changed += RefreshStats;
            }

            RefreshStats();
            ApplyPrompt();

            _displayedFill = _targetFill;
            ApplyFill();
            PlaceProgressBar();
        }

        private void OnDestroy()
        {
            if (playerState != null)
            {
                playerState.Changed -= RefreshStats;
            }
        }

        private void Update()
        {
            if (_toast != null && Time.unscaledTime >= _toastUntil)
            {
                _toast = null;
                ApplyPrompt();
            }

            if (_displayedFill == _targetFill)
            {
                return;
            }

            float step = progressFillSeconds > 0f
                ? Time.unscaledDeltaTime / progressFillSeconds
                : 1f;

            _displayedFill = Mathf.MoveTowards(_displayedFill, _targetFill, step);
            ApplyFill();
        }

        public void SetPrompt(HudPrompt prompt)
        {
            if (_prompt == prompt)
            {
                return;
            }

            _prompt = prompt;
            ApplyPrompt();
        }

        public void ShowToast(string message)
        {
            _toast = message;
            _toastUntil = Time.unscaledTime + toastSeconds;
            ApplyPrompt();
        }

        private void RefreshStats()
        {
            if (statsText == null || playerState == null)
            {
                return;
            }

            Wallet wallet = playerState.Wallet;
            LogInventory inventory = playerState.Inventory;
            IslandProgress progress = playerState.Progress;
            if (wallet == null || inventory == null || progress == null)
            {
                return;
            }

            statsText.text = "お金 $" + wallet.Money
                + "\nログ " + inventory.Logs + " / " + inventory.Capacity
                + "\n残りの木 " + progress.Remaining + " / " + progress.Total
                + "\n伐採 " + (progress.Total - progress.Remaining) + " / " + progress.Total
                + "（" + HudMath.FelledPercent(progress.Total, progress.Remaining) + "%）";

            _targetFill = HudMath.FelledRatio(progress.Total, progress.Remaining);
        }

        /// <summary>バーを伸ばす。木を倒したときだけ目標値が変わる。</summary>
        private void ApplyFill()
        {
            if (progressFill == null)
            {
                return;
            }

            Vector3 scale = progressFill.localScale;
            scale.x = _displayedFill;
            progressFill.localScale = scale;
        }

        /// <summary>「伐採」の行のすぐ下にバーを置く。フォントによって高さが変わるため実測する。</summary>
        private void PlaceProgressBar()
        {
            if (_barPlaced || progressBar == null || statsText == null)
            {
                return;
            }

            _barPlaced = true;
            Canvas.ForceUpdateCanvases();

            progressBar.anchoredPosition = new Vector2(
                progressBar.anchoredPosition.x,
                -StatsTopOffset - statsText.preferredHeight - ProgressGap);
        }

        private void ApplyPrompt()
        {
            if (promptText == null)
            {
                return;
            }

            if (_toast != null)
            {
                promptText.text = _toast;
                return;
            }

            switch (_prompt)
            {
                case HudPrompt.Chop:
                    promptText.text = "左クリック: 木を切る";
                    break;
                case HudPrompt.Full:
                    promptText.text = "運搬がいっぱいです。売り場へ戻りましょう";
                    break;
                case HudPrompt.Sell:
                    promptText.text = "E: ログを売る";
                    break;
                default:
                    promptText.text = string.Empty;
                    break;
            }
        }
    }
}
