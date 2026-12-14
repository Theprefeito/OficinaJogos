
using System.Collections;
using UnityEngine;

public class MeshTrailEffect : MonoBehaviour
{
    [Header("Configurações do Efeito")]
    public float timeActive = 0.2f;
    public float meshDestroyDelay = 0.5f;

    [Header("Mesh Related")]
    public float meshRefreshRate = 0.05f;
    public Transform positionToSpawn;

    [Header("Correção de Rotação")]
    public Vector3 rotationOffset;

    [Header("Correção de Posição")]
    public Vector3 positionOffset;

    [Header("Shader Related")]
    public Material mat;

    private bool isTrailActive;
    private SkinnedMeshRenderer[] skinnedMeshRenderers;

    private void Start()
    {
        skinnedMeshRenderers =
            GetComponentsInChildren<SkinnedMeshRenderer>();
    }

    public void ActivateTrail()
    {
        if (isTrailActive)
            return;

        isTrailActive = true;
        StartCoroutine(TrailCoroutine());
    }

    private IEnumerator TrailCoroutine()
    {
        float timer = 0f;

        while (timer < timeActive)
        {
            CreateGhost();

            yield return new WaitForSeconds(meshRefreshRate);
            timer += meshRefreshRate;
        }

        isTrailActive = false;
    }

    private void CreateGhost()
    {
           if (skinnedMeshRenderers == null)
        return;

        foreach (SkinnedMeshRenderer smr in skinnedMeshRenderers)
        {
            GameObject ghost = new GameObject("MeshTrail");

            // Utiliza o ponto de referência do jogador
            ghost.transform.position =
                positionToSpawn.position +
                positionToSpawn.TransformVector(positionOffset);

            ghost.transform.rotation =
                positionToSpawn.rotation *
                Quaternion.Euler(rotationOffset);

            // Mantém a escala padrão do objeto fantasma
            ghost.transform.localScale = Vector3.one;

            MeshRenderer mr = ghost.AddComponent<MeshRenderer>();
            MeshFilter mf = ghost.AddComponent<MeshFilter>();

            Mesh mesh = new Mesh();

            smr.BakeMesh(mesh);

            mf.mesh = mesh;
            mr.material = mat;

            Destroy(ghost, meshDestroyDelay);
        }
    }
}
