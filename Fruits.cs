using System.Collections;
using UnityEngine;

public class Fruits : MonoBehaviour
{
    public GameObject slicedFruit;
    public GameObject fruitJuice;
    private float rotationForce = 200f;
    private Rigidbody rb;
    public PlayAudioSource _playAudioSource;


    public bool _allowLoadScene;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        _playAudioSource = GameObject.Find("FruitAudio").GetComponent<PlayAudioSource>();
        StartCoroutine(DestroyIT());      
    }

  
    void Update()
    {
        transform.Rotate(Vector2.right * Time.deltaTime * rotationForce);
    }
    private void InstantiateSlicedFruit()
    {
        GameObject instantiatedFruit =  Instantiate(slicedFruit, transform.position, transform.rotation);
        GameObject instantiatedJuice = Instantiate(fruitJuice, new Vector3(transform.position.x, transform.position.y,10), fruitJuice.transform.rotation);

        Rigidbody[] slicedRb = instantiatedFruit.transform.GetComponentsInChildren<Rigidbody>();

        foreach (Rigidbody srb in slicedRb) 
        {
            srb.AddExplosionForce(130f, transform.position, 10);
            srb.linearVelocity = rb.linearVelocity * 1.2f;
        }
        Destroy(instantiatedJuice, 3f);
        Destroy(instantiatedFruit, 3f);
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Blade")
        {
            _playAudioSource.PlayAudio();
            Destroy(gameObject);
            GameManager.Instance._countSlice = GameManager.Instance._countSlice + 1;
            GameManager.Instance._text.text = GameManager.Instance._countSlice.ToString();           
            InstantiateSlicedFruit();
        }
        if(other.tag == "Projectile")
        {
            Destroy(gameObject);
            GameManager.Instance._countSlice = GameManager.Instance._countSlice + 1;
            GameManager.Instance._text.text = GameManager.Instance._countSlice.ToString();
            InstantiateSlicedFruit();
                   
        }
       
    }
    IEnumerator DestroyIT()
    {
        yield return new WaitForSeconds(5f);
        Destroy(gameObject);
    }  
}
