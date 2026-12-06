using UnityEngine;

public class ArrowProjectile : MonoBehaviour
{
    private Enemy targetEnemy;
    private Vector3 lastMoveDir;
    private float timeToDie = 2f;
    public static ArrowProjectile Create(Vector3 position, Enemy enemy)
    {
        Transform pfArrowProjectile = Resources.Load<Transform>("pfArrowProjectile");

        Transform ArrowTransform = Instantiate(pfArrowProjectile, position, Quaternion.identity);
        ArrowProjectile arrowProjectile = ArrowTransform.GetComponent<ArrowProjectile>();
        arrowProjectile.SetTarget(enemy);
        return arrowProjectile;
    }
   
    private void Update()
    {
        if(targetEnemy == null)
        {
            Destroy(gameObject);
            return;
        }
        Vector3 moveDir;
        if( targetEnemy != null)
        {
            moveDir = (targetEnemy.transform.position - transform.position).normalized;
            lastMoveDir = moveDir;
        }
        else
        {
            moveDir = lastMoveDir;
        }

        transform.eulerAngles = new Vector3(0, 0, UtilsClass.GetAngleFromVector(moveDir));
        float moveSpeed = 20f;
        transform.position += moveDir * moveSpeed * Time.deltaTime;
        timeToDie -= Time.deltaTime;
        if (timeToDie <= 0f)
        {
            Destroy(gameObject);
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        Enemy enemy = collision.GetComponent<Enemy>();
        if(enemy != null)
        {
            int damageAmount = 10;
            // hit a enemy
            enemy.GetComponent<HealthSystem>().Damage(damageAmount);
            Destroy(gameObject);
        }
    } private void SetTarget(Enemy targetEnemy)
    {
        this.targetEnemy = targetEnemy;
    }
}
