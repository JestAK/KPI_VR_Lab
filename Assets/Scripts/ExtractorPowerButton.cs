using Oculus.Interaction;
using UnityEngine;

public class ExtractorPowerButton : MonoBehaviour
{
    [SerializeField] private AudioSource extractorAudio;
    [SerializeField] private PointableElement powerButton;
    [SerializeField] private Transform buttonCap;

    private Vector3 buttonRestPosition;
    private int? buttonPointer;

    private void Awake()
    {
        buttonRestPosition = buttonCap.localPosition;
    }

    private void OnEnable()
    {
        powerButton.WhenPointerEventRaised += HandlePowerButton;
    }

    private void OnDisable()
    {
        powerButton.WhenPointerEventRaised -= HandlePowerButton;
        buttonPointer = null;
        buttonCap.localPosition = buttonRestPosition;
    }

    private void Update()
    {
        const float pressTravel = 0.12f;
        const float travelSpeed = 1.5f;
        Vector3 target = buttonRestPosition + Vector3.down * (buttonPointer.HasValue ? pressTravel : 0f);
        buttonCap.localPosition = Vector3.MoveTowards(buttonCap.localPosition, target, travelSpeed * Time.deltaTime);
    }

    private void HandlePowerButton(PointerEvent pointer)
    {
        if (pointer.Identifier == buttonPointer &&
            (pointer.Type == PointerEventType.Unselect || pointer.Type == PointerEventType.Cancel))
            buttonPointer = null;

        if (pointer.Type != PointerEventType.Select || buttonPointer.HasValue)
            return;

        buttonPointer = pointer.Identifier;

        if (extractorAudio.isPlaying)
            extractorAudio.Stop();
        else if (extractorAudio.clip != null)
            extractorAudio.Play();
    }

}
