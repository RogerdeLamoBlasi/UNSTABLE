using UnityEngine;
using UnityEngine.Rendering;

public class SlimeTransparency : MonoBehaviour
{
    [Range(0f, 1f)] public float opacity = 0.5f;

    Material[] mats;
    Color[] colors;

    void Awake()
    {
        foreach (Renderer r in GetComponentsInChildren<Renderer>())
        {
            if (r.name != "glow_jelly") continue;

            mats = r.materials;
            colors = new Color[mats.Length];

            for (int i = 0; i < mats.Length; i++)
            {
                colors[i] = mats[i].HasProperty("_BaseColor")
                    ? mats[i].GetColor("_BaseColor")
                    : mats[i].GetColor("baseColorFactor");

                mats[i].shader = Shader.Find("Universal Render Pipeline/Lit");
                mats[i].SetFloat("_Surface", 1);
                mats[i].SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
                mats[i].SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
                mats[i].SetFloat("_ZWrite", 0);
                mats[i].EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                mats[i].renderQueue = (int)RenderQueue.Transparent;
            }
        }
        SetOpacity(opacity);
    }

    void OnValidate()
    {
        if (Application.isPlaying) SetOpacity(opacity);
    }

    public void SetOpacity(float value)
    {
        opacity = value;
        if (mats == null) return;

        for (int i = 0; i < mats.Length; i++)
        {
            Color c = colors[i];
            c.a = opacity;
            mats[i].SetColor("_BaseColor", c);
        }
    }
}