using UnityEngine;
using TMPro;

public class IntroDialogue : MonoBehaviour
{
    [SerializeField] private GameObject dialoguePanel;

    private void Start()
    {
        Time.timeScale = 0f;
        dialoguePanel.SetActive(true);
    }

    public void OnNextButton()
    {
        dialoguePanel.SetActive(false);
        Time.timeScale = 1f;
    }
}
