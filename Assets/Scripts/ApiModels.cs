[System.Serializable]
public class TrainingReport
{
    public string workerId;
    public string workerName;
    public float durationSeconds;
    public int errors;
}

[System.Serializable]
public class TrainingResponse
{
    public bool success;
    public string message;
    public float processingTimeMs;
}

[System.Serializable]
public class OrderResponse
{
    public string customerName;
    public string productName;
    public int deadlineDays;
}
