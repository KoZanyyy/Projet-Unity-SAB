using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Gère le mini-jeu de minage de hash où l'utilisateur doit trouver un fragment hexadécimal
/// spécifique dans un ensemble de hashs présentés.
/// Le jeu génère des hashes aléatoires à chaque tour et demande de trouver celui qui contient le fragment.
/// Offre un système de score, de feedback utilisateur et termine le jeu quand le score max est atteint.
/// </summary>
public class InitHashMining : MonoBehaviour
{
    [Header("Hash Boxes")]
    public List<Button> hashBoxes;

    [Header("Texts")]
    public List<TextMeshProUGUI> hashTexts;
    public TextMeshProUGUI instructionText;
    public TextMeshProUGUI feedbackText;

    [Header("Settings")]
    public int fragmentLength = 3;
    public string blockData = "Transaction1|Transaction2|Transaction3";
    public int hashDisplayLength = 16;
    public int maxScore = 5;

    [Header("Quit Button")]
    public Button quitButton;

    private string fragmentToFind;
    private int score = 0;
    private List<int> nonces = new List<int>();
    private List<bool> isCorrect = new List<bool>();

    /// <summary>
    /// Initialisation du jeu et liaison du bouton quitter.
    /// </summary>
    void Start()
    {
        InitializeGame();

        if (quitButton != null)
        {
            quitButton.onClick.AddListener(QuitGame);
        }
    }

    /// <summary>
    /// Réinitialise le jeu à chaque activation du GameObject.
    /// </summary>
    void OnEnable()
    {
        ResetGame();
    }

    /// <summary>
    /// Réinitialise toutes les variables du jeu et démarre un nouveau tour.
    /// </summary>
    void ResetGame()
    {
        score = 0;
        nonces.Clear();
        isCorrect.Clear();

        if (feedbackText != null)
        {
            feedbackText.text = "";
        }

        CancelInvoke();

        if (hashBoxes != null && hashBoxes.Count > 0)
        {
            SetupNewRound();
        }
    }

    /// <summary>
    /// Configuration initiale du jeu.
    /// </summary>
    void InitializeGame()
    {
        SetupNewRound();
    }

    /// <summary>
    /// Configure un nouveau tour avec un fragment et des hashs aléatoires.
    /// </summary>
    void SetupNewRound()
    {
        feedbackText.text = "";

        blockData = $"Transaction{Random.Range(1, 1000)}|Transaction{Random.Range(1, 1000)}|Transaction{Random.Range(1, 1000)}";

        fragmentToFind = GenerateRandomHexFragment(fragmentLength);

        instructionText.text = $"Trouve le hash qui contient : \"{fragmentToFind}\" ({score}/{maxScore})";

        nonces.Clear();
        isCorrect.Clear();

        List<HashData> tempHashData = new List<HashData>();

        int correctCount = 0;

        for (int i = 0; i < hashBoxes.Count; i++)
        {
            int nonce;
            string hash;
            bool correct;

            if (correctCount == 0 && (i == hashBoxes.Count - 1 || Random.value > 0.5f))
            {
                nonce = FindValidNonce(fragmentToFind);
                hash = ComputeHash(blockData + nonce);
                correct = true;
                correctCount++;
            }
            else
            {
                do
                {
                    nonce = Random.Range(0, 100000);
                    hash = ComputeHash(blockData + nonce);
                } while (hash.Contains(fragmentToFind));
                correct = false;
            }

            tempHashData.Add(new HashData(nonce, hash, correct));
        }

        ShuffleList(tempHashData);

        for (int i = 0; i < hashBoxes.Count; i++)
        {
            nonces.Add(tempHashData[i].nonce);
            isCorrect.Add(tempHashData[i].isCorrect);

            string displayHash = tempHashData[i].hash.Substring(0, Mathf.Min(hashDisplayLength, tempHashData[i].hash.Length));

            hashTexts[i].text = $"Nonce: {tempHashData[i].nonce}\n{displayHash}";

            int boxIndex = i;
            hashBoxes[i].onClick.RemoveAllListeners();
            hashBoxes[i].onClick.AddListener(() => OnBoxClicked(boxIndex));
        }
    }

    /// <summary>
    /// Génère un fragment hexadécimal aléatoire de la longueur donnée.
    /// </summary>
    /// <param name="length">Longueur du fragment</param>
    /// <returns>Fragment hexadécimal</returns>
    string GenerateRandomHexFragment(int length)
    {
        const string hexChars = "0123456789abcdef";
        StringBuilder fragment = new StringBuilder();

        for (int i = 0; i < length; i++)
        {
            fragment.Append(hexChars[Random.Range(0, hexChars.Length)]);
        }

        return fragment.ToString();
    }

    /// <summary>
    /// Mélange une liste générique selon l'algorithme de Fisher-Yates.
    /// </summary>
    /// <typeparam name="T">Type des éléments</typeparam>
    /// <param name="list">Liste à mélanger</param>
    void ShuffleList<T>(List<T> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int randomIndex = Random.Range(0, i + 1);
            T temp = list[i];
            list[i] = list[randomIndex];
            list[randomIndex] = temp;
        }
    }

    /// <summary>
    /// Trouve un nonce produisant un hash contenant le fragment dans les premiers caractères.
    /// </summary>
    /// <param name="fragment">Fragment recherché</param>
    /// <returns>Nonce valide</returns>
    int FindValidNonce(string fragment)
    {
        int nonce = Random.Range(0, 50000);
        int attempts = 0;

        do
        {
            string hash = ComputeHash(blockData + nonce);
            string truncatedHash = hash.Substring(0, Mathf.Min(hashDisplayLength, hash.Length));

            nonce++;
            attempts++;

            if (attempts > 200000)
            {
                nonce = Random.Range(50000, 100000);
                attempts = 0;
            }

            if (truncatedHash.Contains(fragment))
            {
                return nonce - 1;
            }

        } while (true);
    }

    /// <summary>
    /// Calcule le hash SHA-256 d'une chaîne de caractères.
    /// </summary>
    /// <param name="input">Chaîne d'entrée</param>
    /// <returns>Hash hexadécimal</returns>
    string ComputeHash(string input)
    {
        using (SHA256 sha256 = SHA256.Create())
        {
            byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
            StringBuilder builder = new StringBuilder();

            foreach (byte b in bytes)
            {
                builder.Append(b.ToString("x2"));
            }

            return builder.ToString();
        }
    }

    /// <summary>
    /// Appelé quand un bouton est cliqué, vérifie si le hash correspond au fragment attendu.
    /// Met à jour le score, affiche un feedback, et gère la progression du jeu.
    /// </summary>
    /// <param name="boxIndex">Index du bouton cliqué</param>
    void OnBoxClicked(int boxIndex)
    {
        if (isCorrect[boxIndex])
        {
            score++;
            feedbackText.text = $"✅ FRAGMENT TROUVÉ ! Nonce : {nonces[boxIndex]} ({score}/{maxScore})";
            feedbackText.color = Color.green;

            if (score >= maxScore)
            {
                feedbackText.text = $"🎉 BRAVO ! Tu as trouvé {maxScore} fragments ! Jeu terminé !";
                Invoke(nameof(QuitGame), 3f);
            }
            else
            {
                Invoke(nameof(SetupNewRound), 2.5f);
            }
        }
        else
        {
            score = Mathf.Max(0, score - 1);

            feedbackText.text = $"❌ Mauvais hash ! Ce hash ne contient pas le fragment. ({score}/{maxScore})";
            feedbackText.color = Color.red;

            instructionText.text = $"Trouve le hash qui contient : \"{fragmentToFind}\" ({score}/{maxScore})";

            Invoke(nameof(ClearFeedback), 1.5f);
        }
    }

    /// <summary>
    /// Efface le message de feedback.
    /// </summary>
    void ClearFeedback()
    {
        feedbackText.text = "";
    }

    /// <summary>
    /// Termine le mini-jeu et met à jour la connaissance dans l'inventaire.
    /// Désactive les objets UI liés au mini-jeu.
    /// </summary>
    void QuitGame()
    {
        Inventory.Instance.AjouterConnaissance(2);

        GameObject BlockChainPuzzle = GameObject.Find("BlockChainPuzzle");
        if (BlockChainPuzzle != null)
        {
            BlockChainPuzzle.SetActive(false);
        }

        GameObject CanvasMiniJeux = GameObject.Find("CanvasMiniJeux");
        if (CanvasMiniJeux != null)
        {
            CanvasMiniJeux.SetActive(false);
        }
    }

    /// <summary>
    /// Classe interne stockant les données d'un hash associé à un nonce et son statut correct ou non.
    /// </summary>
    private class HashData
    {
        public int nonce;
        public string hash;
        public bool isCorrect;

        public HashData(int nonce, string hash, bool isCorrect)
        {
            this.nonce = nonce;
            this.hash = hash;
            this.isCorrect = isCorrect;
        }
    }
}
