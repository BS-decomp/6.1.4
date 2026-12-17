// Block Strike 6.1.4 recovery: re-bind the Unity 4 baked lightmap that Unity 2021 dropped.
//
// Unity 4 stored the lightmap links in the scene itself: LightmapSettings.m_Lightmaps
// referenced the scene's LightmapFar-0.png GUID and every MeshRenderer carried
// m_LightmapIndex and m_LightmapTilingOffset. Unity 2021 maps none of those fields, and
// the project has no LightingData asset, so the recovered scenes render unlit. This
// component restores the editor/runtime state from the original texture and the values
// recorded in the lightmap-binding manifests.
//
// The per-renderer scale/offset is NOT identity everywhere in 6.1.4:
//   * statically batched renderers (original m_SubsetIndices) draw a combined mesh whose
//     UV2 is already in lightmap atlas space -> the binder applies (1, 1, 0, 0); the
//     original rectangle would transform the atlas coordinates a second time;
//   * single renderers keep UV2 in [0, 1] object space -> the binder applies the original
//     m_LightmapTilingOffset, exactly as Unity 4 did.
// 148 of the single renderers share one compressed mesh whose UV2 cannot be read
// offline; the original rectangle is applied to them too, because that is what Unity 4
// had. The geometry repair rewrites batched renderers into standalone meshes but keeps
// UV2, so the same rule holds before and after it runs.
//
// No light bake is performed. This component only assigns the source texture, the
// renderers that used it and their original tiling/offset. Written for the Unity 2021.3
// C# compiler.
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

[ExecuteInEditMode]
[DisallowMultipleComponent]
[AddComponentMenu("Block Strike Recovery/Legacy Lightmap Binder")]
public class LegacyLightmapBinder : MonoBehaviour
{
    [Tooltip("The recovered LightmapFar-0.png texture for this scene.")]
    public Texture2D lightmapColor;

    [Tooltip("Renderers which used lightmap index 0 in the original Unity 4 scene.")]
    public Renderer[] renderers = new Renderer[0];

    [Tooltip("One scale/offset per entry of renderers: identity for statically batched combined meshes (UV2 already in atlas space), the original m_LightmapTilingOffset for single renderers.")]
    public Vector4[] lightmapScaleOffsets = new Vector4[0];

    [Tooltip("Name of the source lightmap-binding manifest (informational).")]
    public string sourceManifest = "";

    // Renderer.lightmapIndex stores the "no lightmap" sentinel as -1 (same as 0xFFFF
    // in Unity 4). Never write 65535 on 2021; it is not the modern sentinel.
    const int NoLightmap = -1;
    static readonly Vector4 IdentityScaleOffset = new Vector4(1f, 1f, 0f, 0f);

    void OnEnable()
    {
        Apply();
#if UNITY_EDITOR
        // Unity may apply scene settings after OnEnable while opening a scene. Re-apply once
        // on the next editor tick so the recovered binding is the final edit-mode state.
        EditorApplication.delayCall += DelayedApply;
#endif
    }

    void Start()
    {
        Apply();
    }

    void OnDisable()
    {
        Clear();
    }

    void OnValidate()
    {
#if UNITY_EDITOR
        // Avoid touching the render pipeline while Unity is validating serialized fields.
        EditorApplication.delayCall += DelayedApply;
#endif
    }

#if UNITY_EDITOR
    void DelayedApply()
    {
        if (this == null || !isActiveAndEnabled) return;
        Apply();
    }
#endif

    [ContextMenu("Apply legacy lightmap")]
    public void Apply()
    {
        if (lightmapColor == null || renderers == null || renderers.Length == 0) return;

        LightmapData data = new LightmapData();
        data.lightmapColor = lightmapColor;
        LightmapSettings.lightmapsMode = LightmapsMode.NonDirectional;
        LightmapSettings.lightmaps = new LightmapData[] { data };

        int missing = 0;
        int withoutOffset = 0;
        for (int i = 0; i < renderers.Length; i++)
        {
            Renderer renderer = renderers[i];
            if (renderer == null)
            {
                missing++;
                continue;
            }
            renderer.lightmapIndex = 0;
            if (lightmapScaleOffsets != null && i < lightmapScaleOffsets.Length)
            {
                renderer.lightmapScaleOffset = lightmapScaleOffsets[i];
            }
            else
            {
                withoutOffset++;
                renderer.lightmapScaleOffset = IdentityScaleOffset;
            }
        }

        if (missing > 0)
            Debug.LogWarning("[BS614 Lightmaps] " + missing + " renderer reference(s) are missing in " + gameObject.scene.name + ".", this);
        if (withoutOffset > 0)
            Debug.LogWarning("[BS614 Lightmaps] " + withoutOffset + " renderer(s) have no recorded scale/offset in " + gameObject.scene.name + "; identity was used.", this);
    }

    [ContextMenu("Clear legacy lightmap")]
    public void Clear()
    {
        if (renderers != null)
        {
            for (int i = 0; i < renderers.Length; i++)
            {
                Renderer renderer = renderers[i];
                if (renderer == null) continue;
                renderer.lightmapIndex = NoLightmap;
                renderer.lightmapScaleOffset = IdentityScaleOffset;
            }
        }
        // LightmapSettings is global. Do not wipe another additive scene's map if it has
        // already replaced ours; clear the global slot only when this component still owns it.
        LightmapData[] current = LightmapSettings.lightmaps;
        if (current != null && current.Length == 1 && current[0] != null &&
            current[0].lightmapColor == lightmapColor)
            LightmapSettings.lightmaps = new LightmapData[0];
    }
}
