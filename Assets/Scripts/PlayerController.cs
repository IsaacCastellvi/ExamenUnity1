using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed;
    public float speedRotation;
    public Transform target;
    private InputSystem_Actions inputs;

    private RaycastHit hit;

    public LayerMask mask;

    public float LookAtSensitivity = 1.0f;

    private Rigidbody rb;
    Vector2 PlayerInput = Vector2.zero;

    private void OnEnable()
    {
        inputs = new InputSystem_Actions();
        inputs.Enable();
    }

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
    }
    void Update()
    {        
        PlayerInput = inputs.Player.Move.ReadValue<Vector2>();

        float ax = PlayerInput.x * speed * Time.deltaTime;
        float ay = PlayerInput.y * speed * Time.deltaTime;
        Vector3 Additive = new Vector3(ax, 0, ay);

        rb.linearVelocity += Additive;

        if(Physics.SphereCast(transform.position,300,Vector3.forward,out RaycastHit hit, 300))
        {
            Debug.Log("Hit");
        }
        else
        {
            Debug.Log("No Hit");
        }

        if (Physics.SphereCast(transform.position, 60, transform.forward, out hit, 10))
        {
            Debug.Log("Hit");
        }
        else
        {
            Debug.Log("No Hitsad");
        }

        /*look at dir 
        transform.localEulerAngles = new Vector3(
            transform.localEulerAngles.x,
            Mathf.LerpAngle(transform.localEulerAngles.y, target.transform.localEulerAngles.y, speedRotation * Time.deltaTime),
            transform.localEulerAngles.z);
        */

        transform.LookAt(target.position);





    }
}
