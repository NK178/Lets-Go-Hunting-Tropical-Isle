using Unity.Cinemachine;
using UnityEngine;

//[CreateAssetMenu(menuName = "FX/Impulse Config")]
//public class ImpulseProfile : ScriptableObject
//{
//    public CinemachineImpulseDefinition.ImpulseShapes shape;
//    public AnimationCurve customShape;
//    public float duration = 0.3f;
//    public Vector3 defaultVelocity = Vector3.down;
//    public float dissipationDistance = 100f;
//    public float dissipationRate = 0.25f;
//    public float propagationSpeed = 343f;
//    public int channel = 1;
//}



[CreateAssetMenu(menuName = "FX/Impulse Profile")]
public class ImpulseProfile : ScriptableObject
{
    public CinemachineImpulseDefinition definition = new();
    public Vector3 defaultVelocity = Vector3.down;
}