using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class RaycastGun : MonoBehaviour
{
    public LineRenderer line;
    public float lineFadeSpeed;
    public LayerMask mask;
    public InputSystem_Actions inputs;
    public float knockbackForce = 10;


    int Enemy, Cube;

    private RaycastHit hit;

    void OnEnable()
    {
        inputs = new InputSystem_Actions();
        inputs.Enable();
        inputs.Player.Attack.performed += Shoot;

        Enemy = LayerMask.NameToLayer("Enemy");
        Cube = LayerMask.NameToLayer("Cube");
    }
    void Update()
    {
        line.startColor = new Color(line.startColor.r, line.startColor.g, line.startColor.b, line.startColor.a - Time.deltaTime * lineFadeSpeed);
        line.endColor = new Color(line.endColor.r, line.endColor.g, line.endColor.b, line.endColor.a - Time.deltaTime * lineFadeSpeed);

    }

    private void Shoot(InputAction.CallbackContext ctx) 
    {
        Debug.Log("Shoot");

        if (Physics.Raycast(line.transform.position, line.transform.forward, out hit, 300, mask))
        {
            Debug.LogWarning("Hit " + hit.collider.name);
            Rigidbody rb = hit.collider.gameObject.GetComponent<Rigidbody>();
            if (hit.collider.gameObject.layer == Enemy)
            {
                hit.collider.GetComponent<EnemyController>().Kill();
            }
            else if (rb)
            {
                hit.collider.GetComponent<Rigidbody>().AddForce(-hit.normal * knockbackForce, ForceMode.Impulse);
            }

        }
        else
        {
            Debug.LogWarning("No Hit");
        }
        line.startColor = new Color(line.startColor.r, line.startColor.g, line.startColor.b, 1);
        line.endColor = new Color(line.endColor.r, line.endColor.g, line.endColor.b, 1);

        line.SetPosition(0, transform.position);
        line.SetPosition(1, transform.position + transform.forward * 1000);

    }
}
