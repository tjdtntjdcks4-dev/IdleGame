using UnityEngine;

public class BossCtrl : MonoBehaviour
{
    // ================================
    // 참조
    // ================================
    [Header("References")]

    // 보스 자신의 스탯
    [SerializeField] private BossStats bossStats;

    // 공격할 플레이어 레이어
    [SerializeField] private LayerMask playerLayer;

    // ================================
    // 공격 스탯
    // ================================
    [Header("Attack Stats")]

    // 보스 공격력
    [SerializeField] private int attackPower = 25;

    // 보스 명중률
    [Range(0f, 100f)]
    [SerializeField] private float accuracy = 85f;

    // 보스 크리티컬 확률
    [Range(0f, 100f)]
    [SerializeField] private float criticalChance = 5f;

    // 보스 크리티컬 데미지
    // 150이면 1.5배 데미지
    [SerializeField] private float criticalDamage = 150f;

    // ================================
    // 감지 / 공격 설정
    // ================================
    [Header("Detection Settings")]

    // 플레이어를 감지할 수 있는 범위
    [SerializeField] private float detectRange = 5f;

    // 실제 공격 가능한 범위
    [SerializeField] private float attackRange = 1.8f;

    // 공격 간격
    [SerializeField] private float attackCooldown = 1.5f;

    // ================================
    // 런타임 변수
    // ================================
    [Header("Runtime")]

    // 현재 공격 대상 플레이어
    [SerializeField] private PlayerStats targetPlayer;

    // 마지막 공격 시간
    private float lastAttackTime;

    private void Awake()
    {
        if (bossStats == null)
            bossStats = GetComponent<BossStats>();
    }

    private void Update()
    {
        if (bossStats == null || bossStats.IsDead)
            return;

        if (targetPlayer == null || targetPlayer.IsDead)
        {
            FindPlayer();
        }

        if (targetPlayer != null)
        {
            TryAttack();
        }
    }

    // ================================
    // 플레이어 찾기
    // ================================
    private void FindPlayer()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(
            transform.position,
            detectRange,
            playerLayer
        );

        PlayerStats nearestPlayer = null;
        float nearestDistance = Mathf.Infinity;

        foreach (Collider2D hit in hits)
        {
            PlayerStats player = hit.GetComponentInParent<PlayerStats>();

            if (player == null || player.IsDead)
                continue;

            float distance = Vector2.Distance(
                transform.position,
                player.transform.position
            );

            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearestPlayer = player;
            }
        }

        targetPlayer = nearestPlayer;
    }

    // ================================
    // 공격 시도
    // ================================
    private void TryAttack()
    {
        if (targetPlayer == null)
            return;

        float distance = Vector2.Distance(
            transform.position,
            targetPlayer.transform.position
        );

        if (distance > attackRange)
            return;

        if (Time.time < lastAttackTime + attackCooldown)
            return;

        Attack(targetPlayer);

        lastAttackTime = Time.time;
    }

    // ================================
    // 실제 공격 처리
    // ================================
    private void Attack(PlayerStats player)
    {
        if (player == null || player.IsDead)
            return;

        bool isHit = CheckHit(player.Evasion);

        if (!isHit)
        {
            Debug.Log($"{gameObject.name}의 공격 빗나감");
            return;
        }

        int damage = attackPower;

        bool isCritical = CheckCritical();

        if (isCritical)
        {
            damage = Mathf.RoundToInt(damage * (criticalDamage / 100f));
        }

        player.TakeDamage(damage);

        if (isCritical)
        {
            Debug.Log($"{gameObject.name} 크리티컬 공격! 플레이어에게 {damage} 데미지");
        }
        else
        {
            Debug.Log($"{gameObject.name} 일반 공격! 플레이어에게 {damage} 데미지");
        }
    }

    // ================================
    // 명중 판정
    // ================================
    private bool CheckHit(float targetEvasion)
    {
        float hitChance = accuracy - targetEvasion;
        hitChance = Mathf.Clamp(hitChance, 5f, 100f);

        return Random.Range(0f, 100f) <= hitChance;
    }

    // ================================
    // 크리티컬 판정
    // ================================
    private bool CheckCritical()
    {
        return Random.Range(0f, 100f) <= criticalChance;
    }

    // ================================
    // Scene 뷰에서 감지 범위 / 공격 범위 표시
    // ================================
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectRange);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}