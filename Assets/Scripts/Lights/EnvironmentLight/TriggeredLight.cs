using System.Collections;
using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(BoxCollider), typeof(Rigidbody))]
public sealed class TriggeredLight : MonoBehaviour
{
    [SerializeField] private Light targetLight;
    [SerializeField, Min(0)] private int startupFlashes = 2;
    [SerializeField, Min(0.01f)] private float flashSeconds = 0.12f;
    [SerializeField, Min(0.01f)] private float darkSeconds = 0.3f;

    private bool activated;

    private void Reset()
    {
        GetComponent<BoxCollider>().isTrigger = true;
        Rigidbody body = GetComponent<Rigidbody>();
        body.isKinematic = true;
        body.useGravity = false;
    }

    private void Awake()
    {
        if (targetLight == null)
        {
            Debug.LogWarning("Assign a target light to the light trigger.", this);
            enabled = false;
            return;
        }

        targetLight.enabled = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!isActiveAndEnabled || activated)
            return;

        CharacterController player = other.GetComponentInParent<CharacterController>();
        if (player == null || !player.CompareTag("Player"))
            return;

        activated = true;
        StartCoroutine(TurnOn());
    }

    private IEnumerator TurnOn()
    {
        for (int i = 0; i < startupFlashes; i++)
        {
            targetLight.enabled = true;
            yield return new WaitForSeconds(flashSeconds);
            targetLight.enabled = false;
            yield return new WaitForSeconds(darkSeconds);
        }

        targetLight.enabled = true;
    }

    private void OnDisable()
    {
        StopAllCoroutines();
        if (activated && targetLight != null)
            targetLight.enabled = true;
    }
}
