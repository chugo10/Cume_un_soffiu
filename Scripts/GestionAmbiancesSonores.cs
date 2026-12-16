using UnityEngine;
using System.Collections;

public class GestionAmbiancesSonores : MonoBehaviour
{
    public AudioSource audioHiver;
    public AudioSource audioPrintemps;
    public AudioSource audioEte;
    public AudioSource audioAutomne;

    public float volumeAmbiance = 0.25f;
    public float dureeTransition = 5f;

    private AudioSource ambianceActuelle;
    private Coroutine transitionEnCours;

    private void Start()
    {
        ambianceActuelle = audioHiver;

        if (audioHiver != null)
        {
            audioHiver.volume = volumeAmbiance;

            if (!audioHiver.isPlaying)
                audioHiver.Play();
        }
    }

    public void JouerPrintemps()
    {
        ChangerAmbiance(audioPrintemps);
    }

    public void JouerEte()
    {
        ChangerAmbiance(audioEte);
    }

    public void JouerAutomne()
    {
        ChangerAmbiance(audioAutomne);
    }

    private void ChangerAmbiance(AudioSource nouvelle)
    {
        if (nouvelle == null ||
            nouvelle == ambianceActuelle)
            return;

        if (transitionEnCours != null)
            StopCoroutine(transitionEnCours);

        transitionEnCours = StartCoroutine(
            TransitionSonore(nouvelle));
    }

    private IEnumerator TransitionSonore(
        AudioSource nouvelle)
    {
        AudioSource ancienne = ambianceActuelle;

        nouvelle.volume = 0f;
        nouvelle.Play();

        float temps = 0f;

        while (temps < dureeTransition)
        {
            temps += Time.deltaTime;

            float progression = Mathf.Clamp01(
                temps / dureeTransition);

            if (ancienne != null)
            {
                ancienne.volume = Mathf.Lerp(
                    volumeAmbiance, 0f, progression);
            }

            nouvelle.volume = Mathf.Lerp(
                0f, volumeAmbiance, progression);

            yield return null;
        }

        if (ancienne != null)
        {
            ancienne.volume = 0f;
            ancienne.Stop();
        }

        nouvelle.volume = volumeAmbiance;

        ambianceActuelle = nouvelle;
        transitionEnCours = null;
    }
}
