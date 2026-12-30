using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class CameraJeu : MonoBehaviour
{
    public Transform vueTitre, vueChaudron, vueVillage, vueFin;
    public float vitesse = 4;
    public Volume volume;

    Transform vue;
    DepthOfField flou;

    void Awake()
    {
        volume.profile.TryGet(out flou);
    }

    public void Aller(Transform v)
    {
        vue = v;
    }

    public void AllerDirect()
    {
        transform.position = vue.position;
        transform.rotation = vue.rotation;
    }

    void LateUpdate()
    {
        vueTitre.RotateAround(Vector3.zero, Vector3.up, Mathf.Cos(Time.time * .15f) * 1.5f * Time.deltaTime);
        if (vue == vueFin) vueFin.RotateAround(Vector3.zero, Vector3.up, 4 * Time.deltaTime);

        transform.position = Vector3.Lerp(transform.position, vue.position, vitesse * Time.deltaTime);
        transform.rotation = Quaternion.Slerp(transform.rotation, vue.rotation, vitesse * Time.deltaTime);

        // net sur ce qu'il y a au milieu de l'ecran
        Plane sol = new Plane(Vector3.up, vue == vueChaudron ? Vector3.up * .5f : Vector3.zero);
        if (sol.Raycast(new Ray(transform.position, transform.forward), out float d)) flou.focusDistance.value = d;
    }
}
