
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using System.Collections;

public class DetectionRejet : MonoBehaviour
{
    public float distanceDetachement = 0.20f;
    public float dureeDisparition = 1f;

    public GestionEte gestionEte;

    private Vector3 positionInitiale;
    private Quaternion rotationInitiale;

    private XRGrabInteractable grab;

    private bool rejetDetache = false;

    private void Start()
    {
        positionInitiale = transform.position;
        rotationInitiale = transform.rotation;

        grab = GetComponent<XRGrabInteractable>();
    }

    private void Update()
    {
        if (rejetDetache || grab == null)
            return;

        if (grab.isSelected)
        {
            float distance = Vector3.Distance(
                transform.position,
                positionInitiale
            );

            if (distance >= distanceDetachement)
            {
                rejetDetache = true;

                Debug.Log("Rejet détaché !");

                StartCoroutine(DisparitionRejet());
            }
        }
        else
        {
            transform.position = positionInitiale;
            transform.rotation = rotationInitiale;
        }
    }

    private IEnumerator DisparitionRejet()
    {
        grab.enabled = false;

        Vector3 tailleInitiale = transform.localScale;

        float temps = 0f;

        while (temps < dureeDisparition)
        {
            temps += Time.deltaTime;

            transform.localScale = Vector3.Lerp(
                tailleInitiale,
                Vector3.zero,
                temps / dureeDisparition
            );

            yield return null;
        }

        transform.localScale = Vector3.zero;

        if (gestionEte != null)
        {
            gestionEte.EnregistrerRejet();
        }

        gameObject.SetActive(false);
    }
}
