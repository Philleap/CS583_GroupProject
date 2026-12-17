using UnityEngine;


public class Door : MonoBehaviour, Interactable
{
   [SerializeField]  private float openAngle = 90f;      
   [SerializeField] private float speed = 180f;          
   [SerializeField] private bool openAwayFromPlayer = true;
   [SerializeField] private KeyLock doorLock = new KeyLock();

    private bool isOpen;
    private Quaternion closedRotation;
    private Quaternion targetRotation;

    private void Awake()
    {
        closedRotation = transform.localRotation;
        targetRotation = closedRotation;
    }

    private void Update()
    {
        transform.localRotation = Quaternion.RotateTowards(
            transform.localRotation, targetRotation, speed * Time.deltaTime);
    }

    public string GetPrompt(string keyName)
    {
        string lockPrompt = doorLock.GetPrompt(keyName);
        if (lockPrompt != null) return lockPrompt;
        return isOpen ? $"Press {keyName} to close" : $"Press {keyName} to open";
    }

    public void Interact(GameObject interactor)
    {
        if (!doorLock.TryUnlock(interactor)) return;

        isOpen = !isOpen;

        if (!isOpen)
        {
            targetRotation = closedRotation;
            return;
        }

        float angle = openAngle;
        if (openAwayFromPlayer && interactor != null)
        {
            
            Vector3 toPlayer = interactor.transform.position - transform.position;
            if (Vector3.Dot(transform.forward, toPlayer) > 0f)
                angle = -openAngle;
        }

        targetRotation = closedRotation * Quaternion.Euler(0f, angle, 0f);
    }

    // Other scripts (switches, triggers) can call this to lock/unlock the door
    public void SetLocked(bool locked) => doorLock.isLocked = locked;
    public bool IsLocked => doorLock.isLocked;
    
}
