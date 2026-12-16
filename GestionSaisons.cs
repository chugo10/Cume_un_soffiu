using UnityEngine;
using System.Collections;

public class GestionSaisons : MonoBehaviour
{
    public Material cielHiver;
    public Material cielPrintemps;
    public Material cielEte;
    public Material cielAutomne;

    public Light lumierePrincipale;

    public GameObject chataigniersHiver;
    public GameObject chataigniersPrintemps;

    public GameObject elementsEte;
    public GameObject elementsAutomne;

    public Material feuillePrintemps;
    public Material feuilleAutomne;

    public GestionAmbiancesSonores gestionAmbiancesSonores;

    public float dureeTransitionVisuelle = 5f;

    public TransitionVegetation transitionVegetation;

    private Coroutine transitionAtmosphere;
    private Coroutine transitionCiel;

    private Material cielDynamique;
    private Material cielOriginal;

    private void Start()
    {
        cielOriginal = RenderSettings.skybox;

        if (cielHiver != null)
        {
            cielDynamique = new Material(cielHiver);
            RenderSettings.skybox = cielDynamique;
        }

        RenderSettings.fogDensity = 0.08f;

        if (lumierePrincipale != null)
        {
            lumierePrincipale.color = Color.white;
            lumierePrincipale.intensity = 1.2f;
        }

        if (chataigniersHiver != null)
            chataigniersHiver.SetActive(true);

        if (chataigniersPrintemps != null)
            chataigniersPrintemps.SetActive(false);

        if (elementsEte != null)
            elementsEte.SetActive(false);

        if (elementsAutomne != null)
            elementsAutomne.SetActive(false);
    }

    public void PasserAuPrintemps()
    {
        ChangerCiel(cielPrintemps);

        ChangerAtmosphere(
            new Color(1f, 0.95f, 0.85f),
            1.2f,
            0.025f
        );

        if (transitionVegetation != null)
            transitionVegetation.ApparaitreFeuillage();

        if (chataigniersHiver != null)
            chataigniersHiver.SetActive(false);

        if (chataigniersPrintemps != null)
            chataigniersPrintemps.SetActive(true);

        if (gestionAmbiancesSonores != null)
            gestionAmbiancesSonores.JouerPrintemps();

        Debug.Log("Ambiance du printemps activée !");
    }

    public void PasserAEte()
    {
        ChangerCiel(cielEte);

        ChangerAtmosphere(
            new Color(1f, 0.88f, 0.70f),
            1.5f,
            0.005f
        );

        if (elementsEte != null)
            elementsEte.SetActive(true);

        if (gestionAmbiancesSonores != null)
            gestionAmbiancesSonores.JouerEte();

        Debug.Log("Ambiance de l'été activée !");
    }

    public void PasserAAutomne()
    {
        ChangerCiel(cielAutomne);

        ChangerAtmosphere(
            new Color(1f, 0.82f, 0.60f),
            1.1f,
            0.015f
        );

        if (transitionVegetation != null)
            transitionVegetation.ColorerFeuillageAutomne();

        if (elementsAutomne != null)
            elementsAutomne.SetActive(true);

        if (gestionAmbiancesSonores != null)
            gestionAmbiancesSonores.JouerAutomne();

        Debug.Log("Ambiance de l'automne activée !");
    }

    private void ChangerCiel(Material cielCible)
    {
        if (cielDynamique == null || cielCible == null)
            return;

        if (transitionCiel != null)
            StopCoroutine(transitionCiel);

        transitionCiel = StartCoroutine(
            TransitionCiel(cielCible)
        );
    }

    private IEnumerator TransitionCiel(Material cielCible)
    {
        Color teinteInitiale =
            cielDynamique.GetColor("_Tint");

        Color teinteCible =
            cielCible.GetColor("_Tint");

        float expositionInitiale =
            cielDynamique.GetFloat("_Exposure");

        float expositionCible =
            cielCible.GetFloat("_Exposure");

        float temps = 0f;

        while (temps < dureeTransitionVisuelle)
        {
            temps += Time.deltaTime;

            float progression = Mathf.Clamp01(
                temps / dureeTransitionVisuelle
            );

            cielDynamique.SetColor(
                "_Tint",
                Color.Lerp(
                    teinteInitiale,
                    teinteCible,
                    progression
                )
            );

            cielDynamique.SetFloat(
                "_Exposure",
                Mathf.Lerp(
                    expositionInitiale,
                    expositionCible,
                    progression
                )
            );

            yield return null;
        }

        cielDynamique.CopyPropertiesFromMaterial(cielCible);

        DynamicGI.UpdateEnvironment();

        transitionCiel = null;

        Debug.Log("Transition du ciel terminée !");
    }

    private void ChangerAtmosphere(
        Color couleurCible,
        float intensiteCible,
        float brouillardCible)
    {
        if (transitionAtmosphere != null)
            StopCoroutine(transitionAtmosphere);

        transitionAtmosphere = StartCoroutine(
            TransitionAtmosphere(
                couleurCible,
                intensiteCible,
                brouillardCible
            )
        );
    }

    private IEnumerator TransitionAtmosphere(
        Color couleurCible,
        float intensiteCible,
        float brouillardCible)
    {
        Color couleurInitiale = Color.white;
        float intensiteInitiale = 1f;

        if (lumierePrincipale != null)
        {
            couleurInitiale = lumierePrincipale.color;
            intensiteInitiale = lumierePrincipale.intensity;
        }

        float brouillardInitial =
            RenderSettings.fogDensity;

        float temps = 0f;

        while (temps < dureeTransitionVisuelle)
        {
            temps += Time.deltaTime;

            float progression = Mathf.Clamp01(
                temps / dureeTransitionVisuelle
            );

            if (lumierePrincipale != null)
            {
                lumierePrincipale.color = Color.Lerp(
                    couleurInitiale,
                    couleurCible,
                    progression
                );

                lumierePrincipale.intensity = Mathf.Lerp(
                    intensiteInitiale,
                    intensiteCible,
                    progression
                );
            }

            RenderSettings.fogDensity = Mathf.Lerp(
                brouillardInitial,
                brouillardCible,
                progression
            );

            yield return null;
        }

        if (lumierePrincipale != null)
        {
            lumierePrincipale.color = couleurCible;
            lumierePrincipale.intensity = intensiteCible;
        }

        RenderSettings.fogDensity = brouillardCible;

        transitionAtmosphere = null;

        Debug.Log("Transition atmosphérique terminée !");
    }

    private void OnDestroy()
    {
        if (cielDynamique != null)
        {
            if (RenderSettings.skybox == cielDynamique)
                RenderSettings.skybox = cielOriginal;

            Destroy(cielDynamique);
        }
    }
}
