namespace XpExpansions.Information.Dash
{
    internal class DashData
    {
        public static readonly DashData[] Template = new DashData[]
        {
            new()
            {
                DebugName = "Template",
                DataChanges = new()
                {
                    new()
                    {
                        Duration = 0.25f,
                        Cooldown = 2.5f,
                        Speed = 14f
                    }
                }
            }
        };

        public int LevelLayoutID { get; set; } = 0;
        public string DebugName { get; set; } = string.Empty;
        public List<LevelData> DataChanges { get; set; } = new();   

        public class LevelData
        {
            public int Level { get; set; } = 0;

            public bool Enabled { get; set; } = false;
            public float Duration { get; set; } = 0f;
            public float Cooldown { get; set; } = 0f;
            public float Speed { get; set; } = 0f;
            public bool DisableGravity { get; set; } = true;
            public bool AllowInAir { get; set; } = true;
            public bool AllowOnGround { get; set; } = true;
        }
    }
}
