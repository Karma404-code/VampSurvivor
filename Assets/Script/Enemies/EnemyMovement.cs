using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    Transform player;
    public EnemyStats enemyStats;

    void Start()
    {
        enemyStats = GetComponent<EnemyStats>();
        player = FindAnyObjectByType<PlayerMovement>().transform;
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = Vector2.MoveTowards(transform.position, player.transform.position, enemyStats.currentMoveSpeed * Time.deltaTime);
    }
}
