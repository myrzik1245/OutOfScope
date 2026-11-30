using System.Collections.Generic;
using UnityEngine;

namespace _Project.Develop.Runtime.Gameplay.Features.HoleFeature
{
    public class ReadOnlyHolesContainer : MonoBehaviour, IReadOnlyHoleContainer
    {
        [SerializeField] private List<Hole> _holes;

        public IEnumerable<IHole> Holes => _holes;
    }
}
