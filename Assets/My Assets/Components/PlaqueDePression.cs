using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Gère un mécanisme de plaque de pression qui contrôle l’état actif de plusieurs objets
/// en fonction du niveau de connaissance du joueur.
/// </summary>
public class PlaqueDePression : MonoBehaviour
{
    /// <summary>
    /// Liste des objets à activer ou désactiver lors de l’activation de la plaque.
    /// </summary>
    public List<GameObject> objetsAControler;

    /// <summary>
    /// Quantité de connaissance requise pour activer la plaque.
    /// </summary>
    public int connaissanceRequise;

    /// <summary>
    /// Méthode appelée lorsqu’un objet entre en collision avec la plaque.
    /// Active/désactive les objets si la connaissance est suffisante,
    /// sinon affiche une notification d’erreur.
    /// </summary>
    /// <param name="other">Collider entrant</param>
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (Inventory.Instance.connaissance >= connaissanceRequise)
            {
                Inventory.Instance.EnleverConnaissance(connaissanceRequise);
                foreach (GameObject obj in objetsAControler)
                {
                    if (obj != null)
                    {
                        obj.SetActive(!obj.activeSelf);
                    }
                }
            }
            else
            {
                FindObjectOfType<HUDNotification>().ShowNotification($"Il te manque {connaissanceRequise - Inventory.Instance.connaissance} de connaissance");
            }
        }
    }
}
