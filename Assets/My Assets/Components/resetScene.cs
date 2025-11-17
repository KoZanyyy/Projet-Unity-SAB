using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Permet de réinitialiser la scène courante et la connaissance du joueur.
/// </summary>
public class resetScene : MonoBehaviour
{
    /// <summary>
    /// Réinitialise la connaissance du joueur puis recharge la scène active.
    /// </summary>
    public void ResetScene()
    {
        Inventory.Instance.SetConnaissance(0);
        var active = SceneManager.GetActiveScene();
        SceneManager.LoadScene(active.name);
    }

    // Méthode Update vide pouvant être supprimée si inutilisée.
    private void Update() {}
}
