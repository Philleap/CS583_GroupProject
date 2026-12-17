using UnityEngine;

[System.Serializable]
public class KeyLock
{
    public bool isLocked = false;
    public string requiredKeyId = "";
    public bool consumeKey = false;

    public string GetPrompt(string keyName)
    {
        if (!isLocked)
            return null;

        if (string.IsNullOrWhiteSpace(requiredKeyId))
            return "Locked";

        var player = PlayerInteractor.Instance;

        if (player != null && player.HasKey(requiredKeyId))
            return $"Press {keyName} to unlock";

        return $"Locked - requires {requiredKeyId}";
    }

    public bool TryUnlock(GameObject interactor)
    {
        if (interactor == null || Time.timeScale <= 0f)
            return false;

        if (!isLocked)
            return true;

        if (string.IsNullOrWhiteSpace(requiredKeyId))
            return false;

        var player = interactor.GetComponentInParent<PlayerInteractor>();

        if (player == null ||
            !player.isActiveAndEnabled ||
            !player.HasKey(requiredKeyId))
        {
            return false;
        }

        isLocked = false;

        if (consumeKey)
            player.RemoveKey(requiredKeyId);

        return true;
    }
}