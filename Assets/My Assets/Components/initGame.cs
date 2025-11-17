using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Initialise le jeu en activant aléatoirement un GameObject parmi une liste donnée.
/// Désactive tous les autres GameObjects dans la liste.
/// </summary>
public class initGame : MonoBehaviour
{
    /// <summary>
    /// Liste des GameObjects représentant les mini-jeux ou scènes à activer.
    /// </summary>
    public List<GameObject> gameList;

    /// <summary>
    /// Appelé à chaque activation du GameObject, charge un mini-jeu aléatoire.
    /// </summary>
    void OnEnable()
    {
        ChargerJeuAleatoire();
    }

    /// <summary>
    /// Désactive tous les jeux dans la liste puis active un jeu choisi aléatoirement.
    /// </summary>
    void ChargerJeuAleatoire()
    {
        int randomIndex = Random.Range(0, gameList.Count);
        GameObject chosenGame = gameList[randomIndex];

        foreach (var game in gameList)
        {
            game.SetActive(false);
        }

        chosenGame.SetActive(true);
    }
}
