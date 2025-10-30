using UnityEngine;

public class PickUpController : MonoBehaviour
{
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("Item picked up!");
            Destroy(gameObject);
        }
    }
}
