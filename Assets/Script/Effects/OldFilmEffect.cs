using UnityEngine;

[ExecuteInEditMode]
public class OldFilmEffect : MonoBehaviour
{
    public Material filmMaterial;

    void OnRenderImage(RenderTexture src, RenderTexture dest)
    {
        if (filmMaterial != null)
            Graphics.Blit(src, dest, filmMaterial);
        else
            Graphics.Blit(src, dest);
    }
}