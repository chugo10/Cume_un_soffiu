
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class TransitionVegetation : MonoBehaviour
{
    public GameObject chataigniersPrintemps;
    public GameObject chataigniersDistants;

    public Material feuillePrintemps;
    public Material feuilleAutomne;

    public float dureeApparition = 5f;
    public int nombreGroupes = 20;

    public float dureeColorationAutomne = 5f;

    private List<Material> materiauxTemporaires =
        new List<Material>();

    private Coroutine transition;
    private Coroutine transitionAutomne;

    private Material materiauAutomneTemporaire;
    private Material materiauHiverDistant;

    private void Start()
    {
        MasquerFeuillageDistant();
    }

    private void MasquerFeuillageDistant()
    {
        if (chataigniersDistants == null ||
            feuillePrintemps == null)
            return;

        materiauHiverDistant =
            new Material(feuillePrintemps);

        Color couleurInvisible =
            feuillePrintemps.GetColor("_BaseColor");

        couleurInvisible.a = 0f;

        materiauHiverDistant.SetColor(
            "_BaseColor", couleurInvisible);

        Renderer[] rendus = chataigniersDistants
            .GetComponentsInChildren<Renderer>(true);

        foreach (Renderer rendu in rendus)
        {
            Material[] materiaux = rendu.sharedMaterials;
            bool modifie = false;

            for (int i = 0; i < materiaux.Length; i++)
            {
                if (materiaux[i] == feuillePrintemps)
                {
                    materiaux[i] = materiauHiverDistant;
                    modifie = true;
                }
            }

            if (modifie)
                rendu.sharedMaterials = materiaux;
        }
    }

    private Renderer[] RecupererRendusVegetation()
    {
        List<Renderer> rendus = new List<Renderer>();

        if (chataigniersPrintemps != null)
        {
            rendus.AddRange(
                chataigniersPrintemps
                .GetComponentsInChildren<Renderer>(true));
        }

        if (chataigniersDistants != null)
        {
            rendus.AddRange(
                chataigniersDistants
                .GetComponentsInChildren<Renderer>(true));
        }

        return rendus.ToArray();
    }

    public void ApparaitreFeuillage()
    {
        if (transition != null)
            return;

        if (chataigniersPrintemps == null ||
            feuillePrintemps == null)
            return;

        transition = StartCoroutine(
            ApparitionProgressive());
    }

    private IEnumerator ApparitionProgressive()
    {
        int groupes = Mathf.Max(1, nombreGroupes);

        Color couleurOriginale =
            feuillePrintemps.GetColor("_BaseColor");

        Color couleurInvisible = couleurOriginale;
        couleurInvisible.a = 0f;

        for (int i = 0; i < groupes; i++)
        {
            Material mat = new Material(feuillePrintemps);

            mat.SetColor("_BaseColor", couleurInvisible);

            materiauxTemporaires.Add(mat);
        }

        Renderer[] rendus =
            RecupererRendusVegetation();

        foreach (Renderer rendu in rendus)
        {
            Material[] materiaux = rendu.sharedMaterials;
            bool modifie = false;

            int groupe = Random.Range(0, groupes);

            for (int i = 0; i < materiaux.Length; i++)
            {
                if (materiaux[i] == feuillePrintemps ||
                    (materiauHiverDistant != null &&
                     materiaux[i] == materiauHiverDistant))
                {
                    materiaux[i] =
                        materiauxTemporaires[groupe];

                    modifie = true;
                }
            }

            if (modifie)
                rendu.sharedMaterials = materiaux;
        }

        if (materiauHiverDistant != null)
        {
            Destroy(materiauHiverDistant);
            materiauHiverDistant = null;
        }

        float intervalle = dureeApparition / groupes;

        for (int i = 0; i < groupes; i++)
        {
            yield return new WaitForSeconds(intervalle);

            materiauxTemporaires[i].SetColor(
                "_BaseColor", couleurOriginale);
        }

        foreach (Renderer rendu in rendus)
        {
            Material[] materiaux = rendu.sharedMaterials;
            bool modifie = false;

            for (int i = 0; i < materiaux.Length; i++)
            {
                if (materiauxTemporaires.Contains(
                    materiaux[i]))
                {
                    materiaux[i] = feuillePrintemps;
                    modifie = true;
                }
            }

            if (modifie)
                rendu.sharedMaterials = materiaux;
        }

        foreach (Material mat in materiauxTemporaires)
            Destroy(mat);

        materiauxTemporaires.Clear();

        transition = null;

        Debug.Log("Apparition du feuillage terminée !");
    }

    public void ColorerFeuillageAutomne()
    {
        if (transitionAutomne != null)
            return;

        if (chataigniersPrintemps == null ||
            feuillePrintemps == null ||
            feuilleAutomne == null)
            return;

        transitionAutomne = StartCoroutine(
            ColorationProgressive());
    }

    private IEnumerator ColorationProgressive()
    {
        while (transition != null)
            yield return null;

        materiauAutomneTemporaire =
            new Material(feuillePrintemps);

        Color couleurInitiale =
            feuillePrintemps.GetColor("_BaseColor");

        Color couleurCible =
            feuilleAutomne.GetColor("_BaseColor");

        Color emissionInitiale =
            feuillePrintemps.GetColor("_EmissionColor");

        Color emissionCible =
            feuilleAutomne.GetColor("_EmissionColor");

        Renderer[] rendus =
            RecupererRendusVegetation();

        foreach (Renderer rendu in rendus)
        {
            Material[] materiaux = rendu.sharedMaterials;
            bool modifie = false;

            for (int i = 0; i < materiaux.Length; i++)
            {
                if (materiaux[i] == feuillePrintemps)
                {
                    materiaux[i] =
                        materiauAutomneTemporaire;

                    modifie = true;
                }
            }

            if (modifie)
                rendu.sharedMaterials = materiaux;
        }

        float temps = 0f;

        float duree = Mathf.Max(
            0.01f, dureeColorationAutomne);

        while (temps < duree)
        {
            temps += Time.deltaTime;

            float progression = Mathf.Clamp01(
                temps / duree);

            materiauAutomneTemporaire.SetColor(
                "_BaseColor",
                Color.Lerp(
                    couleurInitiale,
                    couleurCible,
                    progression));

            materiauAutomneTemporaire.SetColor(
                "_EmissionColor",
                Color.Lerp(
                    emissionInitiale,
                    emissionCible,
                    progression));

            yield return null;
        }

        foreach (Renderer rendu in rendus)
        {
            Material[] materiaux = rendu.sharedMaterials;
            bool modifie = false;

            for (int i = 0; i < materiaux.Length; i++)
            {
                if (materiaux[i] ==
                    materiauAutomneTemporaire)
                {
                    materiaux[i] = feuilleAutomne;
                    modifie = true;
                }
            }

            if (modifie)
                rendu.sharedMaterials = materiaux;
        }

        Destroy(materiauAutomneTemporaire);

        materiauAutomneTemporaire = null;

        transitionAutomne = null;

        Debug.Log("Coloration automnale terminée !");
    }

    private void OnDestroy()
    {
        foreach (Material mat in materiauxTemporaires)
        {
            if (mat != null)
                Destroy(mat);
        }

        if (materiauAutomneTemporaire != null)
            Destroy(materiauAutomneTemporaire);

        if (materiauHiverDistant != null)
            Destroy(materiauHiverDistant);
    }
}
