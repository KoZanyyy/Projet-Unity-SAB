using UnityEngine;

/// <summary>
/// Composant attaché à un objet de jeu permettant d'ajouter une valeur de connaissance
/// au joueur lorsqu'il entre en collision avec cet objet.
/// </summary>
public class ObjetConnaissance : MonoBehaviour
{
    /// <summary>
    /// Valeur de connaissance attribuée à l'objet lorsqu'elle est collectée.
    /// </summary>
    public int valeurConnaissance = 1;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Inventory.Instance.AjouterConnaissance(valeurConnaissance);
        }
    }
}
