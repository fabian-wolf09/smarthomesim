using UnityEngine;

public class PlacementGUI : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    GameObject tablet; 
    void Start()
    {
        tablet = GameObject.Find("Tablet"); 
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
