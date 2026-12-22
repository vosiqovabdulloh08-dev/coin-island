using UnityEngine;

// Управление мальчиком. Одинаковое в обеих версиях.
[RequireComponent(typeof(CharacterController))]
public class Player : MonoBehaviour
{
    public float speed = 5f, jump = 6f, gravity = 16f;
    public Vector3 botDirection;          // бот для автопроверки задаёт направление сюда
    CharacterController body;
    Animation anim;
    Vector3 start;
    float fall;

    void Start()
    {
        body = GetComponent<CharacterController>();
        anim = GetComponentInChildren<Animation>();
        start = transform.position;
        anim["Walk"].speed = 1.7f;
        anim.Play("Wave");
    }

    void Update()
    {
        Vector3 move = botDirection;
        if (move == Vector3.zero)
        {
            Transform cam = Camera.main.transform;
            Vector3 forward = Vector3.ProjectOnPlane(cam.forward, Vector3.up).normalized;
            move = forward * Input.GetAxisRaw("Vertical") + cam.right * Input.GetAxisRaw("Horizontal");
        }
        move = Vector3.ClampMagnitude(move, 1);

        if (body.isGrounded) fall = Input.GetKeyDown(KeyCode.Space) ? jump : -2f;
        fall -= gravity * Time.deltaTime;
        body.Move((move * speed + Vector3.up * fall) * Time.deltaTime);

        bool walking = move.sqrMagnitude > 0.01f;
        if (walking)
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(move), 12 * Time.deltaTime);
        anim.CrossFade(walking ? "Walk" : "Wave", 0.2f);

        if (transform.position.y < -1.3f)     // зашёл глубоко в воду: назад на старт
        {
            body.enabled = false;
            transform.position = start;
            body.enabled = true;
            fall = 0;
        }
    }
}
