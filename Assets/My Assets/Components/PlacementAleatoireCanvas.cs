using UnityEngine;

/// <summary>
/// Place aléatoirement une série de pièces (RectTransform) à l'intérieur des limites d’un Canvas donné.
/// </summary>
public class PlacementAleatoireCanvas : MonoBehaviour
{
    /// <summary>
    /// Tableau des pièces à positionner aléatoirement.
    /// </summary>
    public RectTransform[] pieces;

    /// <summary>
    /// RectTransform du Canvas cible dans lequel les pièces seront placées.
    /// </summary>
    public RectTransform canvasRectTransform;

    /// <summary>
    /// Lors de l’activation du GameObject, positionne aléatoirement les pièces.
    /// </summary>
    void OnEnable()
    {
        PlacerPiecesAleatoirement();
    }

    /// <summary>
    /// Calcule et attribue une position aléatoire à chaque pièce, en respectant les limites du canvas.
    /// </summary>
    void PlacerPiecesAleatoirement()
    {
        if (canvasRectTransform == null)
        {
            Debug.LogError("RectTransform du Canvas non assigné !");
            return;
        }

        Rect canvasRect = canvasRectTransform.rect;

        foreach (RectTransform piece in pieces)
        {
            Vector2 pieceSize = piece.rect.size;

            float minX = -canvasRect.width / 2 + pieceSize.x / 2;
            float maxX = canvasRect.width / 2 - pieceSize.x / 2;
            float minY = -canvasRect.height / 2 + pieceSize.y / 2;
            float maxY = canvasRect.height / 2 - pieceSize.y / 2;

            float randomX = Random.Range(minX, maxX);
            float randomY = Random.Range(minY, maxY);

            piece.anchoredPosition = new Vector2(randomX, randomY);
        }
    }
}
