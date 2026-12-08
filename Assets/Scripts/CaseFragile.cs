
using UnityEngine;
using System.Collections;

public class CaseFragile : MonoBehaviour
{
    public Material materiauFragile;

    public float delaiDisparition = 2f;

    public void Fragiliser()
    {
        StartCoroutine(Disparaitre());
    }

    IEnumerator Disparaitre()
    {
        GetComponent<Renderer>().material = materiauFragile;

        yield return new WaitForSeconds(delaiDisparition);

        Destroy(gameObject);
    }
}
