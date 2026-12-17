using UnityEngine;

[System.Serializable]
public class KeyLock
{
    public bool isLocked = false;
    public string requiredKeyId = "";
    public bool consumeKey = false;

    public string GetPrompt(string keyName)
    {
        if (!isLocked) return null;
        if (string.IsNullOrEmpty(requiredKeyId)) return "Locked";

        var player = PlayerInteractor.Instance;
        if (player != null && player.HasKey(requiredKeyId))
            return $"Press {keyName} to unlock";

        return $"Locked - requires {requiredKeyId}";
    }

    public bool TryUnlock(GameObject interactor)
    {
        if (!isLocked) return true;
        if (string.IsNullOrEmpty(requiredKeyId)) return false;

        var player = interactor.GetComponentInParent<PlayerInteractor>();
        if (player == null || !player.HasKey(requiredKeyId)) return false;

        if (consumeKey) player.RemoveKey(requiredKeyId);
        isLocked = false;
        return true;
    }
}