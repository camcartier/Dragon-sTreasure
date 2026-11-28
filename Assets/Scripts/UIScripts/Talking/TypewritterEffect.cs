using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TypewritterEffect : MonoBehaviour
{
    public float typeSpeed;
    public AudioSource audioSource;
    public IEnumerator DisplayLetters(string[] arrayOfText, int currentTXTIndex, TextMeshProUGUI displayTXT)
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

    void StopDialogSound()
    {
        if (audioSource != null && audioSource.isPlaying)
        {
            audioSource.Stop();
        }
    }
}
