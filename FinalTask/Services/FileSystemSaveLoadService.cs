using System.IO;

namespace FinalTask.Services
{
    public class FileSystemSaveLoadService : ISaveLoadService<string>
    {
        private readonly string _basePath;
        public FileSystemSaveLoadService(string basePath)
        {
            if (string.IsNullOrWhiteSpace(basePath))
                throw new ArgumentException("Путь не может быть пустым.", nameof(basePath));
            _basePath = basePath;
            EnsureDirectoryExists();
        }
        public void SaveData(string data, string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                throw new ArgumentException("Идентификатор не может быть пустым.", nameof(id));
            EnsureDirectoryExists();
            string filePath = GetFilePath(id);
            File.WriteAllText(filePath, data ?? string.Empty);
        }

        public string LoadData(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                throw new ArgumentException("Идентификатор не может быть пустым.", nameof(id));
            EnsureDirectoryExists();
            string filePath = GetFilePath(id);
            if (!File.Exists(filePath))
            {
                return null;
            }
            return File.ReadAllText(filePath);
        }
        private void EnsureDirectoryExists()
        {
            if (!Directory.Exists(_basePath))
            {
                Directory.CreateDirectory(_basePath);
            }
        }
        private string GetFilePath(string id)
        {
            string safeId = Path.GetFileName(id);
            if (string.IsNullOrWhiteSpace(safeId))
                throw new ArgumentException("Некорректный идентификатор.", nameof(id));
            if (!Path.HasExtension(safeId))
                safeId += ".txt";
            return Path.Combine(_basePath, safeId);
        }

    }
}