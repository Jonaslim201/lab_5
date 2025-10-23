using System.Collections;
using UnityEngine;

public class PowerUp : MonoBehaviour
{
    public PowerUpData powerupData;
    public GameState gameState;
    private float lifespan = 10f;
    private bool collected = false;
    private SpriteRenderer spriteRenderer;

    [Header("Events")]
    public GameEvent onPowerUpCollected;


    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        StartCoroutine(DestroyAfterTime());
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collected) return;

        if (collision.CompareTag("Player"))
        {
            collected = true;

            if (onPowerUpCollected != null && powerupData != null)
            {
                onPowerUpCollected.RaisePowerUp(powerupData);
            }

            if (gameState != null)
            {
                gameState.AddScore(1);
            }

            if (powerupData.collectionSound != null)
                AudioSource.PlayClipAtPoint(powerupData.collectionSound, transform.position);

            Destroy(gameObject);
        }
    }

    private IEnumerator DestroyAfterTime()
    {
        yield return new WaitForSeconds(lifespan);

        float fadeTime = 1.0f;
        float elapsedTime = 0;
        Color startColor = spriteRenderer.color;
        Color endColor = new Color(startColor.r, startColor.g, startColor.b, 0);

        while (elapsedTime < fadeTime)
        {
            elapsedTime += Time.deltaTime;
            spriteRenderer.color = Color.Lerp(startColor, endColor, elapsedTime / fadeTime);
            yield return null;
        }

        Destroy(gameObject);
    }

    public void Reset()
    {
        Destroy(gameObject);
    }
}