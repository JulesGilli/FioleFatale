using UnityEngine;
using UnityEngine.EventSystems;

public class Livre : MonoBehaviour
{
    void OnMouseDown()
    {
        if (EventSystem.current.IsPointerOverGameObject()) return; // bouton devant
        if (Jeu.instance.etat != Jeu.Etat.Chaudron || Jeu.instance.livreOuvert) return;
        Jeu.instance.livreOuvert = true;
        SFX.Play("page");
    }
}
