using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class ObjetDecor : MonoBehaviour
{
    public float rayon = .5f;
    public bool bloque; // les habitants passent pas a travers

    Rigidbody rb;
    Vector3 posDepart;
    Quaternion rotDepart;
    bool tombe;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        posDepart = transform.position;
        rotDepart = transform.rotation;
    }

    public void Remettre()
    {
        tombe = false;
        rb.isKinematic = true;
        transform.position = posDepart;
        transform.rotation = rotDepart;
    }

    public bool Pousser(Vector3 p, float distance)
    {
        if (tombe) return false;
        Vector3 d = posDepart - p;
        if (d.magnitude > distance + rayon) return false;

        tombe = true;
        rb.isKinematic = false;
        rb.linearVelocity = d.normalized * Random.Range(4f, 7f) + Vector3.up * Random.Range(6f, 10f);
        rb.angularVelocity = Random.insideUnitSphere * 7;
        FX.Eclats(transform.position + Vector3.up * .5f, new Color(.55f, .36f, .22f), 6, 4);
        return true;
    }

    public Vector3 Evite(Vector3 p, float r)
    {
        if (!bloque || tombe) return p;
        Vector3 d = p - posDepart;
        if (d.magnitude < rayon + r) return posDepart + d.normalized * (rayon + r);
        return p;
    }
}
