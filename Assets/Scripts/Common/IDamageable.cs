namespace Omission.Common
{
    /// <summary>
    /// Defines a common contract for gameplay objects
    /// that can receive damage.
    /// </summary>
    public interface IDamageable
    {
        /// <summary>
        /// Applies the specified amount of damage.
        /// The implementing component handles damage validation,
        /// health changes, and death behavior.
        /// </summary>
        /// <param name="amount">The requested damage amount.</param>
        void TakeDamage(float amount);
    }
}