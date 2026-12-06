namespace Furtardew.Core
{
    /// <summary>
    /// A system that persists its own state as a JSON blob under a unique, stable key.
    /// Reference other assets by <see cref="IdentifiedSO.Id"/>, never by object reference.
    /// </summary>
    public interface ISaveable
    {
        string SaveKey { get; }

        string CaptureState();

        void RestoreState(string json);
    }
}
