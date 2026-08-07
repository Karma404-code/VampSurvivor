using UnityEngine;

public class EnemyStats : MonoBehaviour
{
    public EnemyScriptableObject enemyData;

    [HideInInspector]
    public float currentHealth;
    [HideInInspector]
    public float currentMoveSpeed;
    [HideInInspector]
    public float currentDamage;

    void Awake()
    {
        currentHealth = enemyData.MaxHealth;
        currentMoveSpeed = enemyData.MoveSpeed;
        currentDamage = enemyData.Damage;
    }

    public void TakeDamange(float dmg)
    {
        currentHealth -= dmg;

        if (currentHealth <= 0) Kill();
    }

    void Kill()
    {
        Destroy(gameObject);
    }

    private void OnCollisionStay2D(Collision2D collider)
    {
        if (collider.gameObject.CompareTag("Player")) {
            PlayerStat playerStat = collider.gameObject.GetComponent<PlayerStat>();
            playerStat.TakeDamage(currentDamage);
        }
    }
}
