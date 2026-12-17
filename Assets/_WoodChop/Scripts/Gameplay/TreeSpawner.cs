using UnityEngine;

namespace WoodChop
{
    /// <summary>
    /// 島に木を配置する。木は再生成しない。
    /// 本数とゾーンの正本は docs/game.md。配置はシーンの placements に 1 本ずつ持つ。
    /// </summary>
    public sealed class TreeSpawner : MonoBehaviour
    {
        /// <summary>木 1 本の置き場所、見た目、HP（= 取れるログ量）。</summary>
        [System.Serializable]
        private sealed class TreePlacement
        {
            [SerializeField] private GameObject visual;
            [SerializeField] private Vector3 position;
            [SerializeField] private float yaw;
            [SerializeField] private int logs = 10;

            public GameObject Visual => visual;
            public Vector3 Position => position;
            public float Yaw => yaw;
            public int Logs => logs;
        }

        [SerializeField] private PlayerState playerState;
        [SerializeField] private TreePlacement[] placements = new TreePlacement[0];

        [Header("Hit collider")]
        [SerializeField] private float trunkRadius = 0.35f;
        [SerializeField] private float trunkHeight = 3f;

        private void Start()
        {
            if (playerState == null)
            {
                Debug.LogError("TreeSpawner: PlayerState が設定されていません。", this);
                return;
            }

            int spawned = 0;
            for (int i = 0; i < placements.Length; i++)
            {
                if (SpawnTree(i, placements[i]))
                {
                    spawned++;
                }
            }

            playerState.Progress.Register(spawned);
        }

        private bool SpawnTree(int index, TreePlacement placement)
        {
            if (placement == null || placement.Visual == null)
            {
                Debug.LogError("TreeSpawner: " + index + " 番目の木に見た目が設定されていません。", this);
                return false;
            }

            GameObject root = new GameObject("Tree_" + index.ToString("00"));
            root.transform.SetParent(transform, false);
            root.transform.localPosition = placement.Position;
            root.transform.localRotation = Quaternion.Euler(0f, placement.Yaw, 0f);

            GameObject visual = Instantiate(placement.Visual, root.transform, false);
            visual.name = "Visual";

            // 斧が当たる幹の判定。見た目の葉には判定を付けない
            CapsuleCollider hit = root.AddComponent<CapsuleCollider>();
            hit.radius = trunkRadius;
            hit.height = trunkHeight;
            hit.center = new Vector3(0f, trunkHeight * 0.5f, 0f);

            TreeTarget target = root.AddComponent<TreeTarget>();
            target.Initialize(placement.Logs, null, visual.transform, playerState.Progress);
            return true;
        }
    }
}
