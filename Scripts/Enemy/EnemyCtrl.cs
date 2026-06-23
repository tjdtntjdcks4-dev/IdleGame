using UnityEngine;

public class EnemyCtrl : MonoBehaviour
{
    // ================================
    // 참조
    // ================================

    [Header("References")]

    // 적 자신의 스탯
    [SerializeField] private EnemyStats enemyStats;

    // 공격할 플레이어 레이어
    // Player 오브젝트의 Layer를 Player로 설정하고 여기에 넣으면 됨
    [SerializeField] private LayerMask playerLayer;


    // ================================
    // 공격 스탯
    // ================================

    [Header("Attack Stats")]

    // 적 공격력
    [SerializeField] private int attackPower = 10;

    // 적 명중률
    // 플레이어 회피율과 비교해서 명중 여부를 계산함
    [Range(0f, 100f)]
    [SerializeField] private float accuracy = 85f;

    // 적 크리티컬 확률
    [Range(0f, 100f)]
    [SerializeField] private float criticalChance = 5f;

    // 적 크리티컬 데미지
    // 150이면 1.5배 데미지
    [SerializeField] private float criticalDamage = 150f;


    // ================================
    // 감지 / 공격 설정
    // ================================

    [Header("Detection Settings")]

    // 플레이어를 감지할 수 있는 범위
    [SerializeField] private float detectRange = 5f;

    // 실제 공격 가능한 범위
    [SerializeField] private float attackRange = 1.5f;

    // 공격 간격
    // 1이면 1초마다 공격
    [SerializeField] private float attackCooldown = 1f;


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
        // Inspector에서 EnemyStats를 넣지 않았을 경우
        // 같은 오브젝트에서 자동으로 찾음
        if (enemyStats == null)
            enemyStats = GetComponent<EnemyStats>();
    }


    private void Update()
    {
        // EnemyStats가 없거나 적이 죽은 상태라면 작동하지 않음
        if (enemyStats == null || enemyStats.IsDead)
            return;

        // 현재 타겟 플레이어가 없거나 죽었다면 다시 찾음
        if (targetPlayer == null || targetPlayer.IsDead)
        {
            FindPlayer();
        }

        // 타겟 플레이어가 있으면 공격 시도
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
        // 적 위치를 기준으로 detectRange 안에 있는 Player 레이어 Collider2D 검색
        Collider2D[] hits = Physics2D.OverlapCircleAll(
            transform.position,
            detectRange,
            playerLayer
        );

        PlayerStats nearestPlayer = null;
        float nearestDistance = Mathf.Infinity;

        foreach (Collider2D hit in hits)
        {
            // PlayerStats가 Collider2D가 붙은 오브젝트 또는 부모에 있을 수 있으므로
            // GetComponentInParent 사용
            PlayerStats player = hit.GetComponentInParent<PlayerStats>();

            // PlayerStats가 없거나 이미 죽은 플레이어면 제외
            if (player == null || player.IsDead)
                continue;

            // 적과 플레이어 사이 거리 계산
            float distance = Vector2.Distance(transform.position, player.transform.position);

            // 가장 가까운 플레이어를 타겟으로 선택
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
        // 타겟이 없으면 공격하지 않음
        if (targetPlayer == null)
            return;

        // 타겟과의 거리 계산
        float distance = Vector2.Distance(transform.position, targetPlayer.transform.position);

        // 공격 범위 밖이면 공격하지 않음
        if (distance > attackRange)
            return;

        // 공격 쿨타임이 아직 지나지 않았으면 공격하지 않음
        if (Time.time < lastAttackTime + attackCooldown)
            return;

        // 공격 실행
        Attack(targetPlayer);

        // 마지막 공격 시간 갱신
        lastAttackTime = Time.time;
    }


    // ================================
    // 실제 공격 처리
    // ================================

    private void Attack(PlayerStats player)
    {
        // 명중 판정
        bool isHit = CheckHit(player.Evasion);

        if (!isHit)
        {
            Debug.Log($"{gameObject.name}의 공격 빗나감");
            return;
        }

        // 기본 데미지
        int damage = attackPower;

        // 크리티컬 판정
        bool isCritical = CheckCritical();

        if (isCritical)
        {
            damage = Mathf.RoundToInt(damage * (criticalDamage / 100f));
        }

        // 플레이어에게 데미지 적용
        // PlayerStats.TakeDamage() 안에서 플레이어 방어력이 적용됨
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
        // 적 명중률에서 플레이어 회피율을 뺀 값
        float hitChance = accuracy - targetEvasion;

        // 최소 5%, 최대 100%로 제한
        hitChance = Mathf.Clamp(hitChance, 5f, 100f);

        // 랜덤값으로 명중 여부 결정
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
        // 감지 범위 표시
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectRange);

        // 공격 범위 표시
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}