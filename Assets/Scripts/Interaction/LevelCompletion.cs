using Omission.Player;
using UnityEngine;

/// <summary>
/// Completes the level through the existing interaction system.
/// Supports an optional required key.
/// </summary>
[DisallowMultipleComponent]
public sealed class LevelCompletion : MonoBehaviour, Interactable
{
    [Tooltip("Victory screen responsible for displaying completion.")]
    [SerializeField] private VictoryScreen victoryScreen;

    [Tooltip("Optional key required to complete the level.")]
    [SerializeField] private string requiredKeyId = "";

    [Tooltip("Interaction prompt describing the final objective.")]
    [SerializeField] private string objectiveName = "Complete objective";

    public string GetPrompt(string keyName)
    {
        if (VictoryScreen.IsShown)
            return null;

        if (!string.IsNullOrWhiteSpace(requiredKeyId))
        {
            var player = PlayerInteractor.Instance;

            if (player == null || !player.HasKey(requiredKeyId))
                return $"Requires {requiredKeyId}";
        }

        return $"Press {keyName} to {objectiveName}";
    }

    public void Interact(GameObject interactor)
    {
        if (interactor == null ||
            VictoryScreen.IsShown ||
            Time.timeScale <= 0f)
        {
            return;
        }

        var player = interactor.GetComponentInParent<PlayerInteractor>();
        var health = interactor.GetComponentInParent<PlayerHealth>();

        if (player == null ||
            !player.isActiveAndEnabled ||
            health == null ||
            health.IsDead)
        {
            return;
        }

        if (!string.IsNullOrWhiteSpace(requiredKeyId) &&
            !player.HasKey(requiredKeyId))
        {
            return;
        }

        if (victoryScreen == null)
            victoryScreen = FindAnyObjectByType<VictoryScreen>();

        if (victoryScreen == null)
        {
            Debug.LogWarning("VictoryScreen is missing.", this);
            return;
        }

        victoryScreen.ShowVictory();
    }
}