using UnityEngine;

public class PlayerCtrl : MonoBehaviour
{
    // ================================
    // 참조
    // ================================
    [Header("References")]

    // 플레이어 스탯 스크립트
    [SerializeField] private PlayerStats playerStats;

    // 공격할 적 레이어
    // 일반 적과 보스 모두 이 레이어에 포함시키면 됨
    [SerializeField] private LayerMask enemyLayer;

    // ================================
    // 처치 카운트
    // ================================
    [Header("Kill Count")]

    // 적 처치 수를 관리하는 매니저
    [SerializeField] private KillCountManager killCountManager;

    // ================================
    // 감지 / 공격 설정
    // ================================
    [Header("Detection Settings")]

    // 적을 감지할 수 있는 범위
    [SerializeField] private float detectRange = 5f;

    // 실제 공격 가능한 범위
    [SerializeField] private float attackRange = 1.5f;

    // 공격 간격
    [SerializeField] private float attackCooldown = 1f;

    // ================================
    // 런타임 변수
    // ================================

    // 현재 공격 대상
    private ICombatTarget targetEnemy;

    // 현재 공격 대상의 Transform
    private Transform targetTransform;

    // 마지막으로 공격한 시간
    private float lastAttackTime;

    private void Awake()
    {
        if (playerStats == null)
            playerStats = GetComponent<PlayerStats>();

        if (killCountManager == null)
            killCountManager = KillCountManager.Instance;
    }

    private void Update()
    {
        if (playerStats == null || playerStats.IsDead)
            return;

        if (targetEnemy == null || targetEnemy.IsDead || targetTransform == null)
        {
            FindNearestEnemy();
        }

        if (targetEnemy != null)
        {
            TryAttack();
        }
    }

    // ================================
    // 가장 가까운 적 찾기
    // ================================
    private void FindNearestEnemy()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(
            transform.position,
            detectRange,
            enemyLayer
        );

        ICombatTarget nearestTarget = null;
        Transform nearestTransform = null;
        float nearestDistance = Mathf.Infinity;

        foreach (Collider2D hit in hits)
        {
            ICombatTarget combatTarget = hit.GetComponentInParent<ICombatTarget>();

            if (combatTarget == null || combatTarget.IsDead)
                continue;

            Component targetComponent = combatTarget as Component;

            if (targetComponent == null)
                continue;

            float distance = Vector2.Distance(
                transform.position,
                targetComponent.transform.position
            );

            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearestTarget = combatTarget;
                nearestTransform = targetComponent.transform;
            }
        }

        targetEnemy = nearestTarget;
        targetTransform = nearestTransform;
    }

    // ================================
    // 공격 시도
    // ================================
    private void TryAttack()
    {
        if (targetEnemy == null || targetTransform == null)
            return;

        float distance = Vector2.Distance(
            transform.position,
            targetTransform.position
        );

        if (distance > attackRange)
            return;

        if (Time.time < lastAttackTime + attackCooldown)
            return;

        Attack(targetEnemy);

        lastAttackTime = Time.time;
    }

    // ================================
    // 실제 공격 처리
    // ================================
    private void Attack(ICombatTarget target)
    {
        if (target == null || target.IsDead)
            return;

        bool isHit = playerStats.CheckHit(target.Evasion);

        if (!isHit)
        {
            Debug.Log("공격 빗나감");
            return;
        }

        bool isCritical;
        int damage = playerStats.CalculateDamage(target.Defense, out isCritical);

        target.TakeDamage(damage);

        // 일반 적을 죽였을 때만 킬 카운트 증가
        // 보스 처치는 보스 클리어 보상 로직에서 따로 처리하는 게 좋음
        if (target.IsDead && target is EnemyStats)
        {
            AddKillCount();
        }

        if (isCritical)
        {
            Debug.Log($"크리티컬 공격! {damage} 데미지");
        }
        else
        {
            Debug.Log($"일반 공격! {damage} 데미지");
        }
    }

    // ================================
    // 처치 카운트 증가
    // ================================
    private void AddKillCount()
    {
        if (killCountManager == null)
            killCountManager = KillCountManager.Instance;

        if (killCountManager == null)
        {
            Debug.LogWarning("PlayerCtrl: KillCountManager를 찾을 수 없습니다.");
            return;
        }

        killCountManager.AddKill();
    }

    // ================================
    // Scene 뷰에서 범위 표시
    // ================================
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectRange);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}