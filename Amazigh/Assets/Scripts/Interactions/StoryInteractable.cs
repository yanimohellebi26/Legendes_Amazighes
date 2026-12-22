using UnityEngine;
using LegendesAmazighes.Core;
using LegendesAmazighes.Managers;

namespace LegendesAmazighes.Interactions
{
    /// <summary>
    /// Objet interactif pour sélectionner une histoire dans le Hub
    /// </summary>
    public class StoryInteractable : MonoBehaviour
    {
        [Header("Configuration")]
        [Tooltip("Données de l'histoire associée à cet objet")]
        public StoryData storyData;
        
        [Header("Feedback Visuel")]
        [Tooltip("Couleur de surbrillance quand le joueur est proche")]
        public Color highlightColor = Color.yellow;
        
        private Color originalColor;
        private Renderer objectRenderer;
        
        private bool isPlayerNearby = false;
        
        private void Start()
        {
            // Récupérer le renderer pour le feedback visuel
            objectRenderer = GetComponent<Renderer>();
            if (objectRenderer != null)
            {
                originalColor = objectRenderer.material.color;
            }
            
            // Vérifier que les données sont assignées
            if (storyData == null)
            {
                Debug.LogWarning($"StoryData manquant sur {gameObject.name}");
            }
        }
        
        private void Update()
        {
            // Si le joueur est proche et appuie sur E
            if (isPlayerNearby && Input.GetKeyDown(KeyCode.E))
            {
                Interact();
            }
        }
        
        /// <summary>
        /// Appelé quand le joueur interagit avec l'objet
        /// </summary>
        public void Interact()
        {
            if (storyData == null)
            {
                Debug.LogWarning("Pas de StoryData assigné!");
                return;
            }
            
            if (GameManager.Instance == null)
            {
                Debug.LogError("Aucun GameManager dans la scène!");
                return;
            }

            // Le GameManager vérifie l'histoire puis charge sa scène
            switch (GameManager.Instance.SelectStory(storyData))
            {
                case StoryLaunchResult.Ready:
                    Debug.Log($"Lancement de l'histoire: {storyData.storyName}");
                    break;

                case StoryLaunchResult.Locked:
                    // Ici vous pouvez afficher un message UI
                    Debug.Log($"Histoire '{storyData.storyName}' encore verrouillée.");
                    break;

                case StoryLaunchResult.MissingScene:
                    Debug.LogWarning($"Histoire '{storyData.storyName}' sans scène jouable.");
                    break;
            }
        }
        
        /// <summary>
        /// Détecte quand le joueur entre dans la zone
        /// </summary>
        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                isPlayerNearby = true;
                Highlight(true);
                // Ici vous pouvez afficher un prompt UI "Appuyez sur E pour interagir"
            }
        }
        
        /// <summary>
        /// Détecte quand le joueur sort de la zone
        /// </summary>
        private void OnTriggerExit(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                isPlayerNearby = false;
                Highlight(false);
                // Cacher le prompt UI
            }
        }
        
        /// <summary>
        /// Active/Désactive la surbrillance de l'objet
        /// </summary>
        private void Highlight(bool highlight)
        {
            if (objectRenderer == null)
                return;
            
            objectRenderer.material.color = highlight ? highlightColor : originalColor;
        }
    }
}
