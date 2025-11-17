using UnityEngine;
using TMPro;
using System.Collections;

/// <summary>
/// Gère l'affichage temporaire des notifications textuelles à l'écran.
/// Affiche un message pour une durée définie puis le cache automatiquement.
/// </summary>
public class HUDNotification : MonoBehaviour
{
    /// <summary>
    /// Composant TextMeshPro affichant la notification.
    /// </summary>
    public TMP_Text textNotif;

    /// <summary>
    /// Durée d'affichage en secondes avant que la notification soit cachée.
    /// </summary>
    public float displayTime = 2f;

    /// <summary>
    /// Affiche un message puis lance la coroutine pour masquer la notification après un délai.
    /// </summary>
    /// <param name="message">Message à afficher</param>
    public void ShowNotification(string message)
    {
        textNotif.text = message;
        textNotif.gameObject.SetActive(true);

        StopAllCoroutines();
        StartCoroutine(HideAfterDelay());
    }

    /// <summary>
    /// Cache la notification après un délai d'attente.
    /// </summary>
    private IEnumerator HideAfterDelay()
    {
        yield return new WaitForSeconds(displayTime);
        textNotif.gameObject.SetActive(false);
    }
}
