using System.Collections;
using UnityEngine;

public class SpawnProjectile : MonoBehaviour
{
    public GameObject _projectile;

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Blade")
        {
            Destroy(gameObject);
            GameManager.Instance._countSlice = GameManager.Instance._countSlice + 1;
            GameManager.Instance._text.text = GameManager.Instance._countSlice.ToString();
            StartCoroutine(EnableProjectile());
        }       
    }
    IEnumerator EnableProjectile()
    {
        GameObject projectile = Instantiate(_projectile, transform.position, _projectile.transform.rotation);
        yield return new WaitForSeconds(7f);
        Destroy(projectile);
    }
}
