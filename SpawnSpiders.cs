using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class SpawnSpiders : MonoBehaviour
{
    public GameObject _p1;
    public GameObject _p2;
    public GameObject _p3;
    public GameObject _p4;
    public GameObject _spider;

    void Start()
    {
        StartCoroutine(StartSpawn());
    }


    void Update()
    {

    }
    IEnumerator StartSpawn()
    {
        while(true)
        {
            StartCoroutine(SpawnSpider());
            yield return new WaitForSeconds(5);
        }
    }
    IEnumerator SpawnSpider()
    {
        yield return new WaitForSeconds(10);
        var ran = Random.Range(0, 2);
        if(ran == 0)
        {
            var posY = Random.Range(_p1.transform.position.y,_p2.transform.position.y);
            var spiderObject = Instantiate(_spider, new Vector3(_p1.transform.position.x, posY, 0), Quaternion.Euler(new Vector3(-90,0,0)));
            spiderObject.SetActive(true);
            spiderObject.gameObject.transform.SetParent(transform);
        }
        else
        {
            var posY = Random.Range(_p3.transform.position.y, _p4.transform.position.y);
            var spiderObject = Instantiate(_spider, new Vector3(_p1.transform.position.x, posY, 0), Quaternion.Euler(new Vector3(-90, 0, 0)));
            spiderObject.SetActive(true);
            spiderObject.gameObject.transform.SetParent(transform);
        }
        yield return null;
     }
}
