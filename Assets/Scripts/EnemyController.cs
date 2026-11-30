using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class EnemyController : MonoBehaviour
{
    public float speedRotation;
    public float stoppingDistance;
    public Transform player;

    public Rigidbody MainRigidbody;
    public Animator animator;
    public Collider Collider;
    public Rigidbody SkeletonRigidbody;

    public float Velocity = 0.01f;


    private float distance;

    private void Start()
    {
        //Kill();
        if (player == null)
        {
            player = FINDPLAYER.FindPlayer();
        }
    }
    private void Update()
    {
        transform.LookAt(player);


        distance = transform.position.x - player.position.x;
        Vector3 direction = transform.position - player.position;

        if (distance >= 3) transform.position = Vector3.MoveTowards(transform.position, player.transform.position, 0.03f);
        //else transform.position = math.lerp(transform.position, player.position, Velocity);


        //only y TODO ADSDASDAS
        //gameObject.transform.localEulerAngles = new Vector3(
        //gameObject.transform.localEulerAngles.x,
        //0,
        //Mathf.LerpAngle(gameObject.transform.localEulerAngles.y,target.transform.localEulerAngles.y, speedRotation * Time.deltaTime),
        //gameObject.transform.localEulerAngles.z);

    }

    public void Kill()
    {
        MainRigidbody.isKinematic = true;
        animator.enabled = false;
        Collider.enabled = false;
        SkeletonRigidbody.isKinematic = false;
        this.enabled = false;

    }
}

public class FINDPLAYER
{
    public static Transform FindPlayer()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            return player.transform;
        }
        else
        {
            Debug.LogWarning("Player not found in the scene.");
            return null;
        }
    }
}