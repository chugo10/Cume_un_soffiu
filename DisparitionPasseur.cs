
using UnityEngine;
using System.Collections;

public class DisparitionPasseur : MonoBehaviour
{
    public float dureeDisparition = 3f;

    public GestionSaisons gestionSaisons;

    private Renderer[] rendus;

    private void Awake()
    {
        rendus = GetComponentsInChildren<Renderer>();
    }

    public void FaireDisparaitre()
    {
        StartCoroutine(EffacerSilhouette());
    }

    private IEnumerator EffacerSilhouette()
    {
        float temps = 0f;

        Material[] materiaux = new Material[rendus.Length];

        for (int i = 0; i < rendus.Length; i++)
        {
            materiaux[i] = rendus[i].material;
            materiaux[i].SetFloat("_Surface", 1);
            materiaux[i].SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            materiaux[i].SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            materiaux[i].SetInt("_ZWrite", 0);
            materiaux[i].renderQueue = 3000;
        }

        while (temps < dureeDisparition)
        {
            temps += Time.deltaTime;
            float opacite = 1f - (temps / dureeDisparition);

            foreach (Material mat in materiaux)
            {
                Color couleur = mat.color;
                couleur.a = opacite;
                mat.color = couleur;
            }

            yield return null;
        }

        if (gestionSaisons != null)
        {
            gestionSaisons.PasserAEte();
        }

        gameObject.SetActive(false);
    }
}
