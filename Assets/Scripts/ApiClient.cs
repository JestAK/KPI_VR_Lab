
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public class ApiClient : MonoBehaviour
{
    [SerializeField]
    private string baseUrl = "http://127.0.0.1:3000";

    public IEnumerator SendTrainingReport(
        TrainingReport report,
        Action<TrainingResponse> success,
        Action<string> error)
    {
        string json = JsonUtility.ToJson(report);

        using var request = UnityWebRequest.Post(
            baseUrl + "/training",
            json,
            "application/json"
        );

        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.Success)
        {
            string responseJson = request.downloadHandler.text;
            TrainingResponse response = JsonUtility.FromJson<TrainingResponse>(responseJson);

            success(response);
        }
        else
        {
            error(request.error);
        }
    }

    public IEnumerator GetRandomOrder(
        Action<OrderResponse> success,
        Action<string> error)
    {
        using var request = UnityWebRequest.Get(
            baseUrl + "/orders/random"
        );

        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.Success)
        {
            string responseJson = request.downloadHandler.text;
            OrderResponse order = JsonUtility.FromJson<OrderResponse>(responseJson);

            success(order);
        }
        else
        {
            error(request.error);
        }
    }

    public IEnumerator GetServerStatus(
        Action<bool, long> finished)
    {
        using var request = UnityWebRequest.Get(
            baseUrl + "/health"
        );

        yield return request.SendWebRequest();

        bool isOnline = request.result == UnityWebRequest.Result.Success;

        finished(isOnline, request.responseCode);
    }
}
