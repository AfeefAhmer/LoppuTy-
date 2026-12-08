
using UnityEngine;
using System.Collections;

public class AudioPart : MonoBehaviour
{
    public AudioSource audioSource;

    public float startTime = 60f;
    public float endTime = 110f;

    void Start()
    {
        audioSource.loop = false;
        StartCoroutine(PlayPart());
    }

    IEnumerator PlayPart()
    {
        while (true)
        {
            audioSource.time = startTime;
            audioSource.Play();

            yield return new WaitForSeconds(endTime - startTime);

            audioSource.Stop();
        }
    }
}
