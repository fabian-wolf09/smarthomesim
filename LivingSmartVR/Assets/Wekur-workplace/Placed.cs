using UnityEngine;
using System.Collections;

public class Placed : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
  

    void Start()
    {
        StartCoroutine(AfterSpawnRoutine(this.gameObject.GetComponent<Rigidbody>(), 0.3f));
    }

    private IEnumerator AfterSpawnRoutine(Component deletable, float delay)
    {
        yield return new WaitForSeconds(delay);

        // Runs after the delay; check null in case the object was destroyed early
        if (deletable != null)
        {
            Destroy(deletable);
        }
    }

}
