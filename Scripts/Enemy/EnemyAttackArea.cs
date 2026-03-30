using UnityEngine;

public class EnemyAttackArea : MonoBehaviour
{
    private EnemyAttack enemyAttack;
    void Start()
    {
        GameObject skeletonGameObject = transform.parent.gameObject;
        enemyAttack = skeletonGameObject.GetComponent<EnemyAttack>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("PlayerHitbox"))
        {
            enemyAttack.SetPlayerInRange(true);
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("PlayerHitbox"))
        {
            enemyAttack.SetPlayerInRange(false);
        }
    }

}
