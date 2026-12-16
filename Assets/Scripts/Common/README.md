# Shared gameplay contracts

`IDamageable` in namespace `Omission.Common` defines `void TakeDamage(float amount)`. Player health and firearm test targets implement it. Firearms locate an implementation on the hit collider or its parents. Enemy health should implement the same contract rather than introduce a competing damage interface.

The receiver owns validation, health limits, death and any resulting events. Damage is a requested amount, not a guarantee of actual health lost. Keep the implementation on the collider hierarchy and handle repeated damage after death safely. The interface does not define healing, health getters or death events.

See [combat](../Player/Combat/README.md) and [player health](../Player/Health/README.md).
