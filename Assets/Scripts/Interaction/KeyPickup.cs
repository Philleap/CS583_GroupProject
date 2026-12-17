using UnityEngine;

public class KeyPickup : MonoBehaviour, Interactable
{
    [SerializeField] private string keyId = "RedKeycard";       
    [SerializeField] private string displayName = "Red Keycard";  

    public string GetPrompt(string keyName) => $"Press {keyName} to pick up {displayName}";

    public void Interact(GameObject interactor)
    {
        var player = interactor.GetComponentInParent<PlayerInteractor>();
        if (player == null) return;

        player.AddKey(keyId);
        Destroy(gameObject);
    }
}