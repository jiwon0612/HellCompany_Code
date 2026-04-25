using UnityEngine;

public class ParallaxLayer : MonoBehaviour
{
    [SerializeField] private Vector2 parallaxMultiplier;

    private Transform cam;
    private Vector3 lastCamPos;

    void Awake()
    {
        cam = Camera.main.transform;
        lastCamPos = cam.position;
    }

    void LateUpdate()
    {
        Vector3 delta = cam.position - lastCamPos;
        transform.position += new Vector3(
            delta.x * parallaxMultiplier.x,
            delta.y * parallaxMultiplier.y,
            0f
        );
        lastCamPos = cam.position;
    }
}