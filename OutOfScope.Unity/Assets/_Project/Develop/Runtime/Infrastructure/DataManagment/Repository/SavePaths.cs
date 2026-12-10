using System.IO;
using UnityEngine;

namespace _Project.Develop.Runtime.Infrastructure.DataManagment.Repository
{
    public class SavePaths
    {
        private const string LocalFolderName = "Saves";
        private const string SaveFileExtension = "save";
        
        public static string LocalFolderPath => Path.Combine(Application.persistentDataPath, LocalFolderName);

        public static string FilePathFor(string key)
        {
            return Path.Combine(LocalFolderPath, $"{key}.{SaveFileExtension}");
        }
    }
}
