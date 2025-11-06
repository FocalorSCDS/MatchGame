using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using TMPro;

public class TransitionSceneLoader : MonoBehaviour
{
    public static string nextSceneName = "BossBattle"; // Scene to load after transition
    
    public float waitTime = 2.5f; // How long to show this screen
    public TextMeshProUGUI countdownText; // Optional countdown display
    
    void Start()
    {
        StartCoroutine(LoadNextSceneAfterDelay());
    }
    
    IEnumerator LoadNextSceneAfterDelay()
    {
        float timeRemaining = waitTime;
        
        // Optional countdown
        while (timeRemaining > 0)
        {
            if (countdownText != null)
            {
                countdownText.text = $"Next level in {timeRemaining:F1}s...";
            }
            
            timeRemaining -= Time.deltaTime;
            yield return null;
        }
        
        // Load next scene directly
        SceneManager.LoadScene(nextSceneName);
    }
    
    void Update()
    {
        // Optional: Press any key to skip
        if (Input.anyKeyDown)
        {
            StopAllCoroutines();
            SceneManager.LoadScene(nextSceneName);
        }
    }
}