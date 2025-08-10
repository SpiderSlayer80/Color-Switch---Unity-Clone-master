using System.Collections; // Allows usage of collections and coroutines
using UnityEngine; // Core Unity engine namespace
using UnityEngine.SceneManagement; // Provides access to scene management functions
using UnityEngine.UI; // Allows manipulation of UI elements like Text

public class Player : MonoBehaviour { // Player class that extends MonoBehaviour to be used in Unity

    public float jumpForce = 10f; // Force applied when the player jumps

    public GameObject particle; // Particle effect prefab for when the player loses

    public Rigidbody2D rb; // Rigidbody2D component for physics interactions
    public SpriteRenderer sr; // SpriteRenderer component to change player color
    private bool playStarted; // Tracks if the game has started
    public GameObject lostPrompt; // UI element shown when the player loses
    public static int score; // Current player score (shared across all Player instances)
    public static Text scoreBox; // UI element to display score (shared)
    public static bool isAlive; // Whether the player is alive (shared)
    public static int highScore; // Highest score achieved (shared)
    public Text highScoreBox; // UI element to display high score
    public Text scoreBoxPrompt; // UI element to display final score in prompt
    public GameObject highScoreCongratulate; // UI element for congratulating new high score

    public Color[] color; // Array of colors for the player
    public string[] colorName; // Array of color names for collision checks
    private int currentColor; // Index of current color

    void Start () { // Called when the scene loads
        highScore = PlayerPrefs.GetInt("score", 0); // Load saved high score from PlayerPrefs
        isAlive = true; // Player starts alive
        score = 0; // Reset score to 0
        scoreBox = GameObject.Find("ScoreBox").GetComponent<Text>(); // Find and reference score UI
        SetRandomColor(); // Set a random starting color for the player
        lostPrompt.SetActive(false); // Hide lose prompt at start
        playStarted = false; // Game hasn't started yet
    }
    
    void Update () { // Called every frame
        // If the game hasn't started yet, keep the player stationary
        if (!playStarted) {
            rb.Sleep(); // Stop physics updates to prevent accidental movement
            if (Input.GetButtonDown("Jump") || Input.GetMouseButtonDown(0)) { // Wait for jump or click to start
                rb.WakeUp(); // Reactivate physics
                rb.linearVelocity = Vector2.up * jumpForce; // Apply upward jump force
                playStarted = true; // Mark game as started
            }
        }
        // If the player is alive, allow jumping
        if (isAlive) {
            if (Input.GetButtonDown("Jump") || Input.GetMouseButtonDown(0)) { // On jump or click
                rb.linearVelocity = Vector2.up * jumpForce; // Apply upward jump force
            }
        }
    }

    void OnTriggerEnter2D (Collider2D col) { // Triggered when player collides with a trigger
        // If player collides with MainCamera trigger (falls below view), they lose
        if (col.tag == "MainCamera" && isAlive) {
            Lost(); // Trigger lose state
            return; // Exit method
        }
        if (col.tag == "Star") { // Ignore collisions with stars
            return;
        }
        // If player hits a ColorChanger, cycle to next color
        if (col.tag == "ColorChanger") {
            IncrementColor(); // Change color
            Destroy(col.gameObject); // Remove color changer object
            return; // Exit method
        }
        // If player hits wrong color, they lose
        if (col.tag != colorName[currentColor] && isAlive) {
            Lost(); // Trigger lose state
            return;
        }
    }

    // Change to next color in the sequence
    void IncrementColor() {
        currentColor = (currentColor + 1) % 4; // Cycle through colors (0–3)
        sr.color = color[currentColor]; // Apply new color to player
    }

    // Called when the player loses
    public void Lost() {
        highScoreCongratulate.SetActive(false); // Hide high score message by default
        if (score > highScore) { // If current score beats high score
            highScore = score; // Set new high score
            PlayerPrefs.SetInt("score", score); // Save it
            highScoreCongratulate.SetActive(true); // Show congratulations message
        }
        highScoreBox.text = "High Score : " + highScore; // Display high score
        scoreBoxPrompt.text = "Your score: " + score; // Display final score
        GameObject ps = Instantiate(particle, gameObject.transform.transform.position, Quaternion.identity); // Spawn lose particles
        ParticleSystem.MainModule main = ps.GetComponent<ParticleSystem>().main; // Access particle system settings
        main.startColor = color[currentColor]; // Set particle color to player's current color
        gameObject.GetComponent<SpriteRenderer>().enabled = false; // Hide player sprite
        rb.Sleep(); // Stop physics updates
        isAlive = false; // Player is now dead
        StartCoroutine(Prompt()); // Show lose prompt after delay
    }

    // Show lose prompt after a short delay
    private IEnumerator Prompt() {
        yield return new WaitForSeconds(.7f); // Wait 0.7 seconds
        lostPrompt.SetActive(true); // Show lose prompt
    }

    // Share score with external systems
    public void ShareScore() {
        ScoreSubmission.SendScore(score); // Send score for sharing
    }

    // Restart the game
    public void NewGame() {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); // Reload current scene
    }

    // Assign a random starting color to the player
    void SetRandomColor () {
        int index = Random.Range(0, 4); // Pick random index between 0–3
        switch (index) {
            case 0:
                currentColor = 0; // Set color index
                sr.color = color[currentColor]; // Apply color
                break;
            case 1:
                currentColor = 1;
                sr.color = color[currentColor];
                break;
            case 2:
                currentColor = 2;
                sr.color = color[currentColor];
                break;
            case 3:
                currentColor = 3;
                sr.color = color[currentColor];
                break;
        }
    }
}