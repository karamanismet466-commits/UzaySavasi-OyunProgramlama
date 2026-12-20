using UnityEngine;

public interface IEnemyPrototype
{
    Enemy Clone(Vector3 position, Quaternion rotation);
}

[RequireComponent(typeof(SpriteRenderer), typeof(BoxCollider2D), typeof(Rigidbody2D))]
public class Enemy : MonoBehaviour, IEnemyPrototype
{
    [Header("Dusman Ayarlari")]
    [SerializeField] private int maxHealth = 3;
    [SerializeField] private float moveSpeed = 2.2f;
    [SerializeField] private int scoreValue = 10;
    [SerializeField] private float destroyY = -7f;

    [Header("Hasar Renk Degisimi")]
    [SerializeField] private Color lowHealthColor = new Color(1f, 0.2f, 0.2f, 1f);
    [SerializeField] private Color hitFlashColor = new Color(1f, 0.85f, 0.2f, 1f);
    [SerializeField] private float flashDuration = 0.08f;

    private SpriteRenderer spriteRenderer;
    private Rigidbody2D rb;
    private BoxCollider2D boxCol;

    private int currentHealth;
    private Color baseColor;
    private Color currentTint;
    private float flashTimer;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        boxCol = GetComponent<BoxCollider2D>();

        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = 0f;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        boxCol.isTrigger = true;

        currentHealth = maxHealth;
        baseColor = spriteRenderer.color;
        currentTint = baseColor;
    }

    public Enemy Clone(Vector3 position, Quaternion rotation)
    {
        return Instantiate(this, position, rotation);
    }

    private void Update()
    {
        transform.Translate(Vector3.down * (moveSpeed * Time.deltaTime), Space.World);

        if (flashTimer > 0f)
        {
            flashTimer -= Time.deltaTime;
            if (flashTimer <= 0f)
            {
                spriteRenderer.color = currentTint;
            }
        }

        if (transform.position.y < destroyY)
        {
            GameEventBus.RaiseEnemyEscaped();
            Destroy(gameObject);
        }
    }

    public void TakeDamage(int amount)
    {
        if (currentHealth <= 0) return;

        currentHealth -= amount;
        float hpRatio = Mathf.Clamp01((float)currentHealth / maxHealth);

        currentTint = Color.Lerp(lowHealthColor, baseColor, hpRatio);
        spriteRenderer.color = hitFlashColor;
        flashTimer = flashDuration;

        GameEventBus.RaiseEnemyDamaged(this, currentHealth, maxHealth);

        if (currentHealth <= 0)
        {
            GameEventBus.RaiseEnemyKilled(this, scoreValue);
            Destroy(gameObject);
        }
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.TryGetComponent<PlayerController>(out _)) return;
        GameEventBus.RaiseEnemyEscaped();
        Destroy(gameObject);
    }
}