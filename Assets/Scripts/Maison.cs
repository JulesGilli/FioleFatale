using UnityEngine;

public class Maison : MonoBehaviour
{
    public float vieMax = 10;
    public GameObject debout, ruine;
    public GameObject[] gravats;

    [HideInInspector] public bool cassee;

    float vie;
    float tremble;

    public void Reparer()
    {
        vie = vieMax;
        cassee = false;
        tremble = 0;
        debout.transform.localRotation = Quaternion.identity;
        debout.SetActive(true);
        ruine.SetActive(false);
    }

    public void Frapper(float degats, Vector3 depuis)
    {
        if (cassee) return;
        vie -= degats;
        tremble = 1;
        if (vie <= 0) Casser(depuis);
    }

    void Casser(Vector3 depuis)
    {
        cassee = true;
        Debug.Log("casse " + name);
        debout.SetActive(false);
        ruine.SetActive(true);
        Jeu.instance.cassees++;
        Jeu.instance.foule.Sortir(transform.position);
        SFX.Play("boum");

        Vector3 dir = (transform.position - depuis).normalized * 3;
        foreach (GameObject prefab in gravats)
        {
            Vector3 r = Random.insideUnitSphere;
            GameObject g = Instantiate(prefab, transform.position + new Vector3(r.x, 2 + r.y, r.z), Random.rotation);
            Rigidbody rb = g.GetComponent<Rigidbody>();
            rb.linearVelocity = dir + new Vector3(r.x * 4, Random.Range(3f, 6f), r.z * 4);
            rb.angularVelocity = Random.insideUnitSphere * 8;
            Destroy(g, 4);
        }
    }

    void Update()
    {
        if (cassee || tremble <= 0) return;
        tremble -= Time.deltaTime * 3;
        float a = Mathf.Max(0, tremble) * 3;
        debout.transform.localRotation = Quaternion.Euler(Mathf.Sin(Time.time * 40) * a, 0, Mathf.Cos(Time.time * 35) * a);
    }
}
