using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class GrenadeController : MonoBehaviour
{
    Rigidbody rb;
    public LayerMask mask;
    public float launchForce;
    public float timer;
    public float radius;
    public float explosionForce;
    public GameObject particles;

    private Rigidbody Rigidbody;

    


    private InputSystem_Actions input;
    void Start()
    {
        Rigidbody = GetComponent<Rigidbody>();

        StartCoroutine(LifeTime());
        Rigidbody.AddTorque(Random.Range(-100, 100), Random.Range(-100, 100), Random.Range(-100, 100));
        Rigidbody.AddForce(transform.forward * launchForce, ForceMode.Impulse);

    }

    IEnumerator LifeTime()
    {
        yield return new WaitForSeconds(timer);
        Destroy(gameObject);
        //Kill enemies in radius
    }




}
