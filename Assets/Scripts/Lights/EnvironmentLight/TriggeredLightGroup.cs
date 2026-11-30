using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(BoxCollider), typeof(Rigidbody))]
public sealed class TriggeredLightGroup : MonoBehaviour
{
    [Tooltip("Lights turn on from top to bottom. Drag entries to change the order.")]
    [SerializeField] private List<Light> lights = new List<Light>();
    [Tooltip("Pause after one light settles on and before the next starts.")]
    [SerializeField, Min(0f)] private float secondsBetweenLights = 0.25f;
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
        var seen = new HashSet<Light>();
        lights.RemoveAll(light => light == null || !seen.Add(light));
        foreach (Light light in lights)
            light.enabled = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!isActiveAndEnabled || activated)
            return;

        var player = other.GetComponentInParent<CharacterController>();
        if (player == null || !player.CompareTag("Player"))
            return;

        activated = true;
        StartCoroutine(TurnOnInOrder());
    }

    private IEnumerator TurnOnInOrder()
    {
        var flash = new WaitForSeconds(flashSeconds);
        var dark = new WaitForSeconds(darkSeconds);
        var pause = new WaitForSeconds(secondsBetweenLights);
        bool first = true;
        foreach (Light light in lights)
        {
            if (light == null)
                continue;
            if (!first && secondsBetweenLights > 0f)
                yield return pause;
            first = false;

            for (int i = 0; i < startupFlashes && light != null; i++)
            {
                light.enabled = true;
                yield return flash;
                if (light == null)
                    break;
                light.enabled = false;
                yield return dark;
            }
            if (light != null)
                light.enabled = true;
        }
    }

    private void OnDisable()
    {
        StopAllCoroutines();
        if (activated)
            foreach (Light light in lights)
                if (light != null)
                    light.enabled = true;
    }
}
