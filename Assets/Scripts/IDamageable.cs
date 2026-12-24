// INTERFACE: a promise. Every class that uses it must have these members.
// PlayerController and Enemy are different kinds of classes, but both can take damage.
public interface IDamageable
{
    bool IsAlive { get; }

    void TakeDamage(int amount);
}
