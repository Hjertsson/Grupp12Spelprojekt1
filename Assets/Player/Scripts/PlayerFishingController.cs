using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerFishingController : MonoBehaviour
{
    bool fishing = false;
    bool minigameActive = false;
    float minigameTimer;
    [SerializeField]
    float catchTime = 3f;
    [SerializeField]
    Animator animator;
    [SerializeField]
    ParticleSystem particleSystem;

    [SerializeField]
    private GameObject PauseMenuObject;
    private bool paused = false;
    
    //för visuella effekter & scene transitions
    public UnityEvent OnSceneChange;
    public UnityEvent OnBite;
    public void PauseGame()
    {
        paused = !paused;
        PauseMenuObject.SetActive(paused);
        Time.timeScale = paused ? 0 : 1;
    }
    
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        if (minigameTimer > 0)
        {
            minigameTimer -= Time.deltaTime;
            if (minigameTimer < 0)
            {
                fishing = false;
                minigameActive = false;
                animator.SetBool("isFishing",false);
                animator.SetBool("isReeling",false);
                catchTime = 3;
                return;
            }
        }
        if (fishing)
        {
            catchTime-=Time.deltaTime;
        }
        if (catchTime <= 0 && !minigameActive)
        {
            StartMinigame();
        }
    }

    public void StartMinigame()
    {
        particleSystem.Play();
        animator.SetTrigger("bite");
        animator.SetBool("isReeling",true);
        Debug.Log("minigame start");
        minigameTimer = 2;
        minigameActive = true;
        
        OnBite.Invoke();
    }

    IEnumerator changeScene()
    {
        yield return new WaitForSeconds(1f);
        //för transition anims
        OnSceneChange.Invoke();
        yield return new WaitForSeconds(1.5f);
        SceneManager.LoadScene("CombatScene");
    }

    public void Attack(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            Debug.Log("PRESSED");
            if (minigameActive && minigameTimer > 0)
            {
                animator.SetTrigger("caught");
                StartCoroutine(changeScene());
            }
            if (!fishing)
            {
                fishing = true;
                animator.SetBool("isFishing",true);
            }
        }
    }
}
