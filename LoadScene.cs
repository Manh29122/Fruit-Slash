using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Rigidbody))]
public class LoadScene : MonoBehaviour
{
    public GameObject slicedFruit;
    public string SceneName; 
   
    Rigidbody rb;
    private void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void LoadSceneByName()
    {
        SceneManager.LoadScene(SceneName);
    }

    // Chuyển Scene bằng chỉ số (nhanh và chính xác)
    public void LoadSceneByIndex(int sceneIndex)
    {
        SceneManager.LoadScene(sceneIndex);
    }

    // Load lại Scene hiện tại (dùng khi Game Over)
    public void ReloadCurrentScene()
    {
        int currentIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentIndex);
    }
    private void OnTriggerEnter(Collider other)
    {

        if (other.tag == "Blade")
        {
            Debug.Log("Load Scence");
            StartCoroutine(InstantiateSlicedFruit());
            
        }
    }
   
    private IEnumerator InstantiateSlicedFruit()
    {
        GameObject instantiatedFruit = Instantiate(slicedFruit, transform.position, transform.rotation);

        Rigidbody[] slicedRb = instantiatedFruit.transform.GetComponentsInChildren<Rigidbody>();

        foreach (Rigidbody srb in slicedRb)
        {
            srb.AddExplosionForce(130f, transform.position, 10);
            srb.linearVelocity = new Vector3(2,2,-2) * 1.2f;
        }
        Destroy(instantiatedFruit, 5f);
        gameObject.GetComponent<MeshRenderer>().enabled = false;
        yield return new WaitForSeconds(0.5f);
        LoadSceneByName();
    }
}
