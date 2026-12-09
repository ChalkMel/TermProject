using Core.Core;

namespace Core
{
    public static class MinigameContext
    {
        public static MinigameConfig Current { get; internal set; }

        public static T GetSettings<T>() where T : MinigameSettingsBase
            => Current != null ? Current.Settings as T : null;
    }
}