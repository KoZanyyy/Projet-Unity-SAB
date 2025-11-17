using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Initialise un puzzle en activant aléatoirement un GameObject parmi une liste de puzzles.
/// Désactive tous les autres puzzles dans la liste.
/// </summary>
public class initPuzzle : MonoBehaviour
{
    /// <summary>
    /// Liste des GameObjects représentant les puzzles disponibles.
    /// </summary>
    public List<GameObject> puzzleList;

    /// <summary>
    /// Bouton de sortie qui sera activé lors de l'activation du puzzle.
    /// </summary>
    public GameObject quitButton;

    /// <summary>
    /// À chaque activation du GameObject, charge un puzzle aléatoire et active le bouton quitter.
    /// </summary>
    void OnEnable()
    {
        ChargerPuzzleAleatoire();
        quitButton.SetActive(true);
    }

    /// <summary>
    /// Désactive tous les puzzles, puis active un puzzle choisi aléatoirement dans la liste.
    /// </summary>
    void ChargerPuzzleAleatoire()
    {
        int randomIndex = Random.Range(0, puzzleList.Count);
        GameObject chosenPuzzle = puzzleList[randomIndex];

        foreach (var puzzle in puzzleList)
        {
            puzzle.SetActive(false);
        }

        chosenPuzzle.SetActive(true);
    }
}
