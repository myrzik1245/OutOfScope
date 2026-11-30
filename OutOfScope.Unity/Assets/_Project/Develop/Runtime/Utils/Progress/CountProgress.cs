namespace _Project.Develop.Runtime.Utils.Progress
{
    public readonly struct CountProgress
    {
        public readonly int Current;
        public readonly int Total;

        public CountProgress(int current, int total)
        {
            Current = current;
            Total = total;
        }

        public float Percent => Total > 0 ? (float)Current / Total : 0;
    }
}
