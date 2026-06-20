using System.Collections.Generic;
using UnityEngine;

public class OpenAndClosePause : MonoBehaviour
{
    public List<GameObject> _listPause = new List<GameObject>();
    public GameObject _fruitEndless;
   
    public AudioSource _audioSource;
    private void Start()
    {
        _audioSource = GetComponent<AudioSource>();
    }
    public void Open()
    {
        foreach (GameObject go in _listPause)
        {
            _audioSource.Play();
            go.SetActive(true);
            _fruitEndless.SetActive(false);
        }
    }
    public void Close()
    {
        foreach (GameObject go in _listPause)
        {
            _audioSource.Play();
            go.SetActive(false);
            _fruitEndless.SetActive(true);
        }
    }
}
