using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Blade : MonoBehaviour
{
    Rigidbody rb;
    private SphereCollider sc;
    private TrailRenderer tr;
    private AudioSource _audiSource;


    public float _mousePos;
    public Vector3 _firstPosMouse;
    public Vector3 _endPosMouse;

    public List<GameObject> _particleList = new List<GameObject>();
    public GameObject _healling;
    public Timer _timer;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        sc = GetComponent<SphereCollider>();
        tr = GetComponent<TrailRenderer>();
        _audiSource = GetComponent<AudioSource>();
        _healling.SetActive(false);
        foreach (var p in _particleList)
        {
            p.gameObject.SetActive(false);
        }
    }

    void Update()
    {
        if (Input.GetMouseButton(0))
        {
            tr.enabled = true;
            sc.enabled = true;      
            _firstPosMouse = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        }
        if(Input.GetMouseButtonUp(0))
        {
            tr.enabled = false;
            sc.enabled = false;
            _endPosMouse = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        }
        BladeFollowMouse();
    }
    private void BladeFollowMouse()
    {
        Vector3 mousePos = Input.mousePosition;
        mousePos.z = _mousePos;
        rb.position = Camera.main.ScreenToWorldPoint(mousePos);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Menu")
        {
            _audiSource.Play();
        }
        if(other.tag == "Fruit")
        {
            StartCoroutine(SpawnSlash(other));
            
        }
        if(other.tag == "Healing")
        {
            StartCoroutine(SpawnHealing(other));
        }
    }
    IEnumerator SpawnSlash(Collider fruit)
    {
        var _particleSystem = _particleList[Random.Range(0, _particleList.Count)];
        GameObject slashEffect = Instantiate(_particleSystem.gameObject);
        var targetTrans = new Vector3(fruit.transform.position.x, fruit.transform.position.y, fruit.transform.position.z + 2);
        slashEffect.transform.position = targetTrans;
        var ranEuler = Random.Range(0f, 180f);
        var _euler = Quaternion.Euler(slashEffect.transform.rotation.x, slashEffect.transform.rotation.y, ranEuler);
        slashEffect.transform.rotation = _euler;
        slashEffect.gameObject.SetActive(true);
        slashEffect.GetComponentInChildren<ParticleSystem>().Play();
        yield return new WaitForSeconds(0.2f);
        Destroy(slashEffect);
    }
    IEnumerator SpawnHealing(Collider fruit)
    {
        GameObject heallingObject  = Instantiate(_healling.gameObject);
        heallingObject.transform.position = new Vector3(fruit.transform.position.x, fruit.transform.position.y, fruit.transform.position.z + 2);
        heallingObject.gameObject.SetActive(true);
        _timer.AddTime(5);
        GameManager.Instance._health += 0.5f;
        GameManager.Instance._imageHealth.fillAmount = GameManager.Instance._health / 10f;
        if (GameManager.Instance._health >= 10)
        {
            GameManager.Instance._health = 10;
        }
        heallingObject.GetComponentInChildren<ParticleSystem>().Play();       
        yield return new WaitForSeconds(1f);
        Destroy(heallingObject);
    }
}
