using UnityEngine;
using UnityEngine.Networking;
using System.Collections;

/// <summary>
/// Singleton gérant la connaissance du joueur.
/// Permet d'ajouter, retirer, fixer la connaissance et de synchroniser avec un serveur local via une API REST.
/// </summary>
public class Inventory : MonoBehaviour
{
    /// <summary>
    /// Instance singleton accessible globalement.
    /// </summary>
    public static Inventory Instance;

    /// <summary>
    /// Valeur actuelle de la connaissance.
    /// </summary>
    public int connaissance = 0;

    /// <summary>
    /// Initialisation du singleton et chargement de la connaissance depuis le serveur.
    /// </summary>
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            StartCoroutine(ChargerConnaissance());
        }
        else
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// Ajoute une valeur à la connaissance et sauvegarde sur serveur.
    /// </summary>
    /// <param name="valeur">Valeur à ajouter</param>
    public void AjouterConnaissance(int valeur)
    {
        connaissance += valeur;
        StartCoroutine(SauvegarderConnaissance());
    }

    /// <summary>
    /// Retire une valeur à la connaissance, sans descendre en dessous de zéro, puis sauvegarde.
    /// </summary>
    /// <param name="valeur">Valeur à retirer</param>
    public void EnleverConnaissance(int valeur)
    {
        connaissance = Mathf.Max(0, connaissance - valeur);
        StartCoroutine(SauvegarderConnaissance());
    }

    /// <summary>
    /// Définit la connaissance à une valeur spécifique et sauvegarde.
    /// </summary>
    /// <param name="valeur">Nouvelle valeur</param>
    public void SetConnaissance(int valeur)
    {
        connaissance = valeur;
        StartCoroutine(SauvegarderConnaissance());
    }

    /// <summary>
    /// Coroutine pour sauvegarder la connaissance sur le serveur via POST JSON.
    /// </summary>
    IEnumerator SauvegarderConnaissance()
    {
        string url = "http://localhost:3000/connaissance";
        string json = JsonUtility.ToJson(new ConnaissanceData { connaissance = this.connaissance });

        using (UnityWebRequest request = UnityWebRequest.Put(url, json))
        {
            request.method = UnityWebRequest.kHttpVerbPOST;
            request.SetRequestHeader("Content-Type", "application/json");

            yield return request.SendWebRequest();

            // Gestion d’erreur possible omise pour la version épurée
        }
    }

    /// <summary>
    /// Coroutine pour charger la connaissance depuis le serveur via GET JSON.
    /// </summary>
    IEnumerator ChargerConnaissance()
    {
        string url = "http://localhost:3000/connaissance";

        using (UnityWebRequest request = UnityWebRequest.Get(url))
        {
            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
            {
                ConnaissanceData data = JsonUtility.FromJson<ConnaissanceData>(request.downloadHandler.text);
                connaissance = data.connaissance;
            }
        }
    }

    /// <summary>
    /// Structure des données JSON pour (dé)serialisation.
    /// </summary>
    [System.Serializable]
    public class ConnaissanceData
    {
        public int connaissance;
    }
}
