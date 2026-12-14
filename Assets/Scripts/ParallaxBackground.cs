using UnityEngine;

public class ParallaxBackground : MonoBehaviour
{
    [Range(0f, 1f)]
    public float parallaxEffect = 0f; // up for tweaking

    private float _startX;
    private float _camStartX;

    void Start()
    {
        _startX = transform.position.x;
        _camStartX = Camera.main.transform.position.x;
    }

    void LateUpdate()
    {
        float camMovedX = Camera.main.transform.position.x - _camStartX;
        transform.position = new Vector3(_startX + (camMovedX * parallaxEffect), transform.position.y, transform.position.z);
    }
}
