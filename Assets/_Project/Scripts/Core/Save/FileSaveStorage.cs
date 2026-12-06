using System.IO;

namespace Furtardew.Core
{
    /// <summary>Writes save slots as JSON files. Writes go through a temp file so a crash never corrupts a slot.</summary>
    public sealed class FileSaveStorage : ISaveStorage
    {
        private const string Extension = ".json";
        private const string TempSuffix = ".tmp";
        private const string BackupSuffix = ".bak";

        private readonly string _directory;

        public FileSaveStorage(string directory)
        {
            _directory = directory;
        }

        public bool Exists(string slot) => File.Exists(PathFor(slot));

        public void Write(string slot, string content)
        {
            Directory.CreateDirectory(_directory);
            string path = PathFor(slot);
            string temp = path + TempSuffix;
            File.WriteAllText(temp, content);
            if (File.Exists(path))
            {
                File.Replace(temp, path, path + BackupSuffix);
            }
            else
            {
                File.Move(temp, path);
            }
        }

        public string Read(string slot) => File.ReadAllText(PathFor(slot));

        public void Delete(string slot)
        {
            string path = PathFor(slot);
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }

        private string PathFor(string slot) => Path.Combine(_directory, slot + Extension);
    }
}
