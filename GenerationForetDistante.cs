using UnityEngine;
using System.Collections.Generic;

public class GenerationForetDistante : MonoBehaviour
{
    [Header("References")]
    public Terrain terrain;
    public GameObject prefabChataignier;
    public Transform parentChataigniers;

    [Header("Zone de plantation")]
    public Vector3 centre = Vector3.zero;
    public int nombreArbres = 60;
    public float distanceMin = 35f;
    public float distanceMax = 90f;
    public float espacementMin = 7f;

    [Header("Variation des arbres")]
    public float echelleMin = 1.5f;
    public float echelleMax = 3f;
    public float penteMax = 35f;
    public float decalageVertical = -0.05f;

    [Header("Generation")]
    public int graine = 42;

    [ContextMenu("Generer la foret distante")]
    public void GenererForet()
    {
#if UNITY_EDITOR
        if (Application.isPlaying)
            return;

        if (terrain == null ||
            prefabChataignier == null ||
            parentChataigniers == null)
        {
            Debug.LogWarning(
                "Les references du generateur sont incompletes.");
            return;
        }

        NettoyerForet();

        System.Random hasard = new System.Random(graine);

        List<Vector3> positions = new List<Vector3>();

        // Conserver les arbres deja presents,
        // notamment notre arbre de test.
        foreach (Transform enfant in parentChataigniers)
        {
            positions.Add(enfant.position);
        }

        Vector3 origineTerrain = terrain.transform.position;
        Vector3 tailleTerrain = terrain.terrainData.size;

        int arbresCrees = 0;
        int tentatives = 0;
        int tentativesMax = nombreArbres * 100;

        while (arbresCrees < nombreArbres &&
               tentatives < tentativesMax)
        {
            tentatives++;

            float angle = (float)hasard.NextDouble()
                * Mathf.PI * 2f;

            float distance = Mathf.Sqrt(
                Mathf.Lerp(
                    distanceMin * distanceMin,
                    distanceMax * distanceMax,
                    (float)hasard.NextDouble()));

            float x = centre.x + Mathf.Cos(angle) * distance;
            float z = centre.z + Mathf.Sin(angle) * distance;

            float u = (x - origineTerrain.x) / tailleTerrain.x;
            float v = (z - origineTerrain.z) / tailleTerrain.z;

            if (u < 0f || u > 1f || v < 0f || v > 1f)
                continue;

            float pente = terrain.terrainData
                .GetSteepness(u, v);

            if (pente > penteMax)
                continue;

            Vector3 position = new Vector3(x, 0f, z);

            bool tropProche = false;

            foreach (Vector3 autrePosition in positions)
            {
                float dx = position.x - autrePosition.x;
                float dz = position.z - autrePosition.z;

                if (dx * dx + dz * dz <
                    espacementMin * espacementMin)
                {
                    tropProche = true;
                    break;
                }
            }

            if (tropProche)
                continue;

            position.y = terrain.SampleHeight(position)
                + origineTerrain.y
                + decalageVertical;

            GameObject arbre =
                (GameObject)UnityEditor.PrefabUtility
                .InstantiatePrefab(
                    prefabChataignier,
                    parentChataigniers);

            UnityEditor.Undo.RegisterCreatedObjectUndo(
                arbre, "Generation chataignier distant");

            arbre.name = "Chataignier_Distant_Genere_"
                + (arbresCrees + 1).ToString("D3");

            arbre.transform.position = position;

            float rotation = (float)hasard.NextDouble()
                * 360f;

            arbre.transform.rotation =
                Quaternion.Euler(0f, rotation, 0f)
                * Quaternion.Euler(-90f, 0f, 0f);

            float echelle = Mathf.Lerp(
                echelleMin,
                echelleMax,
                (float)hasard.NextDouble());

            arbre.transform.localScale =
                Vector3.one * echelle;

            positions.Add(position);

            arbresCrees++;
        }

        UnityEditor.SceneManagement.EditorSceneManager
            .MarkSceneDirty(gameObject.scene);

        Debug.Log(
            arbresCrees +
            " chataigniers distants generes sur " +
            nombreArbres + " demandes.");
#endif
    }

    [ContextMenu("Supprimer la foret generee")]
    public void NettoyerForet()
    {
#if UNITY_EDITOR
        if (Application.isPlaying ||
            parentChataigniers == null)
            return;

        for (int i = parentChataigniers.childCount - 1;
             i >= 0; i--)
        {
            Transform enfant =
                parentChataigniers.GetChild(i);

            if (enfant.name.StartsWith(
                "Chataignier_Distant_Genere_"))
            {
                UnityEditor.Undo.DestroyObjectImmediate(
                    enfant.gameObject);
            }
        }

        UnityEditor.SceneManagement.EditorSceneManager
            .MarkSceneDirty(gameObject.scene);
#endif
    }
}
