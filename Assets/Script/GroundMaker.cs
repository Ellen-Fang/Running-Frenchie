using UnityEngine;

public class GroundMaker : MonoBehaviour
{
    [Header("Ground Prefabs")]
    public GameObject[] groundPrefabs;

    [Header("第一塊固定生成的地板")]
    public GameObject firstGroundPrefab;

    [Header("Clothes Prefabs")]
    public GameObject[] clothesFrontPrefabs;
    public GameObject[] clothesBackPrefabs;

    [Header("Spawn Settings")]
    public float startX = 12f;
    public float spawnY = 0f;

    [Header("指定哪些是大地板 Prefab")]
    public GameObject[] bigGroundPrefabs;

    [Header("指定哪些是小地板 Prefab")]
    public GameObject[] smallGroundPrefabs;

    [Header("額外空隙（真正控制跳躍間距）")]
    public float bigToBigGap = 3.0f;
    public float smallToSmallGap = -0.2f;
    public float bigToSmallGap = 0.8f;
    public float smallToBigGap = 0.0f;

    [Header("第一塊生成後，下一塊往前預留的額外空隙")]
    public float firstGap = 2.5f;

    [Header("Timing")]
    public float firstDelay = 0.7f;
    public float interval = 1.0f;

    [Header("Clothes Spawn Rule")]
    [Range(0f, 1f)] public float clothesChance = 0.2f;
    public bool preventConsecutiveClothes = true;

    [Header("Clothes Ground Width Rule")]
    public float clothesGroundWidth = 12f;

    [Header("Spawn Point Name (child on each ground prefab)")]
    public string spawnPointName = "ClothesSpawnPoint";

    [Header("Back Offset Relative To Front")]
    public Vector2 backOffset = new Vector2(-2.4965f, -0.0348f);

    private bool lastGroundHadClothes = false;
    private GameObject lastGroundPrefab = null;
    private float lastGroundPlayableWidth = 0f;
    private float lastGroundCenterX = 0f;
    private bool hasSpawnedFirstGround = false;

    void Start()
    {
        InvokeRepeating(nameof(MakeGrounds), firstDelay, interval);
    }

    void MakeGrounds()
    {
        if (groundPrefabs == null || groundPrefabs.Length == 0)
            return;

        GameObject groundPrefab;

        if (!hasSpawnedFirstGround && firstGroundPrefab != null)
            groundPrefab = firstGroundPrefab;
        else
            groundPrefab = PickNonNullPrefab(groundPrefabs);

        if (groundPrefab == null)
            return;

        bool currentIsBig = IsInPrefabList(groundPrefab, bigGroundPrefabs);
        bool currentIsSmall = IsInPrefabList(groundPrefab, smallGroundPrefabs);

        if (!currentIsBig && !currentIsSmall)
            return;

        float currentPlayableWidth = GetPlayableWidth(groundPrefab);
        if (currentPlayableWidth <= 0f)
            currentPlayableWidth = 6f;

        float spawnX;

        if (lastGroundPrefab == null)
        {
            spawnX = startX;
        }
        else
        {
            bool lastIsBig = IsInPrefabList(lastGroundPrefab, bigGroundPrefabs);
            bool lastIsSmall = IsInPrefabList(lastGroundPrefab, smallGroundPrefabs);

            float usedGap = 0f;

            if (lastIsBig && currentIsBig)
                usedGap = bigToBigGap;
            else if (lastIsSmall && currentIsSmall)
                usedGap = smallToSmallGap;
            else if (lastIsBig && currentIsSmall)
                usedGap = bigToSmallGap;
            else if (lastIsSmall && currentIsBig)
                usedGap = smallToBigGap;

            spawnX = lastGroundCenterX
                   + (lastGroundPlayableWidth * 0.5f)
                   + (currentPlayableWidth * 0.5f)
                   + usedGap;
        }

        Vector3 pos = new Vector3(spawnX, spawnY, 0f);
        GameObject ground = Instantiate(groundPrefab, pos, Quaternion.identity);

        hasSpawnedFirstGround = true;
        lastGroundPrefab = groundPrefab;
        lastGroundPlayableWidth = currentPlayableWidth;
        lastGroundCenterX = spawnX;

        bool canSpawnClothesByWidth = currentPlayableWidth >= clothesGroundWidth;

        if (!canSpawnClothesByWidth)
        {
            lastGroundHadClothes = false;
            return;
        }

        if (preventConsecutiveClothes && lastGroundHadClothes)
        {
            lastGroundHadClothes = false;
            return;
        }

        if (Random.value > clothesChance)
        {
            lastGroundHadClothes = false;
            return;
        }

        bool success = TrySpawnClothesOn(ground);
        lastGroundHadClothes = success;
    }

    bool IsInPrefabList(GameObject target, GameObject[] list)
    {
        if (target == null || list == null || list.Length == 0)
            return false;

        for (int i = 0; i < list.Length; i++)
        {
            if (list[i] == target)
                return true;
        }

        return false;
    }

    GameObject PickNonNullPrefab(GameObject[] prefabArray)
    {
        if (prefabArray == null || prefabArray.Length == 0)
            return null;

        for (int i = 0; i < prefabArray.Length; i++)
        {
            int idx = Random.Range(0, prefabArray.Length);

            if (prefabArray[idx] != null)
                return prefabArray[idx];
        }

        return null;
    }

    float GetPlayableWidth(GameObject prefab)
    {
        GroundPiece gp = prefab.GetComponent<GroundPiece>();

        if (gp != null)
            return gp.playableWidth;

        return 6f;
    }

    bool TrySpawnClothesOn(GameObject ground)
    {
        Transform sp = FindDeepChild(ground.transform, spawnPointName);

        if (sp == null)
            return false;

        GameObject frontPrefab = PickNonNullPrefab(clothesFrontPrefabs);
        GameObject backPrefab = PickNonNullPrefab(clothesBackPrefabs);

        if (frontPrefab == null || backPrefab == null)
            return false;

        GameObject back = Instantiate(backPrefab, ground.transform);
        back.transform.localRotation = Quaternion.identity;
        back.transform.position = new Vector3(
            sp.position.x + backOffset.x,
            sp.position.y + backOffset.y,
            0f
        );
        SetWorldScale(back.transform, backPrefab.transform.lossyScale);

        GameObject front = Instantiate(frontPrefab, ground.transform);
        front.transform.localRotation = Quaternion.identity;
        front.transform.position = new Vector3(
            sp.position.x,
            sp.position.y,
            0f
        );
        SetWorldScale(front.transform, frontPrefab.transform.lossyScale);

        BoxCollider2D frontCol = front.GetComponent<BoxCollider2D>();

        if (frontCol != null)
        {
            Physics2D.SyncTransforms();

            float frontBottom = frontCol.bounds.min.y;
            float dy = sp.position.y - frontBottom;

            front.transform.position += new Vector3(0f, dy, 0f);
            back.transform.position += new Vector3(0f, dy, 0f);
        }

        ApplySorting(ground, back, 1);
        ApplySorting(ground, front, 3);

        Vector3 fp = front.transform.position;
        front.transform.position = new Vector3(fp.x, fp.y, 0f);

        Vector3 bp = back.transform.position;
        back.transform.position = new Vector3(bp.x, bp.y, 0f);

        return true;
    }

    void ApplySorting(GameObject ground, GameObject obj, int order)
    {
        SpriteRenderer groundSR = ground.GetComponentInChildren<SpriteRenderer>();
        SpriteRenderer[] objSRs = obj.GetComponentsInChildren<SpriteRenderer>();

        if (groundSR != null)
        {
            foreach (SpriteRenderer sr in objSRs)
            {
                sr.sortingLayerID = groundSR.sortingLayerID;
                sr.sortingOrder = order;
            }
        }
    }

    Transform FindDeepChild(Transform parent, string name)
    {
        foreach (Transform child in parent.GetComponentsInChildren<Transform>(true))
        {
            if (child.name == name)
                return child;
        }

        return null;
    }

    void SetWorldScale(Transform target, Vector3 targetWorldScale)
    {
        Vector3 parentScale = target.parent != null ? target.parent.lossyScale : Vector3.one;

        target.localScale = new Vector3(
            targetWorldScale.x / parentScale.x,
            targetWorldScale.y / parentScale.y,
            targetWorldScale.z / parentScale.z
        );
    }
}