using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Windows;

public class GrenadeLauncher : MonoBehaviour
{
    public GameObject grenade;

    public GrenadeController grenadeController;

    public InputSystem_Actions input;

    void Update()
    {
        if (InputManager.input.Player.Interact.WasPressedThisFrame())
        {
            Instantiate(grenade, transform.position, transform.rotation);
        }
    }

    void OnEnable()
    {
        input = new InputSystem_Actions();
        input.Enable();
        //interact no lo pilla ns pq );
        input.Player.Attack.performed += Launch;
    }


    private void Launch(InputAction.CallbackContext ctx)
    {
        Debug.LogWarning("Launch");
        GrenadeController grenadeController = Instantiate(grenade, transform.position, transform.rotation).GetComponent<GrenadeController>();

    }
}
