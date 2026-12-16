using UnityEngine;
using System.Collections;

public class FonduNoir : MonoBehaviour
{
    public float delaiAvantFondu = 5f;
    public float dureeFondu = 4f;

    public AudioSource audioAutomne;

    private Material materiau;
    private bool fonduLance = false;

    private void Awake()
    {
        materiau = GetComponent<Renderer>().material;

        materiau.renderQueue = 4000;

        ModifierOpacite(0f);
    }

    private void OnEnable()
    {
        if (!fonduLance)
        {
            fonduLance = true;

            StartCoroutine(FaireFondu());
        }
    }

    private IEnumerator FaireFondu()
    {
        yield return new WaitForSeconds(delaiAvantFondu);

        float volumeInitial = 0f;

        if (audioAutomne != null)
            volumeInitial = audioAutomne.volume;

        float temps = 0f;

        while (temps < dureeFondu)
        {
            temps += Time.deltaTime;

            float progression = Mathf.Clamp01(
                temps / dureeFondu);

            ModifierOpacite(progression);

            if (audioAutomne != null)
            {
                audioAutomne.volume = Mathf.Lerp(
                    volumeInitial, 0f, progression);
            }

            yield return null;
        }

        ModifierOpacite(1f);

        if (audioAutomne != null)
        {
            audioAutomne.volume = 0f;
            audioAutomne.Stop();
        }

        Debug.Log("Fin de l'expérience Cume un soffiu.");
    }

    private void ModifierOpacite(float opacite)
    {
        materiau.color = new Color(0f, 0f, 0f, opacite);
    }
}
