using UnityEngine;
using UnityEngine.UI;

public class UIJeu : MonoBehaviour
{
    public Text touches, temps, or, message;

    void Update()
    {
        Jeu jeu = Jeu.instance;
        or.text = "Or : " + Save.Or;
        touches.text = "Touchés : " + jeu.touches;
        temps.text = jeu.etat == Jeu.Etat.Partie ? Mathf.CeilToInt(jeu.reste).ToString() : "";
        message.text = "";
        if (jeu.etat == Jeu.Etat.Visee) message.text = "clique sur le village";
        if (jeu.etat == Jeu.Etat.Fin) message.text = jeu.touches + " touchés, clique pour rejouer";
    }
}
