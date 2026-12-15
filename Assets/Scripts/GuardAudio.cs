using UnityEngine;

public class GuardAudio : MonoBehaviour
{
    public AudioSource src;
    public AudioClip step;
    public float stepInterval = 0.5f; // Tweak in Inspector to match walk speed

    private float _timer;
    private Vector3 _lastPos;

    void Start()
    {
        _lastPos = transform.position;
    }

    void Update()
    {
        if (Time.deltaTime <= 0f) return;

        float speed = Vector3.Distance(transform.position, _lastPos) / Time.deltaTime;

        if (speed > 0.1f)
        {
            _timer -= Time.deltaTime;
            if (_timer <= 0f)
            {
                PlayStep();
                _timer = stepInterval;
            }
        }
        else
        {
            _timer = 0f;
        }

        _lastPos = transform.position;
    }

    public void PlayStep()
    {
        src.pitch = Random.Range(0.75f, 0.9f);
        src.PlayOneShot(step);
    }
}