using UnityEngine;

public class LightOnOff : MonoBehaviour
{
    [SerializeField] private Transform switchLever;
    [SerializeField] private float offAngle = 15f;

    private Quaternion onRotation;
    private Light[] lights;
    private bool isOn = true;

    private void Awake()
    {
        lights = GetComponentsInChildren<Light>(true);
        if (switchLever != null)
            onRotation = switchLever.localRotation;

        SetLights(isOn);
    }

    public void ToggleLight()
    {
        SetLights(!isOn);
    }

    private void SetLights(bool state)
    {
        isOn = state;

        if (switchLever != null)
            switchLever.localRotation = onRotation * Quaternion.Euler(state ? 0f : offAngle, 0f, 0f);

        foreach (Light light in lights)
            light.enabled = state;
    }
}