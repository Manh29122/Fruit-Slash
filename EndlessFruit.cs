using UnityEngine;

public class EndlessFruit : MonoBehaviour
{
    public PlayAudioSource _playAudioSource;
    public GameObject slicedFruit;
    void Start()
    {
        _playAudioSource = GameObject.Find("FruitAudio").GetComponent<PlayAudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Blade")
        {
            _playAudioSource.PlayAudio();
            GameManager.Instance._countSlice = GameManager.Instance._countSlice + 1;
            GameManager.Instance._text.text = GameManager.Instance._countSlice.ToString();
            InstantiateSlicedFruit();
        }       
    }
    private void InstantiateSlicedFruit()
    {
        GameObject instantiatedFruit = Instantiate(slicedFruit, transform.position, transform.rotation);


        Rigidbody[] slicedRb = instantiatedFruit.transform.GetComponentsInChildren<Rigidbody>();

        foreach (Rigidbody srb in slicedRb)
        {
            srb.AddExplosionForce(130f, transform.position, 10);
            srb.linearVelocity = new Vector3(Random.Range(1,10), Random.Range(1, 10), Random.Range(1, 10)) * 1.2f;
        }
        Destroy(instantiatedFruit, 2f);
    }
}
