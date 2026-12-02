using Oculus.Interaction;
using UnityEngine;

public class ExtractorVolumeSlider : MonoBehaviour
{
    [SerializeField] private AudioSource extractorAudio;
    [SerializeField] private PointableElement volumeSlider;
    [SerializeField] private Transform sliderThumb;
    [SerializeField] private float minimumPosition = -1.67f;
    [SerializeField] private float maximumPosition = 1.67f;

    private int? sliderPointer;

    private void Awake()
    {
        Vector3 position = sliderThumb.localPosition;
        position.z = Mathf.Lerp(minimumPosition, maximumPosition, extractorAudio.volume);
        sliderThumb.localPosition = position;
    }

    private void OnEnable()
    {
        volumeSlider.WhenPointerEventRaised += HandleVolumeSlider;
    }

    private void OnDisable()
    {
        volumeSlider.WhenPointerEventRaised -= HandleVolumeSlider;
        sliderPointer = null;
    }

    private void HandleVolumeSlider(PointerEvent pointer)
    {
        if (pointer.Type == PointerEventType.Select && sliderPointer == null)
            sliderPointer = pointer.Identifier;

        if (sliderPointer != pointer.Identifier)
            return;

        switch (pointer.Type)
        {
            case PointerEventType.Select:
            case PointerEventType.Move:
                float position = sliderThumb.parent.InverseTransformPoint(pointer.Pose.position).z;
                SetVolume(Mathf.InverseLerp(minimumPosition, maximumPosition, position));
                break;
            case PointerEventType.Unselect:
            case PointerEventType.Cancel:
                sliderPointer = null;
                break;
        }
    }

    private void SetVolume(float volume)
    {
        extractorAudio.volume = volume;
        Vector3 position = sliderThumb.localPosition;
        position.z = Mathf.Lerp(minimumPosition, maximumPosition, volume);
        sliderThumb.localPosition = position;
    }
}
