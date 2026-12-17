using UnityEngine;

public class AudioPlayerFishing : MonoBehaviour
{
  [SerializeField] private AudioSource  audioSource;
  public AudioClip castSound;
  public AudioClip splashSound;
  public AudioClip reelingSound;
  public AudioClip catchSound;
  public AudioClip biteSound;
  
  public void PlayCastSound()
  {
    audioSource.PlayOneShot(castSound);
  }

  public void PlayReelingSound()
  {
    audioSource.PlayOneShot(reelingSound);
  }

  public void PlayCatchSound()
  {
    audioSource.PlayOneShot(catchSound);
  }

  public void PlayBiteSound()
  {
    audioSource.PlayOneShot(biteSound);
  }

  public void PlaySplashSound()
  {
    audioSource.PlayOneShot(splashSound);
  }
}
