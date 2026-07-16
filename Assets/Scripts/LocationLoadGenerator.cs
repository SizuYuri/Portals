using UnityEngine;

public class LocationLoadGenerator : MonoBehaviour
{
    [Header("Current Prefab")]
    [SerializeField] private GameObject objectPrefab;

    [Header("Generation")]
    [SerializeField, Min(0)] private int objectCount = 300;
    [SerializeField] private Vector2 areaSize = new Vector2(30f, 30f);

    [Header("Placement")]
    [SerializeField] private float groundY = 0f;
    [SerializeField, Min(0.01f)] private float minScale = 0.7f;
    [SerializeField, Min(0.01f)] private float maxScale = 2.0f;

    private const string GeneratedPrefix = "Generated_Load_Object_";

    public int ObjectCount
    {
        get => objectCount;
        set => objectCount = Mathf.Max(0, value);
    }

    public GameObject ObjectPrefab
    {
        get => objectPrefab;
        set => objectPrefab = value;
    }

    [ContextMenu("Generate")]
    public void Generate()
    {
        if (objectPrefab == null)
        {
            Debug.LogWarning("Object prefab is not assigned.", this);
            return;
        }

        ClearGeneratedObjects();

        float min = Mathf.Min(minScale, maxScale);
        float max = Mathf.Max(minScale, maxScale);

        for (int i = 0; i < objectCount; i++)
        {
            float scale = Random.Range(min, max);

            Vector3 position = transform.position + new Vector3(
                Random.Range(-areaSize.x / 2f, areaSize.x / 2f),
                0f,
                Random.Range(-areaSize.y / 2f, areaSize.y / 2f)
            );

            position.y = groundY + scale * 0.5f;

            GameObject instance = Instantiate(
                objectPrefab,
                position,
                Quaternion.Euler(0f, Random.Range(0f, 360f), 0f),
                transform
            );

            instance.transform.localScale = Vector3.one * scale;
            instance.name = GeneratedPrefix + i;
        }

        Debug.Log($"{name}: generated {objectCount} objects from {objectPrefab.name}", this);
    }

    [ContextMenu("Clear Generated Objects")]
    public void ClearGeneratedObjects()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            Transform child = transform.GetChild(i);

            if (!child.name.StartsWith(GeneratedPrefix))
                continue;

            if (Application.isPlaying)
                Destroy(child.gameObject);
            else
                DestroyImmediate(child.gameObject);
        }
    }
}
