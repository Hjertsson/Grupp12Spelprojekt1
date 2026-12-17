using System.Collections;
using UnityEngine;

public class CutsceneExplosion : MonoBehaviour
{
    [SerializeField] Animator animator;
    [SerializeField] float cutsceneLength = 10f;

    void Start()
    {
        PlayerFishingController player = FindAnyObjectByType<PlayerFishingController>();

        if(PlayerStatManager.ExplosionSeen || player == null)
        {
            animator.Play("MushroomCloud", 0, 1f);
            return;
        }
        PlayerStatManager.ExplosionSeen = true;
        StartCoroutine(PlayCutscene());
    }

    IEnumerator PlayCutscene()
    {
        PlayerFishingController player = FindAnyObjectByType<PlayerFishingController>();
        player.cutscenePlaying = true;
        player.SetInstructions("Oh, what is that?");
        yield return new WaitForSeconds(3f);
        player.SetInstructions("Well, I guess I was right in the end");


        animator.SetTrigger("FirstTime");
        yield return new WaitForSeconds(cutsceneLength);

        player.cutscenePlaying = false;
        player.SetInstructions("Click to start fishing");
    }
}
