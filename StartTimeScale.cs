using UnityEngine;

public class StartTimeScale : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Blade")
        {
            GameManager.Instance.StartTimeScale();
        }
      
    }
}
