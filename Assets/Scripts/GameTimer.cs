using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameTimer : MonoBehaviour
{
    public TMP_Text timeText;

    public void SetPreparationTime(float time)
    {
        int seconds = Mathf.CeilToInt(time);

        int minutes = seconds / 60;
        int displaySeconds = seconds % 60;

        timeText.text = string.Format("{0:00}:{1:00}", minutes, displaySeconds);
    }

    public void ShowWave()
    {
        timeText.text = "WAVE!";
    }
}