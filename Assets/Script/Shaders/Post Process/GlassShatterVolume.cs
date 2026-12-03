using UnityEngine;
using UnityEngine.Rendering;


[System.Serializable]
[VolumeComponentMenu("Custom/Glass Shatter")]
public class GlassShatterVolume : VolumeComponent, IPostProcessComponent
{
    [Header("Textures")]
    public TextureParameter crackNormal = new TextureParameter(null);
    public TextureParameter crackMask = new TextureParameter(null);

    [Header("Look")]
    public ColorParameter crackTint = new ColorParameter(new Color(0.85f, 0.95f, 1f, 1f), false, false, true);
    public ClampedFloatParameter strength = new ClampedFloatParameter(0.03f, 0f, 0.1f);
    public MinFloatParameter tiling = new MinFloatParameter(1f, 0.01f);
    public ClampedFloatParameter softness = new ClampedFloatParameter(0.1f, 0.01f, 0.5f);

    [Header("Animation")]
    public ClampedFloatParameter progress = new ClampedFloatParameter(0f, 0f, 1f);
    public Vector2Parameter impactPoint = new Vector2Parameter(new Vector2(0.5f, 0.5f));
    public ClampedFloatParameter intensity = new ClampedFloatParameter(1f, 0f, 1f);

    public BoolParameter shouldActive = new BoolParameter(true);

    public bool IsActive()
    {
        return shouldActive.value
            && intensity.value > 0f
            && progress.value > 0f
            && crackNormal.value != null;
    }

    public bool IsTileCompatible() => true;
}