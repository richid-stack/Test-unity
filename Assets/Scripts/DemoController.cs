using UnityEngine;

namespace TestUnity
{
    /// <summary>
    /// Simple playable starter controller built programmatically so the repo can
    /// produce a real interactive build from a headless environment.
    /// </summary>
    public class DemoController : MonoBehaviour
    {
        public float moveSpeed = 6f;
        public float jumpForce = 7f;
        public Transform targetSpinner;

        private Rigidbody _rb;
        private bool _grounded = true;
        private int _score;
        private float _fps;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody>();
        }

        private void Update()
        {
            if (targetSpinner != null)
            {
                targetSpinner.Rotate(25f * Time.deltaTime, 55f * Time.deltaTime, 15f * Time.deltaTime);
                if (Vector3.Distance(transform.position, targetSpinner.position) < 1.6f)
                {
                    _score++;
                    float angle = Random.Range(0f, Mathf.PI * 2f);
                    float dist = Random.Range(4f, 8f);
                    targetSpinner.position = new Vector3(Mathf.Cos(angle) * dist, 1.1f, Mathf.Sin(angle) * dist);
                }
            }

            float h = Input.GetAxisRaw("Horizontal");
            float v = Input.GetAxisRaw("Vertical");
            Vector3 move = new Vector3(h, 0f, v).normalized * moveSpeed;

            if (_rb != null)
            {
                Vector3 vel = _rb.linearVelocity;
                vel.x = move.x;
                vel.z = move.z;
                _rb.linearVelocity = vel;

                if (Input.GetKeyDown(KeyCode.Space) && _grounded)
                {
                    _rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
                    _grounded = false;
                }
            }
            else
            {
                transform.position += move * Time.deltaTime;
            }

            _fps = Mathf.Lerp(_fps, 1f / Mathf.Max(Time.unscaledDeltaTime, 0.0001f), 0.1f);
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (collision.gameObject.name == "Ground")
            {
                _grounded = true;
            }
        }

        private void OnGUI()
        {
            GUI.Box(new Rect(14, 14, 280, 74), "Test-unity (Built Headless in Unity 6)");
            GUI.Label(new Rect(26, 38, 256, 20), "WASD / Arrows: Move   Space: Jump");
            GUI.Label(new Rect(26, 58, 256, 20), $"Score: {_score}    FPS: {Mathf.RoundToInt(_fps)}");
        }
    }
}
