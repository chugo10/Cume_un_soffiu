using UnityEngine;
using System.Collections;

public class ConclusionNarrative : MonoBehaviour
{
    public float dureeApparition = 3f;
    public float dureeDisparition = 3f;
    public float delaiContemplation = 3f;

    public GameObject fonduNoir;

    private Renderer[] rendus;
    private AudioSource voix;
    private bool conclusionLancee = false;

    private void Awake()
    {
        rendus = GetComponentsInChildren<Renderer>();
        voix = GetComponent<AudioSource>();
    }

    private void OnEnable()
    {
        if (!conclusionLancee)
        {
            conclusionLancee = true;
            StartCoroutine(JouerConclusion());
        }
    }

    private IEnumerator JouerConclusion()
    {
        foreach (Renderer rendu in rendus)
        {
            foreach (Material mat in rendu.materials)
            {
                mat.SetFloat("_Surface", 1);
                mat.SetInt("_SrcBlend", 5);
                mat.SetInt("_DstBlend", 10);
                mat.SetInt("_ZWrite", 0);
                mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                mat.renderQueue = 3000;
            }
        }

        ModifierOpacite(0f);

        yield return StartCoroutine(
            Fondu(0f, 1f, dureeApparition));

        if (voix != null && voix.clip != null)
        {
            voix.Play();

            yield return new WaitWhile(
                () => voix.isPlaying);
        }
        else
        {
            Debug.LogWarning(
                "Le dialogue final n'est pas encore attribué.");
        }

        yield return new WaitForSeconds(
            delaiContemplation);

        yield return StartCoroutine(
            Fondu(1f, 0f, dureeDisparition));

        Debug.Log("Conclusion narrative terminée !");

        if (fonduNoir != null)
        {
            fonduNoir.SetActive(true);
        }
        else
        {
            Debug.LogWarning("Fondu noir non attribué !");
        }

        gameObject.SetActive(false);
    }

    private IEnumerator Fondu(
        float debut, float fin, float duree)
    {
        float temps = 0f;

        while (temps < duree)
        {
            temps += Time.deltaTime;

            ModifierOpacite(
                Mathf.Lerp(debut, fin, temps / duree));

            yield return null;
        }

        ModifierOpacite(fin);
    }

    private void ModifierOpacite(float opacite)
    {
        foreach (Renderer rendu in rendus)
        {
            foreach (Material mat in rendu.materials)
            {
                Color couleur = mat.color;
                couleur.a = opacite;
                mat.color = couleur;
            }
        }
    }
}
