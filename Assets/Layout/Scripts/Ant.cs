using RyanBH.Progression.Manager;
using RyanBH.Progression.Stats;
using UnityEngine;
using UnityEngine.InputSystem;

public class Ant : MonoBehaviour
{

    public bool isPlayerNear = false; // Flag to check if the player is near the ant
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        SquashAnt(); // Call the method to check for squashing the ant
    }

    public void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            isPlayerNear = true; // Set the flag to true when the player is near
        }

    }

    public void SquashAnt()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame && isPlayerNear == true)
        {
            Debug.Log("Ant has been squashed!");
            EventsProgression.onQuestComplete?.Invoke(4);
            Destroy(gameObject); // This will destroy the ant game object
        }
        
            
    }
}
