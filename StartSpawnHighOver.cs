using System.Collections;
using UnityEngine;

public class StartSpawnHighOver : MonoBehaviour
{
    public float _intervalToSpawn;  
    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag("Blade"))
        {
            GameManager.Instance.StartSpawnRateTimer();
        }        
    }
   
    
}
