using UnityEngine;

public class QuitGame : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Blade"))
        {
            Application.Quit();
            Debug.Log("Game Quit!");
        }
    }
}
