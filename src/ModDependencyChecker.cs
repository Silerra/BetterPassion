using RimWorld;
using Verse;

namespace BetterPassionIcons
{
    public class ModDependencyChecker : GameComponent
    {
        private const string HarmonyPackageId = "brrainz.harmony";

        private bool checkedDependencies;

        public ModDependencyChecker(Game game) { }

        public override void FinalizeInit()
        {
            base.FinalizeInit();

            if (checkedDependencies)
                return;

            checkedDependencies = true;

            if (!ModsConfig.IsActive(HarmonyPackageId))
            {
                const string message = "Better Passion benötigt Harmony (brrainz.harmony). Bitte installiere und aktiviere Harmony.";
                Log.Error($"[BetterPassionIcons] {message}");
                Messages.Message(message, MessageTypeDefOf.RejectInput, historical: false);
            }
        }
    }
}
