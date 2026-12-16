using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]   
public class Carryable : MonoBehaviour, Interactable
{
    public static Carryable Held { get; private set; }

    [SerializeField] private string displayName = "";    
    [SerializeField] private float holdDistance = 1.5f;  
    [SerializeField] private float holdHeight = 1.2f;    
    [SerializeField] private float followSpeed = 15f;
    [SerializeField] private float maxDistance = 3f;     
    [SerializeField] private float throwForce = 10f;
    [SerializeField] private float heldDamping = 10f;    
    private Rigidbody rb;
    private Collider[] myColliders;
    private Transform player;
    private Collider playerCollider;
    private Camera cam;
    private bool savedUseGravity;
    private bool savedIsKinematic;
    private float savedLinearDamping;
    private float savedAngularDamping;
    private RigidbodyInterpolation savedInterpolation;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        myColliders = GetComponentsInChildren<Collider>();
    }

    public string GetPrompt(string keyName)
    {
        string label = string.IsNullOrEmpty(displayName) ? name : displayName;
        return $"Press {keyName} to pick up {label}";
    }
        public void Interact(GameObject interactor)
    {
        if (Held != null) return; 

        player = interactor.transform;
        playerCollider = interactor.GetComponent<Collider>(); 
        cam = Camera.main;

        savedUseGravity = rb.useGravity;
        savedIsKinematic = rb.isKinematic;
        savedLinearDamping = rb.linearDamping;
        savedAngularDamping = rb.angularDamping;
        savedInterpolation = rb.interpolation;

        SetPlayerCollision(ignore: true);

        rb.isKinematic = false; 
        rb.useGravity = false;
        rb.linearDamping = heldDamping;
        rb.angularDamping = heldDamping;
        rb.interpolation = RigidbodyInterpolation.Interpolate;

        Held = this;
    }
    private void FixedUpdate()
    {
        if (Held != this) return;

        if (player == null || !player.gameObject.activeInHierarchy)
        {
            Drop();
            return;
        }

        Vector3 forward = cam != null ? cam.transform.forward : player.forward;
        Vector3 target = player.position + Vector3.up * holdHeight + forward * holdDistance;
        Vector3 toTarget = target - rb.position;

        if (toTarget.magnitude > maxDistance)
        {
            Drop(); 
            return;
        }

        rb.linearVelocity = toTarget * followSpeed;
    }

    private void OnDisable()
    {
        if (Held == this) Drop();
    }
    public void Drop()
    {
        if (Held != this) return;
        Held = null;

        SetPlayerCollision(ignore: false);

        if (rb != null)
        {
            rb.useGravity = savedUseGravity;
            rb.linearDamping = savedLinearDamping;
            rb.angularDamping = savedAngularDamping;
            rb.interpolation = savedInterpolation;
            if (savedIsKinematic) rb.linearVelocity = Vector3.zero;
            rb.isKinematic = savedIsKinematic;
        }

        player = null;
        playerCollider = null;
    }

    public void Throw(Vector3 direction)
    {
        if (Held != this) return;
        Drop();
        if (rb.isKinematic) return; 
        rb.linearVelocity = Vector3.zero;
        rb.AddForce(direction.normalized * throwForce, ForceMode.VelocityChange);
    }

    private void SetPlayerCollision(bool ignore)
    {
        if (playerCollider == null || !IsActive(playerCollider)) return;
        foreach (var c in myColliders)
        {
            
            if (c != null && IsActive(c))
                Physics.IgnoreCollision(c, playerCollider, ignore);
        }
    }

    private static bool IsActive(Collider c)
    {
        return c.enabled && c.gameObject.activeInHierarchy;
    }
}
