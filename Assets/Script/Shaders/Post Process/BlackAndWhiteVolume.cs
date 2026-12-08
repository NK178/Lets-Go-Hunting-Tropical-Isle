using UnityEngine.Rendering;


[System.Serializable]
[VolumeComponentMenu("Custom/Black And White")]
public class BlackAndWhiteVolume : VolumeComponent, IPostProcessComponent
{

    public ClampedFloatParameter intensity = new ClampedFloatParameter(1f, 0f, 1f);


    public BoolParameter shouldActive = new BoolParameter(true);
    //public bool IsActive() => intensity.value > 0f;

    public bool IsActive()
    {
        bool isActive = true;

        if (intensity.value == 0f)
            isActive = false;


        if (!shouldActive.value)
            isActive = false;

        return isActive;
    }
    public bool IsTileCompatible() => true;



}
