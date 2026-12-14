using Cysharp.Threading.Tasks;
using System.IO;
using System.Threading;

namespace _Project.Develop.Runtime.Infrastructure.DataManagment.Repository
{
    public class LocalSaveDataRepository : ISaveDataRepository
    {
        private const string TempFileExtension = "tmp";
        private const string BackupFileExtension = "bak";
        private const string CorruptedFileExtension = "corrupted";

        private string FolderPath => SavePaths.LocalFolderPath;

        public UniTask WriteAsync(string key, string data)
        {
            Directory.CreateDirectory(FolderPath);

            string path = FullPathFor(key);
            string tempPath = WithExtension(path, TempFileExtension);

            File.WriteAllText(tempPath, data);

            if (File.Exists(path))
                File.Replace(tempPath, path, WithExtension(path, BackupFileExtension));
            else
                File.Move(tempPath, path);

            return UniTask.CompletedTask;
        }

        public async UniTask<string> ReadAsync(string key, CancellationToken cancellationToken)
        {
            string path = FullPathFor(key);

            if (File.Exists(path) == false)
                return null;

            return await File.ReadAllTextAsync(path, cancellationToken);
        }

        public UniTask DeleteAsync(string key)
        {
            string path = FullPathFor(key);

            DeleteFile(path);
            DeleteFile(WithExtension(path, BackupFileExtension));
            DeleteFile(WithExtension(path, CorruptedFileExtension));

            return UniTask.CompletedTask;
        }

        public UniTask<bool> ExistsAsync(string key, CancellationToken cancellationToken)
        {
            string path = FullPathFor(key);
            
            return UniTask.FromResult(File.Exists(path) || File.Exists(WithExtension(path, BackupFileExtension)));
        }

        public UniTask<bool> RestoreBackupAsync(string key)
        {
            string path = FullPathFor(key);
            string backupPath = WithExtension(path, BackupFileExtension);

            if (File.Exists(backupPath) == false)
                return UniTask.FromResult(false);

            if (File.Exists(path))
            {
                string corruptedPath = WithExtension(path, CorruptedFileExtension);
                
                DeleteFile(corruptedPath);
                
                File.Move(path, corruptedPath);
            }
            
            File.Copy(backupPath, path);
            
            return UniTask.FromResult(true);
        }

        private string FullPathFor(string key)
        {
            return SavePaths.FilePathFor(key);
        }

        private string WithExtension(string path, string extension)
        {
            return path + "." + extension;
        }

        private void DeleteFile(string path)
        {
            if (File.Exists(path))
                File.Delete(path);
        }
    }
}
