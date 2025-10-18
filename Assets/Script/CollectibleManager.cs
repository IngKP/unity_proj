using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class CollectibleManager : MonoBehaviour
{
    public List<GameObject> collectibles;
    public GameObject nextManagerToActivate;
    public TextMeshProUGUI instructionText;
    public List<string> instructions;

    // --- NEW ---
    // Assign your Player/Ball object here in the Unity Inspector.
    public BallMovement ballMovement;
    // --- END NEW ---

    private int currentIndex = 0;

    void Start()
    {
        if (collectibles.Count == 0)
        {
            foreach (Transform child in transform)
            {
                collectibles.Add(child.gameObject);
            }
        }

        for (int i = 0; i < collectibles.Count; i++)
        {
            collectibles[i].SetActive(i == 0);
        }

        UpdateInstructions();
    }

    public void OnCollectibleCollected()
    {
        if (currentIndex < collectibles.Count)
        {
            collectibles[currentIndex].SetActive(false);
        }

        currentIndex++;

        if (currentIndex < collectibles.Count)
        {
            collectibles[currentIndex].SetActive(true);
        }
        else
        {
            Debug.Log("All collectibles for this manager collected!");

            // --- MODIFIED ---
            // If this is the tutorial manager, tell the BallMovement script
            // to start the main game timer.
            if (ballMovement != null)
            {
                ballMovement.StartGame();
            }
            // --- END MODIFIED ---

            if (nextManagerToActivate != null)
            {
                nextManagerToActivate.SetActive(true);
            }

            if (instructionText != null && instructions.Count > 0)
            {
                if (instructions.Count > currentIndex)
                {
                    instructionText.text = instructions[currentIndex];
                }
                Invoke("HideInstructions", 3f);
            }
        }

        UpdateInstructions();
    }

    void UpdateInstructions()
    {
        if (instructionText != null && instructions.Count > currentIndex)
        {
            instructionText.gameObject.SetActive(true);
            instructionText.text = instructions[currentIndex];
        }
    }

    void HideInstructions()
    {
        if (instructionText != null)
        {
            instructionText.gameObject.SetActive(false);
        }
    }
}

