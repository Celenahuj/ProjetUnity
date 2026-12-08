using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class GenerateurPlateau : MonoBehaviour
{
    [Header("Dimensions du plateau")]
    public int lignes = 6;
    public int colonnes = 6;
    public float tailleCase = 2.85f;
    public float espacement = 3f;
    public float epaisseurCase = 0.4f;

    [Header("Materiaux")]
    public Material materiauNormal;
    public Material materiauFragile;

    [Header("Disparition des cases")]
    public float intervalleDisparition = 3f;
    public float delaiDisparition = 2f;
    public int minimumCases = 10;

    List<CaseFragile> cases = new List<CaseFragile>();

    float tempsEcoule = 0f;

    void Start()
    {
        GenererPlateau();
        StartCoroutine(FragiliserCases());
    }

    void Update()
    {
        tempsEcoule += Time.deltaTime;

        if (tempsEcoule >= 40f)
        {
            intervalleDisparition = 2f;
        }
        else if (tempsEcoule >= 20f)
        {
            intervalleDisparition = 2.5f;
        }
    }

    void GenererPlateau()
    {
        float decalageX = (colonnes - 1) * espacement / 2f;
        float decalageZ = (lignes - 1) * espacement / 2f;

        for (int ligne = 0; ligne < lignes; ligne++)
        {
            for (int colonne = 0; colonne < colonnes; colonne++)
            {
                GameObject casePlateau =
                    GameObject.CreatePrimitive(PrimitiveType.Cube);

                casePlateau.name = $"Case_{ligne}_{colonne}";

                casePlateau.transform.SetParent(transform, false);

                casePlateau.transform.localPosition = new Vector3(
                    colonne * espacement - decalageX,
                    0.1f - epaisseurCase / 2f,
                    ligne * espacement - decalageZ
                );

                casePlateau.transform.localScale = new Vector3(
                    tailleCase,
                    epaisseurCase,
                    tailleCase
                );

                casePlateau.GetComponent<Renderer>().material =
                    materiauNormal;

                CaseFragile caseFragile =
                    casePlateau.AddComponent<CaseFragile>();

                caseFragile.materiauFragile = materiauFragile;
                caseFragile.delaiDisparition = delaiDisparition;

                cases.Add(caseFragile);
            }
        }
    }

    IEnumerator FragiliserCases()
    {
        while (cases.Count > minimumCases)
        {
            yield return new WaitForSeconds(intervalleDisparition);

            int index = Random.Range(0, cases.Count);

            CaseFragile caseChoisie = cases[index];

            cases.RemoveAt(index);

            caseChoisie.Fragiliser();
        }
    }
}