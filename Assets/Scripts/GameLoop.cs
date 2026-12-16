using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameLoop : MonoBehaviour
{
    [Header("Round settings")]
    [SerializeField] private float roundTime = 120f;
    [SerializeField] private int boxesNeeded = 10;

    [Header("Player")]
    [SerializeField] private PlayerMove playerMove;
    [SerializeField] private PlayerInteraction playerInteraction;

    [Header("UI")]
    [SerializeField] private GameObject menuPanel;
    [SerializeField] private TMP_Text menuText;
    [SerializeField] private GameObject objectivePanel;
    [SerializeField] private TMP_Text objectiveText;

    private float timeLeft;
    private int boxesDelivered;
    private bool isPlaying;
    private bool isFinished;

    private void Start()
    {
        timeLeft = roundTime;
        SetPlayerActive(false);

        objectivePanel.SetActive(false);
        menuText.text = $"Bring {boxesNeeded} boxes to the ship!\nYou have {FormatTime(roundTime)}\n\nPress A to play";
        menuPanel.SetActive(true);
    }

    private void Update()
    {
        if (isPlaying)
        {
            UpdateTimer();
        }
        else if (isFinished)
        {
            if (OVRInput.GetDown(OVRInput.RawButton.B))
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
        else if (OVRInput.GetDown(OVRInput.RawButton.A))
        {
            StartRound();
        }
    }

    private void StartRound()
    {
        isPlaying = true;
        menuPanel.SetActive(false);
        objectivePanel.SetActive(true);
        SetPlayerActive(true);
        UpdateObjectiveText();
    }

    private void UpdateTimer()
    {
        timeLeft = Mathf.Max(0f, timeLeft - Time.deltaTime);
        UpdateObjectiveText();

        if (timeLeft <= 0f)
            EndRound("Time's up!");
    }

    public void BoxDelivered()
    {
        if (!isPlaying)
            return;

        boxesDelivered++;

        if (boxesDelivered >= boxesNeeded)
            EndRound("All boxes delivered!");
    }

    private void EndRound(string result)
    {
        isPlaying = false;
        isFinished = true;
        SetPlayerActive(false);

        objectivePanel.SetActive(false);
        menuText.text = $"{result}\nBoxes: {boxesDelivered}/{boxesNeeded}\nTime: {FormatTime(roundTime - timeLeft)}\n\nPress B to restart";
        menuPanel.SetActive(true);
    }

    private void SetPlayerActive(bool active)
    {
        playerMove.enabled = active;
        playerInteraction.enabled = active;
    }

    private void UpdateObjectiveText()
    {
        objectiveText.text = $"Bring the boxes to the ship: {boxesDelivered}/{boxesNeeded}\nTime left: {FormatTime(timeLeft)}";
    }

    private string FormatTime(float time)
    {
        int totalSeconds = Mathf.CeilToInt(time);
        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;
        return $"{minutes}:{seconds:00}";
    }
}
