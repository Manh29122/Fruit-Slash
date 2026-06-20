using System.Collections;
using UnityEngine;

public class SpawnObjects : MonoBehaviour
{
    public GameObject[] objects;
    public float left;
    public float right;

    [Tooltip("Enable spawn object in random mode")]
    public bool _enableSpawnRandom;

    [Tooltip("Enable spawn object in graph mode")]
    public bool _enableSpawnGraph;

    [Header("Parameters: Sin(Ax + B)")]
    public float A = 2.0f;          // Tần số (Frequency)
    public float B = 0.0f;          // Độ lệch pha (Phase Shift)
    public float magnitude = 1.0f;  // Biên độ (Độ cao của sóng)

    public float forwardSpeed = 3.0f;
    private Vector3 startPos;


    void Start()
    {
        StartCoroutine(SpawnRandomObject());
        //StartCoroutine(SpawnObjectFromGraph());
    }
    //private IEnumerator SpawnObjectFromGraph()
    //{
    //    yield return new WaitForSeconds(1);
    //    while (true)
    //    {

    //        InstantiateGraphObject();
    //        var randomrepeatrate = GameManager.Instance.RandomRepeatRate();
    //        yield return new WaitForSeconds(0.2f);
    //    }


    //}
    //private void InstantiateGraphObject()
    //{
    //    if (_enableSpawnGraph == false) return;
    //    int objectIndex = Random.Range(0, objects.Length);
    //    GameObject obj = Instantiate(objects[objectIndex], transform.position, objects[objectIndex].transform.rotation);
    //    if ((GameManager.Instance._enableSpawnHighOver == true || GameManager.Instance._enableTimeScale == true) && (obj.name.Contains("Dragon") || obj.name.Contains("Bomb") || obj.name.Contains("Pineapple")))
    //    {
    //        Destroy(obj);
    //        return;
    //    }
    //    if (GameManager.Instance._enableDragonObject == false && obj.name.Contains("Dragon"))
    //    {
    //        Destroy(obj);
    //        return;
    //    }
    //    if (GameManager.Instance._enablePineapple == false && obj.name.Contains("Pineapple"))
    //    {
    //        Destroy(obj);
    //        return;
    //    }
    //    var _currentObject =  obj.GetComponent<Rigidbody>().useGravity = false;
    //    var _moveObject = obj.AddComponent<MoveFollowGraph>();
    //    _moveObject.A = A;
    //    _moveObject.B = B;
    //    _moveObject.magnitude = magnitude;
    //    _moveObject.forwardSpeed = forwardSpeed;
        
    //}

    public float CalculateSin(float frequency, float time, float phase, float amp)
    {
        return Mathf.Sin(frequency * time + phase) * amp;
    }


    private IEnumerator SpawnRandomObject()
    {
        yield return new WaitForSeconds(1);
        while (true)
        {
           
            InstantiateRandomObject();
            var randomrepeatrate = GameManager.Instance.RandomRepeatRate();
            yield return new WaitForSeconds(randomrepeatrate);
        }
    }

    private void InstantiateRandomObject()
    {
        if (GameManager.Instance._isGameOver == true) return;
        if (GameManager.Instance._isTimeOut == true) return;
        if(GameManager.Instance._isPaused == true) return;
        if (RewardedAdManager.Instance._isStart == false) return;
        if (_enableSpawnRandom == false) return ;
        int objectIndex = Random.Range(0, objects.Length);
        GameObject obj = Instantiate(objects[objectIndex], transform.position, objects[objectIndex].transform.rotation);
        if((GameManager.Instance._enableSpawnHighOver == true || GameManager.Instance._enableTimeScale == true) && (obj.name.Contains("Dragon") || obj.name.Contains("Bomb") || obj.name.Contains("Pineapple")))
        {
            Destroy(obj);
            return;         
        }    
        if(GameManager.Instance._enableDragonObject == false && obj.name.Contains("Dragon") )
        {
            Destroy(obj);
            return;
        }
        if (GameManager.Instance._enablePineapple == false && obj.name.Contains("Pineapple"))
        {
            Destroy(obj);
            return;
        }
        obj.GetComponent<Rigidbody>().AddForce(RandomVector() * RandomForce(), ForceMode.Impulse);
        obj.transform.rotation = Random.rotation;
        Destroy(obj, 3f);
    }
    private float RandomForce()
    {
        float force = Random.Range(14f, 16f);
        return force;
    }
    
    private Vector2 RandomVector()
    {
        Vector2 moveDirection = new Vector2(Random.Range(left, right), 1).normalized;
        return moveDirection;
    }
}
