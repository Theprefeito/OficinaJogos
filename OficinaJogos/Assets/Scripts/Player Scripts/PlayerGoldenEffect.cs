using UnityEngine;

/// <summary>
/// Deixa o modelo do player dourado enquanto ele estiver invulnerável (ex.: durante o Charge).
/// Fica na cápsula (junto do PlayerHealth) e troca os materiais dos Renderers do modelo 3D.
/// </summary>
[RequireComponent(typeof(PlayerHealth))]
public class PlayerGoldenEffect : MonoBehaviour
{
    [Header("Visual")]
    [Tooltip("Material dourado que substitui os materiais do modelo durante a invulnerabilidade")]
    [SerializeField] private Material goldMaterial;

    [Tooltip("Objeto que contém os meshes (o prefab do modelo ou só a armadura). Se vazio, usa todos os filhos do player.")]
    [SerializeField] private Transform modelRoot;

    private PlayerHealth health;
    private Renderer[] renderers;
    private Material[][] originalMaterials;
    private bool isGolden;

    private void Awake()
    {
        health = GetComponent<PlayerHealth>();

        Transform root = modelRoot != null ? modelRoot : transform;
        Renderer[] all = root.GetComponentsInChildren<Renderer>(true);

        // Só meshes (ignora partículas, trails etc.)
        var meshRenderers = new System.Collections.Generic.List<Renderer>();
        foreach (Renderer r in all)
        {
            if (r is MeshRenderer || r is SkinnedMeshRenderer) meshRenderers.Add(r);
        }

        renderers = meshRenderers.ToArray();

        // Guarda os materiais originais para devolver depois
        originalMaterials = new Material[renderers.Length][];
        for (int i = 0; i < renderers.Length; i++)
        {
            originalMaterials[i] = renderers[i].sharedMaterials;
        }
    }

    private void OnEnable()
    {
        health.InvulnerabilityChanged += SetGolden;
        health.Died += OnDied;
    }

    private void OnDisable()
    {
        health.InvulnerabilityChanged -= SetGolden;
        health.Died -= OnDied;

        SetGolden(false);
    }

    // Se morrer durante o Charge (ex.: espinhos), volta ao visual normal
    private void OnDied() => SetGolden(false);

    private void SetGolden(bool golden)
    {
        if (goldMaterial == null || golden == isGolden) return;
        isGolden = golden;

        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i] == null) continue;

            if (golden)
            {
                // Mesmo número de slots do original, todos com o material dourado
                var goldSlots = new Material[originalMaterials[i].Length];
                for (int s = 0; s < goldSlots.Length; s++) goldSlots[s] = goldMaterial;

                renderers[i].sharedMaterials = goldSlots;
            }
            else
            {
                renderers[i].sharedMaterials = originalMaterials[i];
            }
        }
    }
}