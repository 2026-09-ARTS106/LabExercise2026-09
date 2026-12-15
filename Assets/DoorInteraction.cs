using UnityEngine;
using TMPro;

public class DoorInteraction : MonoBehaviour
{
    public Transform player;
    public float interactionDistance = 4f;
    public TMP_Text interactionText;

    private Animator animator;
    private bool isOpen = false;

    void Start()
    {
        animator = GetComponent<Animator>();
        animator.enabled = false;
        interactionText.gameObject.SetActive(false);
    }

    void Update()
    {
        float distance = Vector3.Distance(
            player.position, transform.position);

        if (distance <= interactionDistance && !isOpen)
        {
            interactionText.gameObject.SetActive(true);

            if (Input.GetKeyDown(KeyCode.E))
            {
                animator.enabled = true;
                animator.Play("BunkerDoorOpen", 0, 0f);
                isOpen = true;

                interactionText.gameObject.SetActive(false);
            }
        }
        else
        {
            interactionText.gameObject.SetActive(false);
        }
    }
}
