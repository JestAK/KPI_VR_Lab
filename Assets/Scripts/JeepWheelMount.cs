using Oculus.Interaction;
using UnityEngine;

public class JeepWheelMount : MonoBehaviour
{
    [SerializeField] private Grabbable wheel;
    [SerializeField] private Rigidbody wheelBody;
    [SerializeField] private Transform chassis;
    [SerializeField] private Transform mount;
    [SerializeField] private float snapDistance = 0.15f;

    private Vector3 mountPosition;
    private Quaternion mountRotation;
    private bool released;
    public bool IsAttached { get; private set; }
    public event System.Action Attached;

    private void Awake()
    {
        mountPosition = chassis.InverseTransformPoint(mount.position);
        mountRotation = Quaternion.Inverse(chassis.rotation) * mount.rotation * Quaternion.Euler(-90f, 0f, 0f);
    }

    private void OnEnable() => wheel.WhenPointerEventRaised += HandlePointer;

    private void OnDisable()
    {
        wheel.WhenPointerEventRaised -= HandlePointer;
        released = false;
    }

    private void HandlePointer(PointerEvent pointer)
    {
        if (pointer.Type == PointerEventType.Select || pointer.Type == PointerEventType.Cancel)
            released = false;
        else if (pointer.Type == PointerEventType.Unselect)
            released = true;
    }

    private void LateUpdate()
    {
        if (!released || IsAttached)
            return;

        released = false;
        if (wheel.SelectingPointsCount != 0)
            return;

        Transform axle = wheelBody.transform;
        if ((axle.position - chassis.TransformPoint(mountPosition)).sqrMagnitude > snapDistance * snapDistance)
            return;

        wheelBody.detectCollisions = false;
        if (!wheelBody.isKinematic)
        {
            wheelBody.linearVelocity = Vector3.zero;
            wheelBody.angularVelocity = Vector3.zero;
        }
        wheelBody.isKinematic = true;
        wheel.enabled = false;
        axle.SetParent(chassis, true);
        axle.SetLocalPositionAndRotation(mountPosition, mountRotation);
        IsAttached = true;
        Attached?.Invoke();
    }
}
