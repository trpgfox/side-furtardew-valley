namespace Furtardew.Core
{
    public interface ISaveStorage
    {
        bool Exists(string slot);

        void Write(string slot, string content);

        string Read(string slot);

        void Delete(string slot);
    }
}
