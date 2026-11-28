using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class DialogBase : MonoBehaviour
{
    private Coroutine currentCoroutine;
    public AudioSource audioSource;

    public static event Action SceneIsOver;

    public IEnumerator DisplayLetters(string[] arrayOfText, int currentTXTIndex, TextMeshProUGUI displayTXT, float typeSpeed)
    {
        if (audioSource != null && audioSource.clip != null) 
        {
            audioSource.loop = true;
            audioSource.Play();
        }

        foreach (char letter in arrayOfText[currentTXTIndex].ToCharArray())
        {
            displayTXT.text += letter;
            yield return new WaitForSeconds(typeSpeed);
        }
        StopDialogSound();
    }
    public void NextSentence(string[] arrayOfText, int currentTXTIndex, TextMeshProUGUI dialogToDisplay, float typeSpeed)
    {   if (currentCoroutine != null)
        {
            StopCoroutine(currentCoroutine);
        }
        StopDialogSound();

        //StopCoroutine(DisplayLetters(arrayOfText, currentTXTIndex, dialogToDisplay, typeSpeed));
        dialogToDisplay.text = string.Empty;
        currentCoroutine = StartCoroutine(DisplayLetters(arrayOfText, currentTXTIndex, dialogToDisplay, typeSpeed));

    }

    public void BlackScreeen(GameObject dialogPanel)
    {
        if (currentCoroutine != null) { StopCoroutine(currentCoroutine); }
        StopDialogSound();

        SceneIsOver?.Invoke();
        dialogPanel.SetActive(false);
        //yield return new WaitForSecondsRealtime(1.25f);
        //gameManager.LoadNextScene();
    }

    protected void StopDialogSound()
    {
        if (audioSource != null && audioSource.isPlaying)
        {
            audioSource.Stop();
        }
    }

}
