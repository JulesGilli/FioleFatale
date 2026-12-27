using UnityEngine;

// pour les etiquettes au dessus des objets 3d
public class SuitObjet : MonoBehaviour
{
    public Transform cible;
    public Vector3 decalage;

    void LateUpdate()
    {
        RectTransform rect = GetComponent<RectTransform>();
        Vector2 v = Camera.main.WorldToViewportPoint(cible.position + decalage);
        rect.anchorMin = v;
        rect.anchorMax = v;
        rect.anchoredPosition = Vector2.zero;
    }
}
