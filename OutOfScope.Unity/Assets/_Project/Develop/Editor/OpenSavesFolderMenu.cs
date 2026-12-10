using _Project.Develop.Runtime.Infrastructure.DataManagment.Repository;
using System.IO;
using UnityEditor;

namespace _Project.Develop.Editor
{
    public static class OpenSavesFolderMenu
    {
        private const string MenuPath = "Tools/Project/Open Saves Folder";

        [MenuItem(MenuPath)]
        private static void OpenSavesFolder()
        {
            Directory.CreateDirectory(SavePaths.LocalFolderPath);
            EditorUtility.RevealInFinder(SavePaths.LocalFolderPath);
        }
    }
}
