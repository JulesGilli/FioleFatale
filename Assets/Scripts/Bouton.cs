using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// son + grossit un peu au survol
public class Bouton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    Button b;

    void Awake()
    {
        b = GetComponent<Button>();
    }

    void OnDisable()
    {
        transform.localScale = Vector3.one;
    }

    public void OnPointerEnter(PointerEventData e)
    {
        if (b.interactable) transform.localScale = Vector3.one * 1.06f;
    }

    public void OnPointerExit(PointerEventData e)
    {
        transform.localScale = Vector3.one;
    }

    public void OnPointerClick(PointerEventData e)
    {
        if (b.interactable) SFX.Play("clic");
    }
}
