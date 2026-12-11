using System.Collections;
using UnityEngine;

namespace WoodChop
{
    /// <summary>
    /// 島に生えている木 1 本。HP は取れるログ量と同じで、0 になると倒れて消える。
    /// 計算は TreeState に任せ、ここでは見た目の縮小と消滅だけを扱う。
    /// </summary>
    public sealed class TreeTarget : MonoBehaviour
    {
        [SerializeField] private int maxLogs = 10;
        [SerializeField] private Transform trunk;
        [SerializeField] private Transform canopy;
        [SerializeField] private float fellDuration = 0.3f;

        private TreeState _state;
        private IslandProgress _progress;
        private Vector3 _trunkScale;
        private Vector3 _canopyScale;
        private bool _fellNotified;

        public int RemainingLogs => _state == null ? maxLogs : _state.RemainingLogs;
        public bool IsFelled => _state != null && _state.IsFelled;

        private void Awake()
        {
            if (_state == null)
            {
                _state = new TreeState(maxLogs);
            }

            CacheScale();
        }

        /// <summary>TreeSpawner が生成直後に呼ぶ。</summary>
        public void Initialize(int logs, Transform trunkTransform, Transform canopyTransform, IslandProgress progress)
        {
            _state = new TreeState(logs);
            trunk = trunkTransform;
            canopy = canopyTransform;
            _progress = progress;
            CacheScale();
        }

        /// <summary>指定量のログを切り出す。実際に取れた量を返す。</summary>
        public int Chop(int amount)
        {
            if (_state == null || _state.IsFelled)
            {
                return 0;
            }

            int gained = _state.Chop(amount);
            if (gained <= 0)
            {
                return 0;
            }

            UpdateVisual();

            if (_state.IsFelled)
            {
                StartCoroutine(FellRoutine());
            }

            return gained;
        }

        private void CacheScale()
        {
            if (trunk != null)
            {
                _trunkScale = trunk.localScale;
            }

            if (canopy != null)
            {
                _canopyScale = canopy.localScale;
            }
        }

        private void UpdateVisual()
        {
            float ratio = (float)_state.RemainingLogs / _state.MaxLogs;

            if (trunk != null)
            {
                trunk.localScale = new Vector3(
                    _trunkScale.x,
                    Mathf.Max(0.25f, _trunkScale.y * ratio),
                    _trunkScale.z);
            }

            if (canopy != null)
            {
                canopy.localScale = _canopyScale * (0.55f + 0.45f * ratio);
            }
        }

        private IEnumerator FellRoutine()
        {
            if (!_fellNotified)
            {
                _fellNotified = true;
                if (_progress != null)
                {
                    _progress.NotifyFelled();
                }
            }

            Collider[] colliders = GetComponentsInChildren<Collider>();
            for (int i = 0; i < colliders.Length; i++)
            {
                colliders[i].enabled = false;
            }

            Vector3 startScale = transform.localScale;
            float elapsed = 0f;
            while (elapsed < fellDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / fellDuration);
                transform.localScale = startScale * (1f - t);
                yield return null;
            }

            Destroy(gameObject);
        }
    }
}
