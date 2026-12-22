namespace LegendesAmazighes.Core
{
    /// <summary>
    /// Résultat du contrôle fait avant de lancer une histoire
    /// </summary>
    public enum StoryLaunchResult
    {
        Ready,
        Locked,
        MissingScene
    }

    /// <summary>
    /// Règle de lancement d'une histoire, sans dépendance à Unity
    /// </summary>
    public static class StoryLaunch
    {
        public static StoryLaunchResult Check(bool isUnlocked, string sceneName)
        {
            if (!isUnlocked)
            {
                return StoryLaunchResult.Locked;
            }

            return string.IsNullOrWhiteSpace(sceneName)
                ? StoryLaunchResult.MissingScene
                : StoryLaunchResult.Ready;
        }
    }
}
