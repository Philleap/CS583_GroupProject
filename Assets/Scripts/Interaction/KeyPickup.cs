using UnityEngine;

[DisallowMultipleComponent]
public class KeyPickup : MonoBehaviour, Interactable
{
    [SerializeField] private string keyId = "RedKeycard";
    [SerializeField] private string displayName = "Red Keycard";

    private bool collected;

    public string GetPrompt(string keyName) =>
        $"Press {keyName} to pick up {displayName}";

    public void Interact(GameObject interactor)
    {
        if (collected ||
            interactor == null ||
            string.IsNullOrWhiteSpace(keyId) ||
            Time.timeScale <= 0f)
        {
            return;
        }

        var player = interactor.GetComponentInParent<PlayerInteractor>();

        if (player == null ||
            !player.isActiveAndEnabled ||
            player.HasKey(keyId))
        {
            return;
        }

        collected = true;
        player.AddKey(keyId);
        Destroy(gameObject);
    }
}