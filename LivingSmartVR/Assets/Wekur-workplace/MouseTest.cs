using UnityEngine;
using UnityEngine.InputSystem;
public class MouseTest : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [Header("Target for Aiming")]
    [SerializeField] GameObject controller; 
    [SerializeField] GameObject placing; 
    [SerializeField] LayerMask targetLayer; 


    [Header("VR/mouse settings")]
    [SerializeField] bool vrMode; 
    [SerializeField] bool mouseMode; 



    private Ray lastHit;    
    private InputAction forward; 

    void Start()
    {
        if (vrMode)
        {
        // init vr controls   
        }
        else if(mouseMode)
        {
        //no init vr controls
        }
        else
        {
            Debug.Log("no controlling mode set"); 
        }
    }

    void Update()
    {

        doMouseCheck(); 

    }

    void doMouseCheck()
    {
         if(Keyboard.current.wKey.isPressed)
        {
            RaycastHit hit;
            Vector3 mouse = Mouse.current.position.ReadValue();
            Ray ray = Camera.main.ScreenPointToRay(mouse);
            Vector3 mousePos = Camera.main.ScreenToWorldPoint(mouse);

            
            if (Physics.Raycast(ray.origin, ray.direction * 1000, out hit, Mathf.Infinity, targetLayer))
            {
                print("Found an object - distance: " + hit.distance);
                GameObject found = hit.collider.gameObject;    
                lastHit = ray;             
                Debug.Log(mouse + "(" + mousePos + ") - | " + transform.position);
                Debug.DrawRay(ray.origin, ray.direction * 10, Color.yellow);
            }
            else
            {
                Debug.DrawRay(ray.origin, ray.direction * 10, Color.yellow);
                Debug.Log("no hit");
                Debug.DrawRay(lastHit.origin, lastHit.direction * 10, Color.red);
            }
                

        }

        void doVrCheck()
        {
            
        }
    }
}

