using UnityEngine;
using UnityEngine.SceneManagement;
using LegendesAmazighes.Core;

namespace LegendesAmazighes.Managers
{
    /// <summary>
    /// GameManager principal - Singleton persistant qui gère l'état global du jeu.
    /// Les règles de transition sont dans GameStateMachine.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("Configuration des Scènes")]
        [Tooltip("Nom de la scène Hub")]
        [SerializeField] private string hubSceneName = "Hub";

        [Tooltip("Nom de la scène du menu principal")]
        [SerializeField] private string mainMenuSceneName = "MainMenu";

        [Header("Héros Actuel")]
        [Tooltip("Données du héros actuellement sélectionné")]
        public HeroDataSO currentHero;

        private readonly GameStateMachine states = new GameStateMachine();

        public GameState CurrentState => states.Current;

        /// <summary>
        /// Histoire en cours (null hors d'un niveau lancé depuis le Hub)
        /// </summary>
        public StoryData CurrentStory { get; private set; }

        private void Awake()
        {
            // Singleton persistant
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
                Debug.Log("[GameManager] Initialisation du jeu - Légendes Amazighes");
            }
            else
            {
                Destroy(gameObject);
            }
        }

        /// <summary>
        /// Change l'état du jeu
        /// </summary>
        public void ChangeState(GameState newState)
        {
            GameState previous = states.Current;
            if (states.ChangeTo(newState))
            {
                OnStateChanged(previous);
            }
        }

        /// <summary>
        /// Charge la scène Hub de manière propre
        /// </summary>
        public void LoadHub()
        {
            if (LoadScene(hubSceneName, GameState.ExploringHub))
            {
                CurrentStory = null;
            }
        }

        /// <summary>
        /// Charge une scène de niveau spécifique
        /// </summary>
        public bool LoadLevel(string levelSceneName)
        {
            return LoadScene(levelSceneName, GameState.PlayingLevel);
        }

        /// <summary>
        /// Charge le menu principal
        /// </summary>
        public void LoadMainMenu()
        {
            if (LoadScene(mainMenuSceneName, GameState.MainMenu))
            {
                CurrentStory = null;
            }
        }

        /// <summary>
        /// Lance une histoire si elle est déverrouillée et que sa scène existe
        /// </summary>
        public StoryLaunchResult SelectStory(StoryData story)
        {
            StoryLaunchResult result = StoryLaunch.Check(story.isUnlocked, story.sceneName);

            if (result == StoryLaunchResult.Ready && !LoadLevel(story.sceneName))
            {
                result = StoryLaunchResult.MissingScene;
            }

            if (result == StoryLaunchResult.Ready)
            {
                CurrentStory = story;
            }

            return result;
        }

        /// <summary>
        /// Met le jeu en pause
        /// </summary>
        public void PauseGame()
        {
            ChangeState(GameState.Paused);
        }

        /// <summary>
        /// Reprend le jeu là où il était (Hub ou niveau)
        /// </summary>
        public void ResumeGame()
        {
            GameState previous = states.Current;
            if (states.Resume())
            {
                OnStateChanged(previous);
            }
        }

        /// <summary>
        /// Définit le héros actuel
        /// </summary>
        public void SetCurrentHero(HeroDataSO hero)
        {
            if (hero == null)
            {
                Debug.LogError("[GameManager] Héros null!");
                return;
            }

            currentHero = hero;
            Debug.Log($"[GameManager] Héros sélectionné: {hero.heroName}");
        }

        /// <summary>
        /// Quitte le jeu
        /// </summary>
        public void QuitGame()
        {
            Debug.Log("[GameManager] Fermeture du jeu");

            #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
            #else
            Application.Quit();
            #endif
        }

        private void OnStateChanged(GameState previous)
        {
            Debug.Log($"[GameManager] Changement d'état: {previous} → {states.Current}");
            Time.timeScale = states.IsTimeFrozen ? 0f : 1f;
        }

        /// <summary>
        /// Charge une scène puis change d'état. L'état ne bouge pas si la scène
        /// n'est pas dans la liste de build.
        /// </summary>
        private bool LoadScene(string sceneName, GameState newState)
        {
            if (string.IsNullOrWhiteSpace(sceneName) || !Application.CanStreamedLevelBeLoaded(sceneName))
            {
                Debug.LogError($"[GameManager] Scène '{sceneName}' absente de la liste de build!");
                return false;
            }

            Debug.Log($"[GameManager] Chargement de la scène: {sceneName}");
            ChangeState(newState);
            SceneManager.LoadScene(sceneName);
            return true;
        }
    }
}
