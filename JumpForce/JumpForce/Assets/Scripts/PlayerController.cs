using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerController : MonoBehaviour
{
    private Rigidbody playerRb;
    public InputAction jumpaction;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        playerRb = GetComponent<Rigidbody>();
        

        jumpaction.Enable();    
    }

    // Update is called once per frame
    void Update()
    {
       if (jumpaction.triggered)
        {
            playerRb.AddForce(Vector3.up * 10, ForceMode.Impulse);
        } 
    }
}
