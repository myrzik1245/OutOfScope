using _Project.Develop.Runtime.Infrastructure.DataManagment.Repository;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace _Project.Develop.Editor
{
    public class DeleteSavesMenu
    {
        private const string MenuPath = "Tools/Project/Delete Saves";

        [MenuItem(MenuPath)]
        private static void DeleteSaves()
        {
            string folderPath = SavePaths.LocalFolderPath;

            if (Directory.Exists(folderPath) == false)
            {
                Debug.Log($"No saves to delete: {folderPath}");
                return;
            }
            
            if (EditorUtility.DisplayDialog("Delete saves", $"Delete all saves in '{folderPath}'?", "Delete", "Cancel") == false)
                return;
            
            Directory.Delete(folderPath, true);
        }
    }
}
