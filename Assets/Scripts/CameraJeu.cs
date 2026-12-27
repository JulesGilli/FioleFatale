using UnityEngine;

public class CameraJeu : MonoBehaviour
{
    public Transform vueTitre, vueChaudron, vueVillage;
    public float vitesse = 4;

    Transform vue;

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

        transform.position = Vector3.Lerp(transform.position, vue.position, vitesse * Time.deltaTime);
        transform.rotation = Quaternion.Slerp(transform.rotation, vue.rotation, vitesse * Time.deltaTime);
    }
}
