
using UnityEngine;

public class EnemyDamageTest : MonoBehaviour
{
    public int damage = 10;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.O))
        {
            GameObject enemyObject =
                GameObject.FindGameObjectWithTag("Enemy");

            if (enemyObject != null)
            {
                EnemyHealth enemy =
                    enemyObject.GetComponent<EnemyHealth>();

                if (enemy != null)
                {
                    enemy.TakeDamage(damage);
                }
            }
            else
            {
                Debug.LogWarning("Enemy not found!");
            }
        }
    }
}
