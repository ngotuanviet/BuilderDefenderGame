using UnityEngine;

public class Enemy : MonoBehaviour
{
    public static Enemy Create(Vector3 position)
    {
        Transform pfEnemy = Resources.Load<Transform>("pfEnemy");

        Transform enemyTransform = Instantiate(pfEnemy, position, Quaternion.identity);
        Enemy enemy = enemyTransform.GetComponent<Enemy>();
        return enemy;
    }
    private Transform targetTransform;
    private Rigidbody2D rigidbody2d;
    private float lookForTargetTimer;
    private HealthSystem healthSystem;
    private float lookForTargetTimerMax = .2f;
    private void Start()
    {
        rigidbody2d = GetComponent<Rigidbody2D>();
        if (BuildingManager.Instance.GetHQBuilding() != null)
        {
            targetTransform = BuildingManager.Instance.GetHQBuilding().transform;
        }

        lookForTargetTimer = Random.Range(0f, lookForTargetTimerMax);
        healthSystem = GetComponent<HealthSystem>();
        healthSystem.OnDamaged += HealthSystem_OnDamaged;
        healthSystem.OnDied += HealthSystem_OnDied;
    }

    private void HealthSystem_OnDamaged(object sender, System.EventArgs e)
    {
        SoundManager.Instance.PlaySound(SoundManager.Sound.EnemyHit);
        // CinemachineShake.Instance.ShakeCamera(5f, .1f);
    }

    private void HealthSystem_OnDied(object sender, System.EventArgs e)
    {
        SoundManager.Instance.PlaySound(SoundManager.Sound.EnemyDie);
        // CinemachineShake.Instance.ShakeCamera(7f, .15f);

        Instantiate(Resources.Load<Transform>("pfEnemyDieParticles"), transform.position, Quaternion.identity);
        Destroy(gameObject);
    }

    private void Update()
    {
        HandleMovement();
        HandleTargeting();
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        Building building = collision.gameObject.GetComponent<Building>();
        if (building != null)
        {
            HealthSystem healthSystem = building.GetComponent<HealthSystem>();
            healthSystem.Damage(10);
            Destroy(gameObject);
            this.healthSystem.Damage(999);
        }
    }
    private void HandleMovement()
    {
        if (targetTransform != null)
        {
            Vector3 moveDir = (targetTransform.position - transform.position).normalized;
            float moveSpeed = 6f;
            rigidbody2d.linearVelocity = moveDir * moveSpeed;
        }
        else
        {
            rigidbody2d.linearVelocity = Vector2.zero;
        }
    }
    private void HandleTargeting()
    {
        lookForTargetTimer -= Time.deltaTime;
        if (lookForTargetTimer <= 0f)
        {
            lookForTargetTimer += lookForTargetTimerMax;
            LookForTargets();
        }
    }
    private void LookForTargets()
    {
        float targetMaxRadius = 10f;
        // Tìm tất cả các collider trong một bán kính nhất định
        Collider2D[] collider2DArray = Physics2D.OverlapCircleAll(transform.position, targetMaxRadius);

        Building closestBuilding = null;
        // Lặp qua tất cả các collider tìm thấy
        foreach (Collider2D collider2D in collider2DArray)
        {
            // Kiểm tra xem collider có component Building không
            Building building = collider2D.GetComponent<Building>();
            if (building != null)
            {
                // Đây là một tòa nhà!
                // Nếu đây là tòa nhà đầu tiên được tìm thấy, hãy đặt nó là tòa nhà gần nhất
                if (closestBuilding == null)
                {
                    closestBuilding = building;
                }
                else
                {
                    // Nếu tìm thấy một tòa nhà khác, hãy kiểm tra xem nó có gần hơn tòa nhà gần nhất hiện tại không
                    if (Vector3.Distance(transform.position, building.transform.position) < Vector3.Distance(transform.position, closestBuilding.transform.position))
                    {
                        // Nếu có, hãy đặt nó làm tòa nhà gần nhất mới
                        closestBuilding = building;
                    }
                }
            }
        }
        // Nếu tìm thấy tòa nhà gần nhất, hãy đặt nó làm mục tiêu
        if (closestBuilding != null)
        {
            targetTransform = closestBuilding.transform;
        }
        else
        {
            // Nếu không có tòa nhà nào gần đó, hãy nhắm vào HQ
            Building hqBuilding = BuildingManager.Instance.GetHQBuilding();
            if (hqBuilding != null)
            {
                targetTransform = hqBuilding.transform;
            }
        }
    }
}
