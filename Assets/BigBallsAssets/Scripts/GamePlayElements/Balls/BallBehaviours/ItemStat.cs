namespace BigBalls.GameplayObjects
{
    public struct ItemStat
    {
        public string Name;
        public float Value;
        public float NextValue;
        public bool IsPercent;

        public ItemStat(string name, float value, float nextValue, bool isPercent = false)
        {
            Name = name;
            Value = value;
            NextValue = nextValue;
            IsPercent = isPercent;
        }
        public ItemStat (string name, float value, bool isPercent = false)
        {
            Name = name;
            Value = value;
            NextValue = 0;
            IsPercent = isPercent;
        }
    }
}