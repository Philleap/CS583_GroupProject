using System.Collections;
using UnityEngine;
using UnityEngine.AI;

// The two interlocking panels share a pivot at the centre of the doorway.
public sealed class ToolboxDoor : MonoBehaviour, Interactable
{
    [SerializeField] private KeyLock doorLock = new KeyLock { isLocked = true };
    [SerializeField] private MeshFilter firstPanel;
    [SerializeField] private MeshFilter secondPanel;
    private NavMeshObstacle obstacle;
    private bool opening;

    private void Awake()
    {
        obstacle = gameObject.AddComponent<NavMeshObstacle>();
        obstacle.shape = NavMeshObstacleShape.Box;
        obstacle.center = new Vector3(0, 2.27f, 0);
        obstacle.size = new Vector3(3.72f, 4.54f, 0.4f);
        obstacle.carving = true;
    }

    public string GetPrompt(string keyName) => opening ? null : doorLock.GetPrompt(keyName);

    public void Interact(GameObject interactor)
    {
        if (opening || !doorLock.TryUnlock(interactor)) return;
        opening = true;
        StartCoroutine(Open());
    }

    private IEnumerator Open()
    {
        Vector3 a = firstPanel.transform.localPosition;
        Vector3 b = secondPanel.transform.localPosition;
        // Clear the centre teeth as well as the straight edges of both panels.
        Vector3 travel = Vector3.right * (2.55f * Mathf.Sign(firstPanel.sharedMesh.bounds.center.x));
        const float duration = 0.8f;
        for (float elapsed = 0; elapsed < duration; elapsed += Time.deltaTime)
        {
            Vector3 offset = travel * Mathf.SmoothStep(0, 1, elapsed / duration);
            firstPanel.transform.localPosition = a + offset;
            secondPanel.transform.localPosition = b - offset;
            yield return null;
        }
        obstacle.enabled = false;
        gameObject.SetActive(false);
    }
}
