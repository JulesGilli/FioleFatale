using UnityEngine;

public class Livre : MonoBehaviour
{
    void OnMouseDown()
    {
        if (Jeu.instance.etat != Jeu.Etat.Chaudron || Jeu.instance.livreOuvert) return;
        Jeu.instance.livreOuvert = true;
    }
}
