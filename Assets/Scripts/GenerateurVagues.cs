
using UnityEngine;
using System.Collections;

public class GenerateurVagues : MonoBehaviour
{
    public GameObject prefabVague;

    public float intervalle = 4f;
    public float vitesseVague = 5f;

    float tempsEcoule = 0f;

    void Start()
    {
        StartCoroutine(CreerVagues());
    }

    void Update()
    {
        tempsEcoule += Time.deltaTime;

        if (tempsEcoule >= 40f)
        {
            intervalle = 2f;
            vitesseVague = 7f;
        }
        else if (tempsEcoule >= 20f)
        {
            intervalle = 3f;
            vitesseVague = 6f;
        }
    }

    IEnumerator CreerVagues()
    {
        while (true)
        {
            yield return new WaitForSeconds(intervalle);

            CreerVague();
        }
    }

    void CreerVague()
    {
        int direction = Random.Range(0, 4);

        Vector3 position = Vector3.zero;
        float rotation = 0f;

        switch (direction)
        {
            case 0:
                position = new Vector3(0f, 0.4f, -11f);
                rotation = 0f;
                break;

            case 1:
                position = new Vector3(-11f, 0.4f, 0f);
                rotation = 90f;
                break;

            case 2:
                position = new Vector3(0f, 0.4f, 11f);
                rotation = 180f;
                break;

            case 3:
                position = new Vector3(11f, 0.4f, 0f);
                rotation = 270f;
                break;
        }

        GameObject nouvelleVague = Instantiate(
            prefabVague,
            position,
            Quaternion.Euler(0f, rotation, 0f)
        );

        nouvelleVague.GetComponent<Vague>().vitesse =
            vitesseVague;
    }
}
