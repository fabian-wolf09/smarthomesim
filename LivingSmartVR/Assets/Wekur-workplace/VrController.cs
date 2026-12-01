using UnityEngine;
using UnityEngine.InputSystem;

public class VrController : MonoBehaviour
{
    Vector3 start;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        start = this.transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 mouse = Mouse.current.position.ReadValue();
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(mouse);
        this.transform.position = start + 2*mousePos.normalized; 
        this.transform.Rotate(mousePos); 
    }

    void OnMouseDrag()
    {
        
    }
}
