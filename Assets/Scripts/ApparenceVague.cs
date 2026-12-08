using UnityEngine;
using System.Collections.Generic;

public class ApparenceVague : MonoBehaviour
{
    [Header("Materiaux")]
    public Material eauPrincipale;
    public Material eauClaire;
    public Material ecume;

    [Header("Apparence")]
    public int nombreEcumes = 24;
    public float amplitude = 0.06f;
    public float vitesseAnimation = 4f;

    List<Transform> bulles = new List<Transform>();
    List<Vector3> positionsInitiales = new List<Vector3>();

    void Start()
    {
        GetComponent<Renderer>().enabled = false;

        CreerForme(
            "CorpsVague",
            new Vector3(0f, -0.1f, 0f),
            new Vector3(1f, 0.8f, 1f),
            eauPrincipale
        );

        CreerForme(
            "CreteVague",
            new Vector3(0f, 0.2f, -0.1f),
            new Vector3(1f, 0.6f, 0.7f),
            eauClaire
        );

        for (int i = 0; i < nombreEcumes; i++)
        {
            float x = Mathf.Lerp(
                -0.47f,
                0.47f,
                (float)i / (nombreEcumes - 1)
            );

            Vector3 position = new Vector3(
                x,
                0.4f,
                -0.1f
            );

            Transform bulle = CreerForme(
                "Ecume",
                position,
                new Vector3(0.06f, 0.25f, 0.5f),
                ecume
            );

            bulles.Add(bulle);
            positionsInitiales.Add(position);
        }
    }

    Transform CreerForme(
        string nom,
        Vector3 position,
        Vector3 taille,
        Material materiau
    )
    {
        GameObject forme =
            GameObject.CreatePrimitive(PrimitiveType.Sphere);

        forme.name = nom;

        forme.transform.SetParent(transform, false);
        forme.transform.localPosition = position;
        forme.transform.localScale = taille;

        forme.GetComponent<Renderer>().material = materiau;
        Destroy(forme.GetComponent<Collider>());

        return forme.transform;
    }

    void Update()
    {
        for (int i = 0; i < bulles.Count; i++)
        {
            float mouvement = Mathf.Sin(
                Time.time * vitesseAnimation + i * 0.5f
            ) * amplitude;

            bulles[i].localPosition =
                positionsInitiales[i]
                + Vector3.up * mouvement;
        }
    }
}