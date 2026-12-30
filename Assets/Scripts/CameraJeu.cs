using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class CameraJeu : MonoBehaviour
{
    public Transform vueTitre, vueChaudron, vueVillage, vueFin;
    public float vitesse = 4;
    public Volume volume;

    Transform vue;
    Vector3 suivi;
    float zoom, secousse;
    DepthOfField flou;

    void Awake()
    {
        volume.profile.TryGet(out flou);
    }

    public void Aller(Transform v)
    {
        vue = v;
        zoom = 0;
        suivi = Vector3.zero;
    }

    public void AllerDirect()
    {
        transform.position = vue.position;
        transform.rotation = vue.rotation;
    }

    public bool Arrivee()
    {
        return Vector3.Distance(transform.position, vue.position) < .7f;
    }

    public void Suivre(Vector3 p, float z)
    {
        suivi = p;
        zoom = z;
    }

    public void Secouer(float force)
    {
        secousse = Mathf.Max(secousse, force);
    }

    void LateUpdate()
    {
        vueTitre.RotateAround(Vector3.zero, Vector3.up, Mathf.Cos(Time.time * .15f) * 1.5f * Time.deltaTime);
        if (vue == vueFin) vueFin.RotateAround(Vector3.zero, Vector3.up, 4 * Time.deltaTime);

        Vector3 pos = vue.position;
        float v = vitesse;
        if (vue == vueVillage)
        {
            if (Jeu.instance.etat == Jeu.Etat.Partie) Suivre(Jeu.instance.potion.transform.position, 1);
            pos = vue.position + vue.forward * zoom * 5.4f + suivi * .3f;
            if (zoom > 0) v = 2.5f;
        }
        secousse = Mathf.Max(0, secousse - Time.deltaTime * 2);

        transform.position = Vector3.Lerp(transform.position, pos, v * Time.deltaTime);
        transform.rotation = Quaternion.Slerp(transform.rotation, vue.rotation, v * Time.deltaTime);
        transform.position += Random.insideUnitSphere * secousse * secousse * .5f;

        // net sur ce qu'il y a au milieu de l'ecran
        Plane sol = new Plane(Vector3.up, vue == vueChaudron ? Vector3.up * .5f : Vector3.zero);
        if (sol.Raycast(new Ray(transform.position, transform.forward), out float d)) flou.focusDistance.value = d;
    }
}
