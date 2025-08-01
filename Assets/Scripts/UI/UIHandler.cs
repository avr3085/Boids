using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIHandler : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI boidsCountText = default;
    [SerializeField] private Slider slider;
    [Header("Data Channel"), SerializeField] private BoidsDataSO boidsData = default;

    private void Start()
    {
        slider.value = boidsData.boidsCount;
        showValue(boidsData.boidsCount);
    }

    public void showValue(float val)
    {
        boidsCountText.SetText(val.ToString());
        boidsData.boidsCount = (int) val;
    }

    public void LoadScene(int sceneIndex)
    {
        SceneManager.LoadScene(sceneIndex);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}