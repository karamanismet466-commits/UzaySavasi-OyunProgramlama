using UnityEngine;

[CreateAssetMenu(fileName = "SparkFlyweightData", menuName = "UzaySavasi/Spark Flyweight Data")]
public class SparkFlyweightData : ScriptableObject
{
    [Header("Paylasilan Gorsel ve Renk (Bos birakilirsa otomatik daire uretilir)")]
    public Sprite sparkSprite;
    public Color startColor = new Color(1f, 0.92f, 0.25f, 1f);
    public Color endColor = new Color(1f, 0.35f, 0.05f, 0f);

    [Header("Kivilcim Davranisi")]
    public int sparkCount = 6;
    public float minSpeed = 2.5f;
    public float maxSpeed = 5.5f;
    public float lifetime = 0.22f;
    public float scale = 0.16f;
    public int sortingOrder = 10;
}