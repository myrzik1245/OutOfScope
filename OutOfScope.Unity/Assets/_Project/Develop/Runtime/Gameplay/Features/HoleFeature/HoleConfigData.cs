using System;
using UnityEngine;

namespace _Project.Develop.Runtime.Gameplay.Features.HoleFeature
{
    [Serializable]
    public class HoleConfigData
    {
        [field: SerializeField] public string PrefabPath { get; private set; }
        [field: SerializeField] public Vector3 Position { get; private set; }
    }
}
