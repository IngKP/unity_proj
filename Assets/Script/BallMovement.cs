using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using Leap;
using UnityEngine.SceneManagement;

public enum InteractionType { Keyboard, LeapMotion }

public class BallMovement : MonoBehaviour
{
    public LeapProvider leapProvider;
    public Chirality handToTrack = Chirality.Right;

    public float grabDistance = 1.0f;
    public float grabThreshold = 0.5f;
    public float throwForceMultiplier = 2.0f;
    public float releaseThreshold = 0.5f;

    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI winText;
    public TextMeshProUGUI modeText;
    private float elapsedTime = 0f;
    public TextMeshProUGUI timeText;
    public GameObject restartButton;

    // --- NEW ---
    // This flag will control when the timer starts.
    // It's public so other scripts can change it.
    public bool isGameActive = false;
    // --- END NEW ---

    private Rigidbody rb;
    private int score;
    private bool isHoldingBall = false;
    private Hand currentlyTrackedHand = null;

    public static InteractionType SelectedInteraction = InteractionType.Keyboard;

    public GameObject repositionButton;
    private Vector3 initialPosition;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        score = 0;
        UpdateScoreText();
        UpdateModeText();

        initialPosition = transform.position;

        if (winText != null)
        {
            winText.gameObject.SetActive(false);
        }

        if (restartButton != null)
        {
            restartButton.SetActive(false);
        }

        // Ensure the timer displays 0 at the start.
        if (timeText != null)
        {
            timeText.text = "Time: 0.00 s";
        }
    }

    void Update()
    {
        if (SelectedInteraction == InteractionType.Keyboard)
        {
            float z = Input.GetAxis("Vertical");
            float x = Input.GetAxis("Horizontal");
            Vector3 forces = new Vector3(x, 0, z);
            rb.AddForce(forces);
        }
        else
        {
            Frame currentFrame = leapProvider.CurrentFrame;
            Hand hand = currentFrame.GetHand(handToTrack);
            if (isHoldingBall)
            {
                HandleBallHeld(hand);
            }
            else
            {
                leapProvider.transform.position = rb.transform.position;
                leapProvider.transform.position -= new Vector3(0.0f, 2.0f, 0.0f);
                HandleBallFree(hand);
            }
        }

        // --- MODIFIED ---
        // Only update the timer if the game is active and hasn't been won.
        if (isGameActive && (winText == null || !winText.gameObject.activeSelf))
        {
            elapsedTime += Time.deltaTime;
            if (timeText != null)
                timeText.text = "Time: " + elapsedTime.ToString("F2") + " s";
        }
        // --- END MODIFIED ---
    }

    // --- NEW METHOD ---
    // A public method that the CollectibleManager can call to start the game.
    public void StartGame()
    {
        isGameActive = true;
        elapsedTime = 0f; // Reset timer to 0 for a clean start
    }
    // --- END NEW METHOD ---

    public void RepositionBall()
    {
        rb.velocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        transform.position = initialPosition;
    }

    public void SwitchInteractionType()
    {
        if (SelectedInteraction == InteractionType.Keyboard)
        {
            SelectedInteraction = InteractionType.LeapMotion;
        }
        else
        {
            SelectedInteraction = InteractionType.Keyboard;
        }
        UpdateModeText();
    }

    private void HandleBallFree(Hand hand)
    {
        if (hand != null)
        {
            float distanceToHand = Vector3.Distance(transform.position, hand.PalmPosition);
            if (distanceToHand < grabDistance && hand.GrabStrength > grabThreshold)
            {
                GrabBall(hand);
            }
        }
    }

    private void HandleBallHeld(Hand hand)
    {
        transform.position = hand.PalmPosition;
        if (hand.GrabStrength < releaseThreshold)
        {
            ThrowBall(hand);
        }
    }

    private void GrabBall(Hand hand)
    {
        isHoldingBall = true;
        currentlyTrackedHand = hand;
        rb.isKinematic = true;
        Debug.Log("Ball Grabbed!");
    }

    private void ThrowBall(Hand hand)
    {
        isHoldingBall = false;
        rb.isKinematic = false;
        if (hand != null)
        {
            rb.velocity = hand.PalmVelocity * throwForceMultiplier;
            Debug.Log("Ball Thrown with velocity: " + rb.velocity);
        }
        currentlyTrackedHand = null;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Collectibles"))
        {
            score++;
            UpdateScoreText();
        }
    }

    void UpdateScoreText()
    {
        scoreText.text = "Score: " + score.ToString();
        if (score >= 12 && winText != null)
        {
            winText.gameObject.SetActive(true);
            if (restartButton != null)
                restartButton.SetActive(true);
            if (timeText != null)
                timeText.text = "Final Time: " + elapsedTime.ToString("F2") + " s";
        }
    }

    private void UpdateModeText()
    {
        if (modeText != null)
        {
            modeText.text = "Mode: " + SelectedInteraction.ToString();
        }
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
