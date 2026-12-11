using UnityEngine;

namespace WoodChop
{
    /// <summary>
    /// 島に木を配置する。木は再生成しない。
    /// 本数と内訳は docs/mvp.md の 12 / 12 / 6 本に合わせている。
    /// </summary>
    public sealed class TreeSpawner : MonoBehaviour
    {
        [SerializeField] private PlayerState playerState;
        [SerializeField] private Material trunkMaterial;
        [SerializeField] private Material leafMaterial;

        [Header("Rings")]
        [SerializeField] private int innerCount = 6;
        [SerializeField] private float innerRadius = 4.5f;
        [SerializeField] private float innerAngleOffset = 30f;
        [SerializeField] private int middleCount = 12;
        [SerializeField] private float middleRadius = 8.5f;
        [SerializeField] private float middleAngleOffset = 15f;
        [SerializeField] private int outerCount = 12;
        [SerializeField] private float outerRadius = 11.5f;
        [SerializeField] private float outerAngleOffset = 15f;

        [Header("Logs and size")]
        [SerializeField] private int smallLogs = 10;
        [SerializeField] private int mediumLogs = 30;
        [SerializeField] private int largeLogs = 60;
        [SerializeField] private float smallHeight = 2.2f;
        [SerializeField] private float mediumHeight = 3.2f;
        [SerializeField] private float largeHeight = 4.4f;

        private void Start()
        {
            if (playerState == null)
            {
                Debug.LogError("TreeSpawner: PlayerState が設定されていません。", this);
                return;
            }

            Spawn();
            playerState.Progress.Register(innerCount + middleCount + outerCount);
        }

        private void Spawn()
        {
            for (int i = 0; i < innerCount; i++)
            {
                SpawnTree(i, innerCount, innerRadius, innerAngleOffset, mediumLogs, mediumHeight);
            }

            for (int i = 0; i < middleCount; i++)
            {
                SpawnTree(i, middleCount, middleRadius, middleAngleOffset, smallLogs, smallHeight);
            }

            for (int i = 0; i < outerCount; i++)
            {
                bool isLarge = i % 2 == 0;
                SpawnTree(
                    i,
                    outerCount,
                    outerRadius,
                    outerAngleOffset,
                    isLarge ? largeLogs : mediumLogs,
                    isLarge ? largeHeight : mediumHeight);
            }
        }

        private void SpawnTree(int index, int count, float radius, float angleOffset, int logs, float height)
        {
            float angle = (angleOffset + 360f * index / count) * Mathf.Deg2Rad;
            Vector3 position = new Vector3(Mathf.Cos(angle) * radius, 0f, Mathf.Sin(angle) * radius);

            GameObject root = new GameObject("Tree");
            root.transform.SetParent(transform, false);
            root.transform.localPosition = position;

            GameObject trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            trunk.name = "Trunk";
            trunk.transform.SetParent(root.transform, false);
            float thickness = Mathf.Lerp(0.6f, 0.9f, Mathf.InverseLerp(smallHeight, largeHeight, height));
            trunk.transform.localScale = new Vector3(thickness, height * 0.5f, thickness);
            trunk.transform.localPosition = new Vector3(0f, height * 0.5f, 0f);
            trunk.GetComponent<MeshRenderer>().sharedMaterial = trunkMaterial;

            GameObject canopy = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            canopy.name = "Canopy";
            canopy.transform.SetParent(root.transform, false);
            float canopyScale = height * 0.75f;
            canopy.transform.localScale = new Vector3(canopyScale, canopyScale * 0.8f, canopyScale);
            canopy.transform.localPosition = new Vector3(0f, height + canopyScale * 0.2f, 0f);
            canopy.GetComponent<MeshRenderer>().sharedMaterial = leafMaterial;
            Destroy(canopy.GetComponent<Collider>());

            TreeTarget target = root.AddComponent<TreeTarget>();
            target.Initialize(logs, trunk.transform, canopy.transform, playerState.Progress);
        }
    }
}
