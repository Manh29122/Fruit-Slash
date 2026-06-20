using UnityEngine;


public class BombScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private float rotationForce = 200f;
    public ParticleSystem explosionParticle;
    public CameraShake _cameraShake;
    public PlayAudioSource _audioSource;
    
    void Start()
    {
        transform.rotation = Random.rotation;
        _cameraShake = GameObject.FindAnyObjectByType<CameraShake>();
        _audioSource = GameObject.Find("BombAudio").GetComponent<PlayAudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        //transform.Rotate(Vector2.right * Time.deltaTime * rotationForce);
    }
    private void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Blade")
        {
            _audioSource.PlayAudio();
            Destroy(gameObject);
            _cameraShake.Shake(0.2f,0.5f);
            GameManager.Instance._health -= 2;
                
            if(GameManager.Instance._health <=0)
            {
                GameManager.Instance._health = 0;
                GameManager.Instance._imageHealth.fillAmount = GameManager.Instance._health / 10f;
                GameManager.Instance._isGameOver = true;
                return;
            }
            GameManager.Instance._imageHealth.fillAmount = GameManager.Instance._health / 10f;
            ParticleSystem ob = Instantiate(explosionParticle,transform.position,explosionParticle.transform.rotation);
            Destroy(ob.gameObject, 1.5f);
        }
    }
    
}
