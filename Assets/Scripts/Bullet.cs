using System.Collections.Generic;
using UnityEngine;

public enum BulletBehaviorType
{
    Straight,           
    Wave,               
    PiercingHeavy       
}

public interface IBulletPrototype
{
    Bullet Clone(Vector3 position, Quaternion rotation);
}

[RequireComponent(typeof(SpriteRenderer), typeof(BoxCollider2D), typeof(Rigidbody2D))]
public class Bullet : MonoBehaviour, IBulletPrototype
{
    [Header("Mermi Ozellikleri")]
    [SerializeField] private BulletBehaviorType behaviorType = BulletBehaviorType.Straight;
    [SerializeField] private int damage = 1;
    [SerializeField] private float speed = 10f;
    [SerializeField] private float acceleration = 0f;

    [Header("Dalga (Tip 2) ve Delme (Tip 3) Ayarlari")]
    [SerializeField] private float waveAmplitude = 2.0f;
    [SerializeField] private float waveFrequency = 12f;
    [SerializeField] private int maxPierceCount = 1;

    [Header("Ekran Ust Siniri")]
    [SerializeField] private float destroyY = 7f;

    private Rigidbody2D rb;
    private BoxCollider2D boxCol;
    private float currentSpeed;
    private float elapsed;
    private int pierceHits;
    private readonly HashSet<Enemy> hitEnemies = new HashSet<Enemy>();

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        boxCol = GetComponent<BoxCollider2D>();

        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = 0f;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        boxCol.isTrigger = true;

        currentSpeed = speed;
    }

    public Bullet Clone(Vector3 position, Quaternion rotation)
    {
        return Instantiate(this, position, rotation);
    }

    private void FixedUpdate()
    {
        elapsed += Time.fixedDeltaTime;

        if (behaviorType == BulletBehaviorType.PiercingHeavy)
        {
            currentSpeed += acceleration * Time.fixedDeltaTime;
            rb.linearVelocity = new Vector2(0f, currentSpeed);
        }
        else if (behaviorType == BulletBehaviorType.Wave)
        {
            float vx = Mathf.Cos(elapsed * waveFrequency) * waveAmplitude * (waveFrequency * 0.25f);
            rb.linearVelocity = new Vector2(vx, currentSpeed);
        }
        else
        {
            rb.linearVelocity = new Vector2(0f, currentSpeed);
        }

        if (transform.position.y > destroyY)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.TryGetComponent<Enemy>(out var enemy)) return;

        if (!hitEnemies.Add(enemy)) return;

        enemy.TakeDamage(damage);
        pierceHits++;

        if (pierceHits >= maxPierceCount)
        {
            Destroy(gameObject);
        }
    }
}