using UnityEngine;
using UnityEngine.SceneManagement; // Optional for multiple levels

public class Door : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            Debug.Log("You Win!");
            // SceneManager.LoadScene("NextLevel"); // Optional for multiple levels
        }
    }
}
