using UnityEngine;

/// <summary>
/// Keeps a rectangle of the level fully visible whatever the screen's shape (wide monitor, phone in portrait),
/// by changing the orthographic camera's size: it fits the width or the height, whichever needs more room.
/// </summary>
[RequireComponent(typeof(Camera))]
public class CameraFit : MonoBehaviour
{
    [SerializeField] Rect visibleArea = new(-13.5f, -3f, 29f, 10f);

    Camera view;

    public void SetArea(Rect area) => visibleArea = area;

    void Awake() => view = GetComponent<Camera>();

    void LateUpdate()
    {
        float aspect = (float)Screen.width / Mathf.Max(1, Screen.height);
        float sizeForHeight = visibleArea.height / 2f;
        float sizeForWidth = visibleArea.width / (2f * aspect);
        view.orthographicSize = Mathf.Max(sizeForHeight, sizeForWidth);
        transform.position = new Vector3(visibleArea.center.x, visibleArea.center.y, transform.position.z);
    }
}
