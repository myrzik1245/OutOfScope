using System;
using UnityEngine;

namespace _Project.Develop.Runtime.Utils.Progress
{
    public class CountProgressLogger : IProgress<CountProgress>
    {
        private readonly string _message;

        public CountProgressLogger(string message)
        {
            _message = message;
        }

        public void Report(CountProgress value)
        {
            Debug.Log($"{_message} {value.Current}/{value.Total} ({value.Percent * 100}%)");
        }
    }
}
