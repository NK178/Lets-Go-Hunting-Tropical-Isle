using UnityEngine;

public class IKSolver : MonoBehaviour
{
    [SerializeField] private Transform _pivot, _upper, _lower, _effector, _tip;
    public Vector3 Target;
    private float _upperLength, _lowerLength, _effectorLength;

    private void Start()
    {
        _effectorLength = (_tip.position - _effector.position).magnitude;
        _upperLength = (_lower.position - _upper.position).magnitude;
        _lowerLength = (_effector.position - _lower.position).magnitude;
    }

    private void Update()
    {
        var tempTarget = Target + Vector3.up * _effectorLength;
        _pivot.transform.LookAt(tempTarget);
        var a = _upperLength;
        var b = _lowerLength;
        var c = (tempTarget - _upper.position).magnitude;
        var alpha = Mathf.Acos((a * a + c * c - b * b) / (2 * a * c)) * Mathf.Rad2Deg;
        var gamma = Mathf.Acos((a * a + b * b - c * c) / (2 * a * b)) * Mathf.Rad2Deg;
        if (!float.IsNaN(alpha) && !float.IsNaN(gamma))
        {
            var beta = 180 - gamma;
            _upper.localRotation = Quaternion.AngleAxis(alpha, Vector3.left);
            _lower.localRotation = Quaternion.AngleAxis(-beta, Vector3.left);
        }
        _effector.transform.LookAt(Target);
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawSphere(Target, 0.1f);
    }

    public Transform GetPivot()
    {
        return _upper; 
    }
}
