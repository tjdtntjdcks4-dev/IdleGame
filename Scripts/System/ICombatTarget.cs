public interface ICombatTarget
{
    int MaxHealth { get; }
    int CurrentHealth { get; }
    int Defense { get; }
    float Evasion { get; }
    bool IsDead { get; }

    void TakeDamage(int damage);
}