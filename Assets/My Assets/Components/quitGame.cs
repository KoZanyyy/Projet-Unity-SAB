using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Permet de désactiver ou basculer l'état actif d'une liste de GameObjects.
/// </summary>
public class quitGame : MonoBehaviour
{
    /// <summary>
    /// Liste des GameObjects à contrôler (activer/désactiver).
    /// </summary>
    public List<GameObject> targets = new();

    /// <summary>
    /// Désactive tous les GameObjects de la liste.
    /// </summary>
    public void DeactivateAll()
    {
        foreach (var go in targets)
            if (go) go.SetActive(false);
    }

    /// <summary>
    /// Bascule l'état actif (active/inactive) de tous les GameObjects de la liste.
    /// </summary>
    public void ToggleAll()
    {
        foreach (var go in targets)
            if (go) go.SetActive(!go.activeSelf);
    }
}
