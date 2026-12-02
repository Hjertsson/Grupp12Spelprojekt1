using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

public class PlayerFishingController : MonoBehaviour
{
    bool fishing = false;
    bool minigameActive = false;
    bool caught = false;
    float minigameTimer;
    [SerializeField]
    float catchTime = 3f;
    [SerializeField]
    Animator animator;
    [SerializeField]
    ParticleSystem particleSystem;
    [SerializeField]
    TMP_Text instructions_text;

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
        instructions_text.text = "Press SPACEBAR to start fishing";
    }

    // Update is called once per frame
    void Update()
    {
        if(caught) return;
        if (minigameTimer > 0)
        {
            minigameTimer -= Time.deltaTime;
            if (minigameTimer < 0)
            {
                fishing = false;
                minigameActive = false;
                animator.SetBool("isFishing",false);
                animator.SetBool("isReeling",false);
                instructions_text.text = "You were to slow! The fish escaped! Press space to try again";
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
        minigameActive = true;
        minigameTimer = 2;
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
            if(caught) return;
            if (!minigameActive && fishing)
            {
                fishing = false;
                minigameActive = false;
                animator.SetBool("isFishing",false);
                animator.SetBool("isReeling",false);
                instructions_text.text = "You reeled it in too early, try again!";
                catchTime = 3;
                return;
            }
            if (minigameActive && minigameTimer > 0)
            {
                caught = true;
                minigameActive = false;
                minigameTimer = 0;
                instructions_text.text = "You caught a fish!";
                animator.SetTrigger("caught");
                StartCoroutine(changeScene());
                return;
            }
            if (!fishing)
            {
                fishing = true;
                animator.SetBool("isFishing",true);
                instructions_text.text = "Press SPACEBAR when a fish bites";
            }
        }
    }
}
