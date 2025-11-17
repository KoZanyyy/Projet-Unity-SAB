using UnityEngine;
using TMPro;

/// <summary>
/// Affiche le score de connaissance du joueur dans l'interface utilisateur.
/// Met à jour dynamiquement le texte affiché avec la valeur courante et applique une police personnalisée.
/// </summary>
public class HUDConnaissance : MonoBehaviour
{
    /// <summary>
    /// Composant textuel TMP affichant la connaissance.
    /// </summary>
    public TMP_Text textConnaissance;

    /// <summary>
    /// Police personnalisée appliquée au texte de la connaissance.
    /// </summary>
    public TMP_FontAsset customFont;

    /// <summary>
    /// Initialisation : applique la police personnalisée si définie.
    /// </summary>
    void Start()
    {
        if (textConnaissance != null && customFont != null)
        {
            textConnaissance.font = customFont;
        }
    }

    /// <summary>
    /// Mise à jour à chaque frame : actualise l'affichage de la connaissance.
    /// </summary>
    void Update()
    {
        if (Inventory.Instance != null && textConnaissance != null)
        {
            textConnaissance.text = Inventory.Instance.connaissance + "📚";
        }
    }
}
