using EndskApi.Api;
using GTFuckingXP.Information.Level;
using Il2CppInterop.Runtime.Injection;
using Player;
using System.Text.Json;
using XpExpansions.Information;
using XpExpansions.Information.Dash;
using XpExpansions.Information.ToolAbility;

namespace XpExpansions.Manager
{
    internal class DashManager : BaseManager
    {
        private const string _expansionFileName = "Dash.json";

        public static DashData.LevelData ActiveAbility { get; private set; } = new();
        private static List<DashData> JsonData = new();

        public override void Initialize()
        {
            WriteDefaultJsonBlocks();
            UpdateEverything();
        }

        public override void LevelReached(PlayerAgent player, Level level)
        {
            if (!GTFuckingXP.Extensions.CacheApiWrapper.TryGetFullActiveLevel(player, out var activeLevel)) return;

            var levelLayoutID = activeLevel.Layout.PersistentId;
            var dashData = JsonData.Find(it => it.LevelLayoutID == levelLayoutID);
            if (dashData == null) return;

            for (int i = dashData.DataChanges.Count - 1; i >= 0; i--)
            {
                var dataChange = dashData.DataChanges[i];
                if (dataChange.Level <= level.LevelNumber)
                {
                    ActiveAbility = dataChange;
                    var comp = player.GetComponent<DashHandler>();
                    if (dataChange.Enabled)
                    {
                        comp ??= player.gameObject.AddComponent<DashHandler>();
                        comp.enabled = true;
                    }
                    else
                    {
                        if (comp != null)
                            comp.enabled = false;
                    }
                    break;
                }
            }
        }

        public override void LevelCleanup()
        {
            ActiveAbility = new();
            var player = PlayerManager.GetLocalPlayerAgent();
            var comp = player.GetComponent<DashHandler>();
            if (comp != null)
                comp.enabled = false;
        }
        private void UpdateEverything()
        {
            JsonData = ExpJson.Deserialize<List<DashData>>(File.ReadAllText(Path.Combine(FolderPath, _expansionFileName)))!;

            foreach (var data in JsonData)
            {
                data.DataChanges.Sort((x, y) => x.Level.CompareTo(y.Level));
            }
        }

        private void WriteDefaultJsonBlocks()
        {
            if (!Directory.Exists(FolderPath))
            {
                Directory.CreateDirectory(FolderPath);
            }

            var dashAbilityPath = Path.Combine(FolderPath, _expansionFileName);
            if (!File.Exists(dashAbilityPath))
            {
                File.WriteAllText(dashAbilityPath, ExpJson.Serialize(DashData.Template));
            }
        }
    }
}
