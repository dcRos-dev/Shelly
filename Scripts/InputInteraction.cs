using UnityEngine;

public class InputInteraction : MonoBehaviour
{
    public float moveSpeed = 1.0f;
    public GameObject vfxSpawn;

    private CharacterController controller;
    private Animator animator;
    private joystickHandler joystick;

    private Vector3 moveDir = Vector3.zero;

    void Start()
    {
        joystick = GameObject.Find("Joystick_bg").GetComponent<joystickHandler>();
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();

        vfxSpawn.SetActive(true);
        Destroy(vfxSpawn, 2f);
    }

    void Update()
    {
        if (joystick != null)
        {
            Vector2 input = joystick.InputDirection;

            if (input.magnitude > 0.1f)
            {
                moveDir = new Vector3(input.x, 0, input.y).normalized;
                animator.SetBool("walk", true);
            }
            else
            {
                moveDir = Vector3.zero;
                animator.SetBool("walk", false);
            }
        }
    }

    void FixedUpdate()
    {
        if (moveDir != Vector3.zero)
        {
            controller.Move(moveDir * moveSpeed * Time.fixedDeltaTime);
            transform.rotation = Quaternion.LookRotation(moveDir);
        }
    }
}
