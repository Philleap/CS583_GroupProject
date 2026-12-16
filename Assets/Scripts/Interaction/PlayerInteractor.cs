using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerInteractor : MonoBehaviour
{
    [SerializeField] private Camera playerCamera; 
    [SerializeField] private float interactDistance = 3f;
    [SerializeField] private LayerMask interactMask = ~0;
    [SerializeField] private Key interactKey = Key.F;
    [SerializeField] private Key throwKey = Key.None; 
    private Interactable current;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (playerCamera == null) playerCamera = Camera.main;
    }
    private void OnDisable()
    {
        current = null;
        if (Carryable.Held != null) {
            Carryable.Held.Drop();
        }
    }
    public void SetInputEnabled(bool value) => enabled = value;
    private bool IsPaused => Time.timeScale == 0f;
    void Update()
    {
        if (IsPaused || playerCamera == null)
        {
            current = null;
            return;
        }
        if (Carryable.Held != null)
            {
                current = null;
                if (WasPressed(interactKey))
                    Carryable.Held.Drop();
                else if (WasPressed(throwKey))
                    Carryable.Held.Throw(playerCamera.transform.forward);
                return;
            }

            FindInteractable();

            if (current != null && WasPressed(interactKey))
                current.Interact(gameObject);
        }
    private void FindInteractable()
    {
        current = null;
        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
        float distance = interactDistance + Vector3.Distance(playerCamera.transform.position, transform.position);
        RaycastHit[] hits = Physics.RaycastAll(ray, distance, interactMask, QueryTriggerInteraction.Ignore);
        System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));
         foreach (RaycastHit hit in hits)
        {
            if (hit.collider.transform.IsChildOf(transform)) continue;

            current = hit.collider.GetComponentInParent<Interactable>();
            return;
    }
    }
    private static bool WasPressed(Key key)
    {
        return key != Key.None
            && Keyboard.current != null
            && Keyboard.current[key].wasPressedThisFrame;
    }
    public string CurrentPrompt => enabled && current != null ? current.GetPrompt(interactKey.ToString()) : null;

     private void OnGUI()
    {
        string prompt = CurrentPrompt;
        if (string.IsNullOrEmpty(prompt)) {
        return;
    }
        var style = new GUIStyle(GUI.skin.label) { fontSize = 22, alignment = TextAnchor.MiddleCenter };
        GUI.Label(new Rect(0, Screen.height * 0.6f, Screen.width, 40), prompt, style);
    }
}

