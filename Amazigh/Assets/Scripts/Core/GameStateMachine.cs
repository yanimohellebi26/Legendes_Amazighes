namespace LegendesAmazighes.Core
{
    /// <summary>
    /// États possibles du jeu
    /// </summary>
    public enum GameState
    {
        MainMenu,
        ExploringHub,
        PlayingLevel,
        Paused
    }

    /// <summary>
    /// Règles de transition entre les états du jeu.
    /// Aucune dépendance à Unity : testable en dehors de l'éditeur.
    /// </summary>
    public sealed class GameStateMachine
    {
        private GameState stateBeforePause;

        public GameState Current { get; private set; }

        /// <summary>
        /// Vrai quand le temps du jeu doit être arrêté
        /// </summary>
        public bool IsTimeFrozen => Current == GameState.Paused;

        public GameStateMachine(GameState initial = GameState.MainMenu)
        {
            Current = initial;
            stateBeforePause = initial == GameState.Paused ? GameState.MainMenu : initial;
        }

        /// <summary>
        /// Passe à un autre état. Renvoie false si rien ne change.
        /// La pause n'est possible que depuis le Hub ou un niveau.
        /// </summary>
        public bool ChangeTo(GameState next)
        {
            if (next == Current)
            {
                return false;
            }

            if (next == GameState.Paused)
            {
                if (Current != GameState.ExploringHub && Current != GameState.PlayingLevel)
                {
                    return false;
                }

                stateBeforePause = Current;
            }

            Current = next;
            return true;
        }

        public bool Pause()
        {
            return ChangeTo(GameState.Paused);
        }

        /// <summary>
        /// Quitte la pause et revient à l'état d'avant (Hub ou niveau)
        /// </summary>
        public bool Resume()
        {
            return Current == GameState.Paused && ChangeTo(stateBeforePause);
        }
    }
}
