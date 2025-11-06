using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTransition : MonoBehaviour
{
    public string nextSceneName = "BossBattle";
    public float transitionDelay = 0.5f;
    
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("🎯 Goal reached! Loading " + nextSceneName);
            Invoke("LoadNextScene", transitionDelay);
        }
    }
    
    void LoadNextScene()
    {
        SceneManager.LoadScene(nextSceneName);
    }
}
