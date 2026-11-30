using System.Collections.Generic;

namespace _Project.Develop.Runtime.Gameplay.Features.HoleFeature
{
    public interface IReadOnlyHoleContainer
    {
        public IEnumerable<IHole> Holes { get; }
    }
}
