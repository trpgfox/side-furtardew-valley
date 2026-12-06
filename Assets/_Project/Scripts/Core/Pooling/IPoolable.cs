namespace Furtardew.Core
{
    /// <summary>Optional hooks for components living on pooled objects.</summary>
    public interface IPoolable
    {
        void OnTakenFromPool();

        void OnReturnedToPool();
    }
}
