using UnityEngine;
using UnityEngine.InputSystem;


// E = pick up / drop, Left Mouse = throw.
[RequireComponent(typeof(Rigidbody))]
public class Carryable : MonoBehaviour, Interactable
{
    // The object currently being carried (only one at a time)
    public static Carryable Held { get; private set; }

    [SerializeField] private float holdDistance = 1.5f;   
    [SerializeField] private float holdHeight = 1.2f;     
    [SerializeField] private float followSpeed = 15f;
    [SerializeField] private float maxDistance = 3f;      
    [SerializeField] private float throwForce = 10f;
    private Rigidbody rb;
    private Transform player;
    private Collider playerCollider;
    private Collider myCollider;
    private Camera cam;
    private int pickedUpFrame;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        myCollider = GetComponent<Collider>();
        if (myCollider == null) myCollider = GetComponentInChildren<Collider>();
    }

    public string GetPrompt() => Held == this ? "" : $"Press E to pick up {name}";

    public void Interact(GameObject interactor)
    {
        if (Held != null) return; 

        player = interactor.transform;
        playerCollider = interactor.GetComponent<Collider>(); 
        cam = Camera.main;

        if (playerCollider != null && myCollider != null)
            Physics.IgnoreCollision(myCollider, playerCollider, true);

        rb.useGravity = false;
        rb.linearDamping = 10f;
        rb.angularDamping = 10f;
        rb.interpolation = RigidbodyInterpolation.Interpolate;

        Held = this;
        pickedUpFrame = Time.frameCount;
    }

    private void Update()
    {
        if (Held != this) return;
        if (Time.frameCount == pickedUpFrame) return; 

        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
            Drop();
        else if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            Throw();
    }

    private void FixedUpdate()
    {
        if (Held != this) return;

        Vector3 forward = cam != null ? cam.transform.forward : player.forward;
        Vector3 target = player.position + Vector3.up * holdHeight + forward * holdDistance;
        Vector3 toTarget = target - rb.position;

        if (toTarget.magnitude > maxDistance)
        {
            Drop(); // got stuck behind a wall
            return;
        }

        
        rb.linearVelocity = toTarget * followSpeed;
    }

    public void Drop()
    {
        if (Held != this) return;

        if (playerCollider != null && myCollider != null)
            Physics.IgnoreCollision(myCollider, playerCollider, false);

        rb.useGravity = true;
        rb.linearDamping = 0f;
        rb.angularDamping = 0.05f;
        Held = null;
    }

    private void Throw()
    {
        Vector3 dir = cam != null ? cam.transform.forward : player.forward;
        Drop();
        rb.linearVelocity = Vector3.zero;
        rb.AddForce(dir * throwForce, ForceMode.VelocityChange);
    }
}