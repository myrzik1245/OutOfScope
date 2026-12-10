using _Project.Develop.Runtime.Utils.Reactive.Event;
using UnityEngine;

namespace _Project.Develop.Runtime.Infrastructure.ApplicationStatus
{
    public class ApplicationLifecycleNotifier : MonoBehaviour, IApplicationLifecycleNotifier
    {
        private readonly ReactiveEvent _paused = new();
        private readonly ReactiveEvent _quited = new();

        public IReadOnlyReactiveEvent Paused => _paused;
        public IReadOnlyReactiveEvent Quited => _quited;

        private void Awake()
        {
            DontDestroyOnLoad(gameObject);
        }

        private void OnApplicationPause(bool pauseStatus)
        {
            if (pauseStatus)
                _paused.Invoke();
        }
        
        private void OnApplicationQuit()
        {
            _quited.Invoke();
        }
    }
}
