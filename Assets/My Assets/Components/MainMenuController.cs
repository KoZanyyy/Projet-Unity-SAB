using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Contrôle le menu principal, notamment l’affichage des règles et le lancement du jeu.
/// </summary>
public class MainMenuController : MonoBehaviour
{
    /// <summary>
    /// Panneau affichant les règles, assigné dans l’inspecteur Unity.
    /// </summary>
    public GameObject panelRegles;

    /// <summary>
    /// Initialisation : masque le panneau des règles au démarrage.
    /// </summary>
    void Start()
    {
        if (panelRegles != null)
            panelRegles.SetActive(false);
    }

    /// <summary>
    /// Chargé lors du clic sur le bouton "Lancer", charge la scène principale du jeu.
    /// </summary>
    public void LancerPartie()
    {
        SceneManager.LoadScene("MainScene"); // Adapter le nom de scène exact ici
    }

    /// <summary>
    /// Affiche ou masque le panneau des règles lorsqu’on clique sur un bouton dédié.
    /// </summary>
    public void ToggleRegles()
    {
        if (panelRegles != null)
        {
            panelRegles.SetActive(!panelRegles.activeSelf);
        }
    }
}
