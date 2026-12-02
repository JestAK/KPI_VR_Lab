using Oculus.Interaction;
using UnityEngine;

public class JeepAssemblyIndicator : MonoBehaviour
{
    [SerializeField] private SnapInteractor frontWheels;
    [SerializeField] private SnapInteractor backWheels;
    [SerializeField] private SnapInteractable frontMount;
    [SerializeField] private SnapInteractable backMount;
    [SerializeField] private GameObject red;
    [SerializeField] private GameObject green;

    private void LateUpdate()
    {
        int attachedPairs = 0;
        if (frontWheels.SelectedInteractable == frontMount)
            attachedPairs++;
        if (backWheels.SelectedInteractable == backMount)
            attachedPairs++;

        SetIndicator(red, green, attachedPairs == 2);
    }

    private static void SetIndicator(GameObject red, GameObject green, bool assembled)
    {
        if (red.activeSelf == assembled)
            red.SetActive(!assembled);
        if (green.activeSelf != assembled)
            green.SetActive(assembled);
    }
}
