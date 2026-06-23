using System;
using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    // ================================
    // 기본 스탯
    // ================================

    [Header("Base Stats")]

    // 플레이어의 기본 공격력
    // 적에게 주는 데미지 계산에 사용됨
    [SerializeField] private int attackPower = 10;

    // 플레이어의 최대 체력
    // 게임 시작 시 currentHealth가 이 값으로 설정됨
    [SerializeField] private int maxHealth = 100;

    // 플레이어의 방어력
    // 적에게 받는 데미지를 줄이는 데 사용됨
    [SerializeField] private int defense = 5;


    // ================================
    // 확률 관련 스탯
    // ================================

    [Header("Chance Stats")]

    // 크리티컬 확률
    // 10이면 10% 확률로 크리티컬 발생
    [Range(0f, 100f)]
    [SerializeField] private float criticalChance = 10f;

    // 명중률
    // 공격이 적에게 맞을 확률
    // 적의 회피율과 비교해서 최종 명중 여부를 계산함
    [Range(0f, 100f)]
    [SerializeField] private float accuracy = 90f;

    // 회피율
    // 적의 공격을 피할 확률
    [Range(0f, 100f)]
    [SerializeField] private float evasion = 5f;


    // ================================
    // 데미지 관련 스탯
    // ================================

    [Header("Damage Stats")]

    // 크리티컬 데미지 배율
    // 150이면 크리티컬 발생 시 1.5배 데미지
    // 200이면 2배 데미지
    [Tooltip("150이면 크리티컬 발생 시 1.5배 데미지")]
    [SerializeField] private float criticalDamage = 150f;


    // ================================
    // 사망 설정
    // ================================

    [Header("Death Settings")]

    // 플레이어가 사망한 뒤 Destroy되기까지의 시간
    // 0이면 사망 즉시 제거됨
    [SerializeField] private float destroyDelay = 0f;


    // ================================
    // 런타임 체력
    // ================================

    [Header("Runtime")]

    // 현재 체력
    // 게임 도중 계속 변하는 값
    [SerializeField] private int currentHealth;

    // 플레이어 사망 여부
    // 사망 처리가 여러 번 실행되는 것을 막기 위해 사용
    [SerializeField] private bool isDead;


    // ================================
    // 외부에서 읽기 전용으로 접근하는 프로퍼티
    // ================================

    // 다른 스크립트에서 공격력을 읽을 수 있게 함
    public int AttackPower => attackPower;

    // 다른 스크립트에서 최대 체력을 읽을 수 있게 함
    public int MaxHealth => maxHealth;

    // 다른 스크립트에서 현재 체력을 읽을 수 있게 함
    public int CurrentHealth => currentHealth;

    // 다른 스크립트에서 방어력을 읽을 수 있게 함
    public int Defense => defense;

    // 다른 스크립트에서 크리티컬 확률을 읽을 수 있게 함
    public float CriticalChance => criticalChance;

    // 다른 스크립트에서 명중률을 읽을 수 있게 함
    public float Accuracy => accuracy;

    // 다른 스크립트에서 회피율을 읽을 수 있게 함
    public float Evasion => evasion;

    // 다른 스크립트에서 크리티컬 데미지를 읽을 수 있게 함
    public float CriticalDamage => criticalDamage;

    // 플레이어 사망 여부
    public bool IsDead => isDead;


    // ================================
    // 이벤트
    // ================================

    // 체력이 바뀔 때 실행되는 이벤트
    // UI 체력바 갱신 등에 사용 가능
    // 첫 번째 int: 현재 체력
    // 두 번째 int: 최대 체력
    public event Action<int, int> OnHealthChanged;

    // 플레이어가 죽었을 때 실행되는 이벤트
    public event Action OnDead;


    // ================================
    // Unity 생명주기 함수
    // ================================

    private void Awake()
    {
        // 게임 시작 시 현재 체력을 최대 체력으로 설정
        currentHealth = maxHealth;

        // 시작 시에는 살아있는 상태로 초기화
        isDead = false;

        // 체력 UI가 있다면 초기 체력 값을 반영하도록 이벤트 호출
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }


    // ================================
    // 공격 데미지 계산
    // ================================

    public int CalculateDamage(int targetDefense, out bool isCritical)
    {
        // 기본 데미지 계산
        // 공격력에서 적의 방어력을 뺌
        // 최소 데미지는 1로 보장
        int damage = Mathf.Max(1, attackPower - targetDefense);

        // 크리티컬이 발생했는지 확인
        isCritical = CheckCritical();

        // 크리티컬이 발생했다면 데미지에 크리티컬 배율 적용
        if (isCritical)
        {
            damage = Mathf.RoundToInt(damage * (criticalDamage / 100f));
        }

        // 최종 데미지 반환
        return damage;
    }


    // ================================
    // 명중 판정
    // ================================

    public bool CheckHit(float targetEvasion)
    {
        // 최종 명중 확률 계산
        // 내 명중률에서 상대의 회피율을 뺌
        float hitChance = accuracy - targetEvasion;

        // 명중 확률 제한
        // 최소 5%, 최대 100%
        hitChance = Mathf.Clamp(hitChance, 5f, 100f);

        // 0~100 사이 랜덤 값을 뽑아서 명중 여부 판단
        return UnityEngine.Random.Range(0f, 100f) <= hitChance;
    }


    // ================================
    // 크리티컬 판정
    // ================================

    public bool CheckCritical()
    {
        // 0~100 사이 랜덤 값을 뽑아서 크리티컬 여부 판단
        return UnityEngine.Random.Range(0f, 100f) <= criticalChance;
    }


    // ================================
    // 데미지 받기
    // ================================

    public void TakeDamage(int incomingDamage)
    {
        // 이미 죽은 상태라면 데미지를 받지 않음
        if (isDead)
            return;

        // 최종 피해량 계산
        // 들어온 데미지에서 방어력을 뺌
        // 최소 피해량은 1
        int finalDamage = Mathf.Max(1, incomingDamage - defense);

        // 현재 체력 감소
        currentHealth -= finalDamage;

        // 현재 체력이 0보다 작아지거나 최대 체력을 넘지 않도록 제한
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        // 체력이 변경되었으므로 이벤트 호출
        OnHealthChanged?.Invoke(currentHealth, maxHealth);

        // 체력이 0 이하가 되면 사망 처리
        if (currentHealth <= 0)
        {
            Die();
        }
    }


    // ================================
    // 사망 처리
    // ================================

    private void Die()
    {
        // 사망 처리가 중복 실행되는 것을 방지
        if (isDead)
            return;

        // 사망 상태로 변경
        isDead = true;

        // 사망 로그 출력
        Debug.Log($"{gameObject.name} 사망");

        // 사망 이벤트 호출
        // 게임오버 UI, 애니메이션, 사운드 등을 연결할 때 사용 가능
        OnDead?.Invoke();

        // 플레이어 오브젝트 제거
        Destroy(gameObject, destroyDelay);
    }


    // ================================
    // 체력 회복
    // ================================

    public void Heal(int amount)
    {
        // 죽은 상태라면 회복하지 않음
        if (isDead)
            return;

        // 현재 체력 증가
        currentHealth += amount;

        // 최대 체력을 넘지 않도록 제한
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        // 체력이 변경되었으므로 이벤트 호출
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }


    // ================================
    // 스탯 증가 함수들
    // 장비, 레벨업, 버프 등에 사용 가능
    // ================================

    public void IncreaseAttackPower(int amount)
    {
        // 공격력 증가
        attackPower += amount;
    }

    public void IncreaseMaxHealth(int amount, bool healToFull = false)
    {
        // 최대 체력 증가
        maxHealth += amount;

        if (healToFull)
        {
            // healToFull이 true면 체력을 최대 체력까지 회복
            currentHealth = maxHealth;
        }
        else
        {
            // 최대 체력 변경 후 현재 체력이 범위를 벗어나지 않도록 제한
            currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        }

        // 체력이 변경될 수 있으므로 이벤트 호출
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    public void IncreaseDefense(int amount)
    {
        // 방어력 증가
        defense += amount;
    }

    public void IncreaseCriticalChance(float amount)
    {
        // 크리티컬 확률 증가
        // 0~100 사이로 제한
        criticalChance = Mathf.Clamp(criticalChance + amount, 0f, 100f);
    }

    public void IncreaseAccuracy(float amount)
    {
        // 명중률 증가
        // 0~100 사이로 제한
        accuracy = Mathf.Clamp(accuracy + amount, 0f, 100f);
    }

    public void IncreaseEvasion(float amount)
    {
        // 회피율 증가
        // 0~100 사이로 제한
        evasion = Mathf.Clamp(evasion + amount, 0f, 100f);
    }

    public void IncreaseCriticalDamage(float amount)
    {
        // 크리티컬 데미지 증가
        // 예: 150에서 10 증가하면 160, 즉 1.6배 데미지
        criticalDamage += amount;
    }
}
