using UnityEngine;

/// <summary>
/// Gère la logique du puzzle de placement avec fonction d’accrochage des pièces aux emplacements (snap).
/// Vérifie la victoire lorsque toutes les pièces sont bien placées.
/// </summary>
public class PuzzleManager : MonoBehaviour
{
    /// <summary>
    /// Instance singleton accessible globalement.
    /// </summary>
    public static PuzzleManager Instance;

    /// <summary>
    /// Structure représentant une pièce et son emplacement correspondant.
    /// </summary>
    [System.Serializable]
    public class PieceSlot
    {
        public RectTransform piece;
        public RectTransform slot;
    }

    /// <summary>
    /// Tableau des paires pièce-emplacement.
    /// </summary>
    public PieceSlot[] piecesSlots;

    /// <summary>
    /// Distance maximale pour que la pièce s’accroche (snap) à son emplacement.
    /// </summary>
    public float snapDistance = 1f;

    /// <summary>
    /// Initialisation du singleton.
    /// </summary>
    private void Awake()
    {
        Instance = this;
    }

    /// <summary>
    /// Vérifie si la pièce actuelle est proche de son emplacement et l’accroche si elle l’est.
    /// Puis lance la vérification de victoire.
    /// </summary>
    /// <param name="pieceScript">Composant Draggable de la pièce déplacée</param>
    public void CheckSnap(Draggable pieceScript)
    {
        foreach (var ps in piecesSlots)
        {
            if (ps.piece == pieceScript.transform)
            {
                float distance = Vector2.Distance(ps.piece.anchoredPosition, ps.slot.anchoredPosition);
                if (distance <= snapDistance)
                {
                    ps.piece.anchoredPosition = ps.slot.anchoredPosition;
                }
                break;
            }
        }

        CheckVictory();
    }

    /// <summary>
    /// Vérifie si toutes les pièces sont bien placées (dans la distance de snap).
    /// Si oui, récompense le joueur et désactive le puzzle.
    /// </summary>
    private void CheckVictory()
    {
        foreach (var ps in piecesSlots)
        {
            if (Vector2.Distance(ps.piece.anchoredPosition, ps.slot.anchoredPosition) > snapDistance)
                return;
        }
        Inventory.Instance.AjouterConnaissance(2);

        GameObject BlockChainPuzzle = GameObject.Find("BlockChainPuzzle");
        if (BlockChainPuzzle != null) BlockChainPuzzle.SetActive(false);

        GameObject CanvasMiniJeux = GameObject.Find("CanvasMiniJeux");
        if (CanvasMiniJeux != null) CanvasMiniJeux.SetActive(false);
    }
}
