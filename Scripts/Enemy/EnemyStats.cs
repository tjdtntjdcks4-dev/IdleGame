using System;
using UnityEngine;

public class EnemyStats : MonoBehaviour, ICombatTarget
{
    // ================================
    // 적 기본 스탯
    // ================================
    [Header("Enemy Stats")]

    // 적의 최대 체력
    [SerializeField] private int maxHealth = 50;

    // 적의 방어력
    // 플레이어가 데미지를 계산할 때 사용됨
    [SerializeField] private int defense = 2;

    // 적의 회피율
    // 플레이어 공격이 빗나갈 확률 계산에 사용됨
    [Range(0f, 100f)]
    [SerializeField] private float evasion = 5f;

    // ================================
    // 런타임 체력
    // ================================
    [Header("Runtime")]

    // 현재 체력
    [SerializeField] private int currentHealth;

    // 사망 처리 중복 방지
    [SerializeField] private bool isDead;

    // ================================
    // 외부 접근용 프로퍼티
    // ================================
    public int MaxHealth => maxHealth;
    public int CurrentHealth => currentHealth;
    public int Defense => defense;
    public float Evasion => evasion;
    public bool IsDead => isDead;

    // ================================
    // 이벤트
    // ================================

    // 적 체력이 바뀔 때 실행
    // 첫 번째 int: 현재 체력
    // 두 번째 int: 최대 체력
    public event Action<int, int> OnHealthChanged;

    // 적이 죽었을 때 실행
    public event Action OnDead;

    private void Awake()
    {
        currentHealth = maxHealth;
        isDead = false;

        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    // ================================
    // 데미지 받기
    // ================================
    public void TakeDamage(int damage)
    {
        if (isDead)
            return;

        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        OnHealthChanged?.Invoke(currentHealth, maxHealth);

        Debug.Log($"{gameObject.name}이 {damage} 데미지를 받음. 남은 체력: {currentHealth}");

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
        if (isDead)
            return;

        isDead = true;

        Debug.Log($"{gameObject.name} 사망");

        OnDead?.Invoke();

        Destroy(gameObject);
    }
}