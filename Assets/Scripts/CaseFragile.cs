using UnityEngine;
using System.Collections;

public class CaseFragile : MonoBehaviour
{
    public Material materiauFragile;
    public float delaiDisparition = 2f;

    [Header("Animation")]
    public float intensiteTremblement = 0.06f;
    public float dureeChute = 0.8f;

    public void Fragiliser()
    {
        StartCoroutine(Disparaitre());
    }

    IEnumerator Disparaitre()
    {
        Renderer rendu = GetComponent<Renderer>();

        Color couleurInitiale = rendu.material.color;
        Color couleurFragile = materiauFragile.color;

        Vector3 positionInitiale = transform.localPosition;
        Vector3 tailleInitiale = transform.localScale;

        float temps = 0f;

        // Changement de couleur et tremblement
        while (temps < delaiDisparition)
        {
            temps += Time.deltaTime;

            float progression = Mathf.Clamp01(
                temps / delaiDisparition
            );

            rendu.material.color = Color.Lerp(
                couleurInitiale,
                couleurFragile,
                progression
            );

            float tremblement = Mathf.Sin(temps * 40f)
                * intensiteTremblement * progression;

            transform.localPosition = positionInitiale
                + new Vector3(tremblement, 0f, 0f);

            yield return null;
        }

        transform.localPosition = positionInitiale;

        // Le joueur ne peut plus rester sur la case
        GetComponent<Collider>().enabled = false;

        temps = 0f;

        // Animation de chute
        while (temps < dureeChute)
        {
            temps += Time.deltaTime;

            float progression = Mathf.Clamp01(
                temps / dureeChute
            );

            transform.position += Vector3.down
                * 5f * progression * Time.deltaTime;

            transform.Rotate(
                80f * Time.deltaTime,
                0f,
                40f * Time.deltaTime
            );

            transform.localScale = Vector3.Lerp(
                tailleInitiale,
                Vector3.zero,
                progression
            );

            yield return null;
        }

        Destroy(gameObject);
    }
}