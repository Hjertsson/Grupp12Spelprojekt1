using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

public class PlayerFishingController : MonoBehaviour
{
    bool fishing = false;
    bool minigameActive = false;
    bool caught = false;
    float catchTime = 3;
    [SerializeField]
    GameObject bottle;
    float minigameTimer;
    [SerializeField]
    float minWaitTime = 2f;
    [SerializeField]
    float maxWaitTime = 5f;
    [SerializeField]
    float minReactionTime = 0.8f;
    [SerializeField]
    float maxReactionTime = 2f;
    [SerializeField]
    Animator animator;
    [SerializeField]
    ParticleSystem particleSystem;
    [SerializeField]
    TMP_Text instructions_text;

    [SerializeField]
    private GameObject PauseMenuObject;
    private bool paused = false;
    bool pointOverUi = false;
    
    //för visuella effekter & scene transitions
    public UnityEvent OnSceneChange;
    public UnityEvent OnBite;
    [SerializeField]
    GameObject messagePanel;
    [SerializeField]
    TMP_Text messageText;
    [SerializeField, TextArea(3, 10)]
    string[] message;
    [HideInInspector]
    public bool cutscenePlaying = false;

    public void PauseGame()
    {
        paused = !paused;
        PauseMenuObject.SetActive(paused);
        Time.timeScale = paused ? 0 : 1;
    }
    
    void Start()
    {
        bottle.SetActive(false);
        messagePanel.SetActive(false);
        instructions_text.text = "Click to start fishing";
    }

    // Update is called once per frame
    void Update()
    {
        pointOverUi = EventSystem.current.IsPointerOverGameObject();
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
                instructions_text.text = "You were to slow! The fish escaped! Click to try again";
                return;
            }
        }

        if (fishing)
        {
            catchTime-=Time.deltaTime;
            if(catchTime <= 0 && !minigameActive)
            {
                StartMinigame();
            }
        }
    }

    public void StartMinigame()
    {
        particleSystem.Play();
        animator.SetTrigger("bite");
        animator.SetBool("isReeling",true);
        minigameActive = true;
        minigameTimer = Random.Range(minReactionTime,maxReactionTime);
        Debug.Log(minigameTimer + "Timer");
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

    IEnumerator ShowBottle()
    {
        instructions_text.text = "You caught something!";
        yield return new WaitForSeconds(1f);

        bottle.SetActive(true);
        instructions_text.text = "You found a message in a bottle!";
        yield return new WaitForSeconds(1.7f);

        messageText.text = message[PlayerStatManager.MessagesRead];
        PlayerStatManager.MessagesRead++;
        messagePanel.SetActive(true);
    }

    public void CloseMessage()
    {
        messagePanel.SetActive(false);
        bottle.SetActive(false);
        animator.SetBool("isFishing", false);
        animator.SetBool("isReeling", false);
        caught = false;
        fishing = false;
        instructions_text.text = "Click anyhwere to start fishing";
    }

    public void SetInstructions(string text)
    {
        instructions_text.text = text;
    }

    public void Attack(InputAction.CallbackContext context)
    {
        if(caught || cutscenePlaying) return;

        if (context.performed)
        {
            Debug.Log("PRESSED");
            if(caught || pointOverUi) return;
            if (!minigameActive && fishing)
            {
                fishing = false;
                minigameActive = false;
                animator.SetBool("isFishing",false);
                animator.SetBool("isReeling",false);
                instructions_text.text = "You reeled it in too early, try again!";
                return;
            }
            if (minigameActive && minigameTimer > 0)
            {
                caught = true;
                minigameActive = false;
                minigameTimer = 0;

                int dayIndex = Mathf.Clamp(PlayerStatManager.CurrentDay - 1, 0, PlayerStatManager.BottlesPerDay.Length -1);
                int bottlesLeft = PlayerStatManager.BottlesPerDay[dayIndex] - PlayerStatManager.BottlesFoundToday;
                bool hasMessage = PlayerStatManager.MessagesRead < message.Length;

                if(bottlesLeft > 0 && hasMessage)
                {
                    int fishLeft = PlayerStatManager.QuotaGoal - PlayerStatManager.FishesCaught;
                    float bottleChance = bottlesLeft / (float)(bottlesLeft + fishLeft - 1);

                    if(Random.value < bottleChance)
                    {
                        PlayerStatManager.BottlesFoundToday++;
                        animator.SetTrigger("caught");
                        StartCoroutine(ShowBottle());
                        return;
                    }
                }

                instructions_text.text = "You caught a fish!";
                animator.SetTrigger("caught");
                StartCoroutine(changeScene());
                return;
            }
            if (!fishing)
            {
                catchTime = Random.Range(minWaitTime,maxWaitTime);
                Debug.Log(catchTime + "CatchTime");
                fishing = true;
                animator.SetBool("isFishing",true);
                instructions_text.text = "Click when a fish bites";
            }
        }
    }
}
