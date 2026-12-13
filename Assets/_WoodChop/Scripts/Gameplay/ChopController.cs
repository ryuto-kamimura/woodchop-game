using UnityEngine;

namespace WoodChop
{
    /// <summary>
    /// 視点の先にある木を切り、売り場では E でログを売る。
    /// 取れる量の計算は ChopMath / TreeState に任せる。
    /// </summary>
    public sealed class ChopController : MonoBehaviour
    {
        [SerializeField] private PlayerInputReader input;
        [SerializeField] private PlayerState playerState;
        [SerializeField] private GameHud hud;
        [SerializeField] private Transform view;
        [SerializeField] private ToolDefinition tool;
        [SerializeField] private Transform sellPoint;
        [SerializeField] private float interactDistance = 3.5f;
        [SerializeField] private LayerMask hitMask = ~0;

        private float _nextChopTime;
        private float _swingIntervalMultiplier = 1f;
        private Collider _lastHitCollider;
        private TreeTarget _lastHitTarget;

        /// <summary>腕力の強化で振り間隔に掛ける倍率。1 未満で速くなる。</summary>
        public float SwingIntervalMultiplier
        {
            get => _swingIntervalMultiplier;
            set => _swingIntervalMultiplier = Mathf.Clamp(value, 0.05f, 1f);
        }

        /// <summary>ショップで買った道具に持ち替える。</summary>
        public void EquipTool(ToolDefinition definition)
        {
            if (definition != null)
            {
                tool = definition;
            }
        }

        private void Awake()
        {
            if (input == null || playerState == null || view == null || tool == null)
            {
                Debug.LogError("ChopController: 参照が不足しています。", this);
                enabled = false;
            }
        }

        private void Update()
        {
            UpdatePrompt();

            if (input.ChopHeld)
            {
                TryChop();
            }

            if (input.InteractPressed)
            {
                TrySell();
            }
        }

        private void UpdatePrompt()
        {
            if (hud == null)
            {
                return;
            }

            if (playerState.Inventory.Logs > 0 && IsNearSellPoint())
            {
                hud.SetPrompt(HudPrompt.Sell);
                return;
            }

            if (playerState.Inventory.IsFull)
            {
                hud.SetPrompt(HudPrompt.Full);
                return;
            }

            hud.SetPrompt(FindTarget() != null ? HudPrompt.Chop : HudPrompt.None);
        }

        private void TryChop()
        {
            if (Time.time < _nextChopTime)
            {
                return;
            }

            TreeTarget target = FindTarget();
            if (target == null)
            {
                return;
            }

            int amount = ChopMath.Amount(
                tool.Damage,
                target.RemainingLogs,
                playerState.Inventory.FreeSpace);
            if (amount <= 0)
            {
                return;
            }

            _nextChopTime = Time.time + AbilityMath.SwingInterval(tool.Interval, _swingIntervalMultiplier);
            int gained = target.Chop(amount);
            if (gained > 0)
            {
                playerState.Inventory.Add(gained);
                playerState.AddLogs(gained);
            }
        }

        private void TrySell()
        {
            if (!IsNearSellPoint() || playerState.Inventory.Logs <= 0)
            {
                return;
            }

            int earned = playerState.SellAll();
            if (earned > 0 && hud != null)
            {
                hud.ShowToast("売却しました +$" + earned);
            }
        }

        private bool IsNearSellPoint()
        {
            if (sellPoint == null)
            {
                return false;
            }

            Vector3 a = transform.position;
            Vector3 b = sellPoint.position;
            a.y = 0f;
            b.y = 0f;
            return (a - b).sqrMagnitude <= interactDistance * interactDistance;
        }

        private TreeTarget FindTarget()
        {
            Ray ray = new Ray(view.position, view.forward);
            RaycastHit hit;
            if (!Physics.Raycast(ray, out hit, tool.Range, hitMask, QueryTriggerInteraction.Ignore))
            {
                _lastHitCollider = null;
                _lastHitTarget = null;
                return null;
            }

            if (hit.collider != _lastHitCollider)
            {
                _lastHitCollider = hit.collider;
                _lastHitTarget = hit.collider.GetComponentInParent<TreeTarget>();
            }

            return _lastHitTarget;
        }
    }
}
