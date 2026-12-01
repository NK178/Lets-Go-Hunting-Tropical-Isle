using UnityEngine;


public static class ImpulseHandler
{
    public static void Play(ImpulseProfile p, Vector3 pos, float force = 1f)
    {
        p.definition.CreateEvent(pos, p.defaultVelocity * force);
    }
}

