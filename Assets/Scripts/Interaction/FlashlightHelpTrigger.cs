using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(BoxCollider))]
public sealed class FlashlightHelpTrigger : MonoBehaviour
{
    private float visibleUntil;

    private void Reset() => GetComponent<BoxCollider>().isTrigger = true;

    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInParent<PlayerInteractor>() != null)
            visibleUntil = Time.time + 4f;
    }

    private void OnGUI()
    {
        if (Time.time >= visibleUntil || Time.timeScale <= 0f) return;

        var style = new GUIStyle(GUI.skin.box)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = Mathf.Clamp(Screen.width / 50, 14, 24)
        };
        style.normal.textColor = Color.white;
        var text = new GUIContent("Press T to toggle flashlight");
        float width = style.CalcSize(text).x + 32f;
        GUI.Box(new Rect((Screen.width - width) / 2f, Screen.height * 0.72f, width, 48f), text, style);
    }
}
