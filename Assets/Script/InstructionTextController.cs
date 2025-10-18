using UnityEngine;
using TMPro;

public class InstructionTextController : MonoBehaviour
{
    public TextMeshProUGUI instructionText;
    public GameObject player; 
    private bool hasMoved = false;

    void Start()
    {

    }

    void Update()
    {
        if (!hasMoved)
        {
            // Keyboard movement detection
            if (Input.GetAxis("Horizontal") != 0 || Input.GetAxis("Vertical") != 0)
            {
                HideInstructions();
            }
            // Leap motion movement detection (assumes BallMovement script is used)
            else if (BallMovement.SelectedInteraction == InteractionType.LeapMotion)
            {
                Rigidbody rb = player.GetComponent<Rigidbody>();
                if (rb != null && rb.velocity.magnitude > 0.05f)
                {
                    HideInstructions();
                }
            }
        }
    }

    void HideInstructions()
    {
        hasMoved = true;
        if (instructionText != null)
        {
            instructionText.gameObject.SetActive(false);
        }
    }
}