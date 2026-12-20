using UnityEngine;

public class SparkEffect : MonoBehaviour
{
    private SparkFlyweightData sharedData;
    private SpriteRenderer spriteRenderer;
    private Vector2 velocity;
    private float elapsed;

    public void Initialize(SparkFlyweightData data, Sprite sharedSprite, Vector2 initialVelocity)
    {
        sharedData = data;
        velocity = initialVelocity;
        elapsed = 0f;

        spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
        spriteRenderer.sprite = sharedSprite;
        spriteRenderer.color = sharedData.startColor;
        spriteRenderer.sortingOrder = sharedData.sortingOrder;
        transform.localScale = Vector3.one * sharedData.scale;
    }

    private void Update()
    {
        if (sharedData == null)
        {
            Destroy(gameObject);
            return;
        }

        elapsed += Time.deltaTime;
        float t = Mathf.Clamp01(elapsed / sharedData.lifetime);

        transform.position += (Vector3)(velocity * Time.deltaTime);
        spriteRenderer.color = Color.Lerp(sharedData.startColor, sharedData.endColor, t);
        transform.localScale = Vector3.one * Mathf.Lerp(sharedData.scale, 0.02f, t);

        if (elapsed >= sharedData.lifetime)
        {
            Destroy(gameObject);
        }
    }
}

public static class SparkFactory
{
    private static Sprite cachedCircleSprite;
    private static SparkFlyweightData fallbackData;

    public static void SpawnBurst(SparkFlyweightData data, Vector3 origin)
    {
        if (data == null)
        {
            if (fallbackData == null)
                fallbackData = ScriptableObject.CreateInstance<SparkFlyweightData>();
            data = fallbackData;
        }

        Sprite sharedSprite = data.sparkSprite != null ? data.sparkSprite : GetProceduralCircleSprite();

        for (int i = 0; i < data.sparkCount; i++)
        {
            GameObject sparkObj = new GameObject("Spark");
            sparkObj.transform.position = origin;

            float angleDeg = Random.Range(35f, 145f);
            float angleRad = angleDeg * Mathf.Deg2Rad;
            float speed = Random.Range(data.minSpeed, data.maxSpeed);
            Vector2 dir = new Vector2(Mathf.Cos(angleRad), Mathf.Sin(angleRad)) * speed;

            SparkEffect spark = sparkObj.AddComponent<SparkEffect>();
            spark.Initialize(data, sharedSprite, dir);
        }
    }

    private static Sprite GetProceduralCircleSprite()
    {
        if (cachedCircleSprite != null) return cachedCircleSprite;

        const int size = 32;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        float center = (size - 1) * 0.5f;
        float radius = size * 0.48f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dist = Vector2.Distance(new Vector2(x, y), new Vector2(center, center));
                tex.SetPixel(x, y, dist <= radius ? Color.white : Color.clear);
            }
        }
        tex.Apply();
        cachedCircleSprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
        return cachedCircleSprite;
    }
}