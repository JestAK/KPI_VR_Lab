
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class WorkshopTablet : MonoBehaviour
{
    [Header("Pages")]
    [SerializeField] private GameObject[] pages;

    [Header("Welcome")]
    [SerializeField] private TMP_Text welcomeText;

    [Header("Instruction")]
    [SerializeField] private Toggle instructionToggle;

    [Header("Knowledge Check")]
    [SerializeField] private TMP_Text feedbackText;

    [Header("Shift")]
    [SerializeField] private Slider shiftHoursSlider;
    [SerializeField] private TMP_Text shiftHoursText;

    private bool quizPassed = false;
    private bool shiftStarted = false;

    [Header("Training report")]
    [SerializeField] private ApiClient apiClient;
    [SerializeField] private TMP_Text completionMessage, durationText, errorsText, serverProcessingTimeText, networkStatusText;
    [SerializeField] private Button acceptOrdersButton;

    [Header("Orders")]
    [SerializeField] private TMP_Text customerNameText, productNameText, deadlineText, orderNetworkStatusText;
    [SerializeField] private Button getOrderButton;

    private int errorCount = 0;
    private float instructionStartTime = -1f;
    private TrainingReport report;

    [SerializeField] private Button serverStatusButton;
    [SerializeField] private TMP_Text serverStatusText;

    private bool gettingOrder;

    private void OnEnable()
    {
        UserTablet.WorkerNameSaved += UpdateWelcomeText;
        UpdateWelcomeText();
    }

    private void OnDisable()
    {
        UserTablet.WorkerNameSaved -= UpdateWelcomeText;
    }

    private void Start()
    {
        ResetTablet();
    }

    public void UpdateWelcomeText()
    {
        string username = PlayerPrefs.GetString("WorkerName", "");

        welcomeText.text = $"Вітаємо на заводі, {username}!";
    }

    public void ShowPage(int pageIndex)
    {
        if (pageIndex == 1 && pages[0].activeSelf && instructionStartTime < 0)
            instructionStartTime = Time.realtimeSinceStartup;

        for (int i = 0; i < pages.Length; i++)
        {
            pages[i].SetActive(i == pageIndex);
        }

        if (pageIndex == 0)
        {
            UpdateWelcomeText();
        }
    }

    public void ConfirmInstruction(bool isConfirmed)
    {
        if (isConfirmed)
        {
            ShowPage(2);
        }
    }

    public void CheckAnswer(bool isCorrect)
    {
        quizPassed = isCorrect;

        if (isCorrect)
        {
            feedbackText.text = "";
            ShowPage(3);
        }
        else
        {
            errorCount++;
            feedbackText.text = "Неправильно. Спробуйте ще раз";
        }
    }

    public void UpdateShiftHours(float hours)
    {
        shiftHoursText.text = $"{hours:0} год";
    }

    public void StartShift()
    {
        if (!instructionToggle.isOn || !quizPassed || shiftStarted)
        {
            return;
        }

        PlayerPrefs.SetInt("InstructionPassed", 1);

        PlayerPrefs.SetInt(
            "ShiftHours",
            (int)shiftHoursSlider.value
        );

        PlayerPrefs.Save();

        shiftStarted = true;
        float duration = Time.realtimeSinceStartup - instructionStartTime;

        ShowPage(4);

        if (apiClient == null) return;

        if (!PlayerPrefs.HasKey("WorkerId"))
        {
            PlayerPrefs.SetString("WorkerId", System.Guid.NewGuid().ToString());
            PlayerPrefs.Save();
        }

        report = new TrainingReport
        {
            workerId = PlayerPrefs.GetString("WorkerId"),
            workerName = PlayerPrefs.GetString("WorkerName", ""),
            durationSeconds = duration,
            errors = errorCount
        };

        durationText.text = $"Час проходження: {duration:F1} с";
        errorsText.text = $"Кількість помилок: {errorCount}";

        SendReport();
    }

    private void SendReport()
    {
        if (report == null) return;

        SetStatus(networkStatusText, "Надсилання звіту на сервер...", Color.yellow);

        StartCoroutine(apiClient.SendTrainingReport(report, response =>
        {
            completionMessage.text = response.message;
            serverProcessingTimeText.text = $"Час обробки сервером: {response.processingTimeMs:F3} мс";

            SetStatus(networkStatusText, "Звіт успішно надіслано", Color.green);

            acceptOrdersButton.interactable = true;
        }, message =>
        {
            SetStatus(networkStatusText, "Не вдалося надіслати звіт. " + message, Color.red);
        }));
    }

    public void GetOrder()
    {
        if (gettingOrder) return;

        gettingOrder = true;
        getOrderButton.interactable = false;

        SetStatus(orderNetworkStatusText, "Отримання замовлення...", Color.yellow);

        StartCoroutine(apiClient.GetRandomOrder(order =>
        {
            customerNameText.text = "Клієнт: " + order.customerName;
            productNameText.text = "Виріб: " + order.productName;
            deadlineText.text = $"Термін виконання: {order.deadlineDays} дн.";

            SetStatus(orderNetworkStatusText, "Замовлення успішно отримано", Color.green);

            gettingOrder = false;
            getOrderButton.interactable = true;
        }, message =>
        {
            SetStatus(orderNetworkStatusText, "Не вдалося отримати замовлення. " + message, Color.red);

            gettingOrder = false;
            getOrderButton.interactable = true;
        }));
    }

    public void CheckServerStatus()
    {
        serverStatusButton.interactable = false;

        SetStatus(serverStatusText, "Отримання статусу...", Color.yellow);

        StartCoroutine(apiClient.GetServerStatus((success, code) =>
        {
            if (success)
                SetStatus(serverStatusText, $"HTTP {code}", Color.green);
            else if (code > 0)
                SetStatus(serverStatusText, $"HTTP {code}", Color.red);
            else
                SetStatus(serverStatusText, "Сервер не відповідає", Color.red);

            serverStatusButton.interactable = true;
        }));
    }

    private static void SetStatus(TMP_Text label, string message, Color color)
    {
        label.text = message;
        label.color = color;
    }

    public void ResetTablet()
    {
        if (gettingOrder) return;

        errorCount = 0;
        instructionStartTime = -1f;
        report = null;

        if (apiClient != null)
        {
            completionMessage.text = "Результат інструктажу";
            durationText.text = errorsText.text = serverProcessingTimeText.text = "";

            SetStatus(networkStatusText, "", Color.white);

            acceptOrdersButton.interactable = false;

            customerNameText.text = "Клієнт: ";
            productNameText.text = "Виріб: ";
            deadlineText.text = "Термін виконання: ";

            SetStatus(orderNetworkStatusText, "Очікування замовлення", Color.white);

            getOrderButton.interactable = true;

            if (serverStatusText != null)
                SetStatus(serverStatusText, "", Color.white);
        }

        quizPassed = false;
        shiftStarted = false;

        instructionToggle.SetIsOnWithoutNotify(false);
        feedbackText.text = "";

        shiftHoursSlider.SetValueWithoutNotify(8);
        UpdateShiftHours(shiftHoursSlider.value);

        ShowPage(0);
    }
}
