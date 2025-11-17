using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// Permet de rendre un élément UI déplaçable via le drag & drop.
/// Implémente les interfaces pour détecter le drag et la fin du drag.
/// </summary>
public class Draggable : MonoBehaviour, IDragHandler, IEndDragHandler
{
    private RectTransform rectTransform;
    private Canvas canvas;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();
    }

    /// <summary>
    /// Lors du déplacement, met à jour la position ancrée en fonction du delta de la souris/touch.
    /// </summary>
    /// <param name="eventData">Les données de l'événement de pointer.</param>
    public void OnDrag(PointerEventData eventData)
    {
        rectTransform.anchoredPosition += eventData.delta / canvas.scaleFactor;
    }

    /// <summary>
    /// À la fin du déplacement, notifie le PuzzleManager pour vérifier un éventuel snap.
    /// </summary>
    /// <param name="eventData">Les données de l'événement de pointer.</param>
    public void OnEndDrag(PointerEventData eventData)
    {
        PuzzleManager.Instance.CheckSnap(this);
    }
}
