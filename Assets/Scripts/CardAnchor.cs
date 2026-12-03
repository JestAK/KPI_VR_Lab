using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Meta.XR.MRUtilityKit;

public class CardAnchor : MonoBehaviour
{
    [SerializeField] private FindSpawnPositions spawner;
    [SerializeField] private float height = 0.3f;

    private Transform jeep;
    private OVRSpatialAnchor anchor;

    private IEnumerator Start()
    {
        while (spawner.SpawnedObjects.Count == 0)
            yield return null;

        jeep = spawner.SpawnedObjects[0].transform;

        if (PlayerPrefs.HasKey("CardAnchorId"))
        {
            LoadAnchor();
        }
        else
        {
            transform.position = jeep.position + Vector3.up * height;
            SaveAnchor();
        }
    }

    private async void SaveAnchor()
    {
        anchor = gameObject.AddComponent<OVRSpatialAnchor>();

        if (!await anchor.WhenLocalizedAsync())
            return;

        if ((await anchor.SaveAnchorAsync()).Success)
        {
            PlayerPrefs.SetString("CardAnchorId", anchor.Uuid.ToString());
            PlayerPrefs.Save();

            Debug.Log("Anchor saved");
        }
        else
        {
            Debug.LogError("Anchor save failed");
        }
    }

    private async void LoadAnchor()
    {
        Guid id = Guid.Parse(PlayerPrefs.GetString("CardAnchorId"));

        List<OVRSpatialAnchor.UnboundAnchor> anchors = new();

        await OVRSpatialAnchor.LoadUnboundAnchorsAsync(
            new[] { id }, anchors
        );

        if (anchors.Count == 0)
        {
            Debug.LogError("Anchor not found");
            return;
        }

        if (!await anchors[0].LocalizeAsync())
            return;

        if (!anchors[0].TryGetPose(out Pose pose))
            return;

        transform.SetPositionAndRotation(pose.position, pose.rotation);

        anchor = gameObject.AddComponent<OVRSpatialAnchor>();
        anchors[0].BindTo(anchor);

        Debug.Log("Anchor loaded");
    }

    [ContextMenu("Reset Anchor")]
    private void ResetAnchor()
    {
        PlayerPrefs.DeleteKey("CardAnchorId");
        PlayerPrefs.Save();
    }
}