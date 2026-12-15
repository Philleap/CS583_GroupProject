public interface Interactable
{
    // Text shown to the player, e.g. "Open door"
    string GetPrompt(string keyName);

    // Called when the player presses the interact key while looking at this object
    void Interact(UnityEngine.GameObject interactor);
}