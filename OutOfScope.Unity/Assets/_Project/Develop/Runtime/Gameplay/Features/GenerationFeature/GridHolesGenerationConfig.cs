using UnityEngine;

namespace _Project.Develop.Runtime.Gameplay.Features.GenerationFeature
{
    [CreateAssetMenu(menuName = "Configs/Gameplay/Generation/GridHolesGeneration", fileName = "GridHolesGenerationConfig", order = 0)]
    public class GridHolesGenerationConfig : HolesGenerationConfig
    {
        [field: SerializeField] public string PrefabPath { get; private set; }
        [field: SerializeField, Min(1)] public int Rows { get; private set; }
        [field: SerializeField, Min(1)] public int Columns { get; private set; }
        [field: SerializeField, Min(0.01f)] public Vector2 Spacing { get; private set; }
    }
}
