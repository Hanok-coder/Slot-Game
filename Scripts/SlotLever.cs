using UnityEngine;

public class SlotLever : MonoBehaviour
{
    public Animator slotAnimator;
    public SlotReelController reelController;
    public SlotAudioManager audioManager;

    private Collider2D leverCollider;

    private void Start()
    {
        leverCollider = GetComponent<Collider2D>();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Pull();
        }

        if (Input.GetMouseButtonDown(0))
        {
            Vector2 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

            if (leverCollider != null && leverCollider.OverlapPoint(mouseWorldPos))
            {
                Pull();
            }
        }
    }

    public void Pull()
    {
        if (slotAnimator.GetCurrentAnimatorStateInfo(0).IsName("Idel"))
        {
            slotAnimator.SetTrigger("PullLever");

            if (audioManager != null)
            {
                audioManager.PlaySFX(audioManager.leverPull);
            }

            if (reelController != null)
            {
                reelController.StartSpin();
            }
        }
    }
}