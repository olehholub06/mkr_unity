using UnityEngine;
using UnityEngine.InputSystem; 

[RequireComponent(typeof(Rigidbody))]
public class DartThrower : MonoBehaviour
{
    [Header("Налаштування кидка")]
    public float throwForce = 20f;

    private Rigidbody rb;
    private bool hasBeenThrown = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;
    }

    void Update()
    {
        
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame && !hasBeenThrown)
        {
            ThrowDart();
        }
    }

    void ThrowDart()
    {
        hasBeenThrown = true;
        rb.isKinematic = false;
        rb.AddForce(transform.forward * throwForce, ForceMode.Impulse);
    }
}