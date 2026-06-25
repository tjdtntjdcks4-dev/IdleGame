using System;
using UnityEngine;

public class BossStats : MonoBehaviour, ICombatTarget
{
    // ================================
    // 보스 기본 스탯
    // ================================
    [Header("Boss Stats")]
    [SerializeField] private int maxHealth = 500;
    [SerializeField] private int defense = 5;

    [Range(0f, 100f)]
    [SerializeField] private float evasion = 2f;

    // ================================
    // 사망 설정
    // ================================
    [Header("Death Settings")]
    [SerializeField] private float destroyDelay = 0f;

    // ================================
    // 런타임 체력
    // ================================
    [Header("Runtime")]
    [SerializeField] private int currentHealth;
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
    public event Action<int, int> OnHealthChanged;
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

        // 재화 보상 지급
        GetComponent<CurrencyRewardDropper>()?.DropReward();

        OnDead?.Invoke();

        Destroy(gameObject, destroyDelay);
    }
}