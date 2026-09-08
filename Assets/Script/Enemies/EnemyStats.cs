using System.Collections;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class EnemyStats : MonoBehaviour
{
    public EnemyScriptableObject enemyData;

    [HideInInspector]
    public float currentHealth;
    [HideInInspector]
    public float currentMoveSpeed;
    [HideInInspector]
    public float currentDamage;

    [Header("Damage Feedback")]
    public Color damageColor = new Color(1, 0, 0, 1);
    public float damageFlashDuration = 0.2f;
    public float deathFadeTime = 0.6f;
    Color originalColor;
    SpriteRenderer sr;
    EnemyMovement em;

    public static int count;

    void Awake()
    {

        count++;

        currentHealth = enemyData.MaxHealth;
        currentMoveSpeed = enemyData.MoveSpeed;
        currentDamage = enemyData.Damage;

        sr = GetComponent<SpriteRenderer>();
        originalColor = sr.color;
        em = GetComponent<EnemyMovement>();
    }

    IEnumerator DamageFlash()
    {
        sr.color = damageColor;
        yield return new WaitForSeconds(damageFlashDuration);
        sr.color = originalColor;
    }

    IEnumerator KillFade()
    {
        WaitForEndOfFrame w = new WaitForEndOfFrame();
        float t = 0, originalAlpha = sr.color.a;

        while (t < deathFadeTime)
        {
            yield return w;
            t += Time.deltaTime;

            sr.color = new Color(sr.color.r, sr.color.g, sr.color.b, (1 - t / deathFadeTime) * originalAlpha);
        }

        count--;
        Destroy(gameObject);
    }

    public void TakeDamange(float dmg, Vector2 sourcePos, float knockbackForce = 5f, float knockbackDuration = 0.2f)
    {
        currentHealth -= dmg;
        StartCoroutine(DamageFlash());

        if (knockbackDuration > 0)
        {
            Vector2 dir = (Vector2) transform.position - sourcePos;
            em.KnockBack(dir.normalized * knockbackForce, knockbackDuration);
        }
        if (currentHealth <= 0) Kill();
    }

    void Kill()
    {
        StartCoroutine(KillFade());
    }

    private void OnCollisionStay2D(Collision2D collider)
    {
        if (collider.gameObject.CompareTag("Player")) {
            PlayerStat playerStat = collider.gameObject.GetComponent<PlayerStat>();
            playerStat.TakeDamage(currentDamage);
        }
    }
}
