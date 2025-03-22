using TreeEditor;
using UnityEngine;

public class Movement : MonoBehaviour
{
    public float moveSpeed = 5;
    

    public Vector3 velocity;

    private Vector3 reference = Vector3.zero;

    public Animator animator;
    public SpriteRenderer spriteRenderer;

    private void Update()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        Vector3 targetVelocity = new Vector2(horizontal* moveSpeed * Time.deltaTime, vertical* moveSpeed * Time.deltaTime);

        velocity = Vector3.SmoothDamp(velocity, targetVelocity, ref reference, 0.05f);

        transform.position += velocity;

        animator.SetFloat("speed", velocity.magnitude);
        if (velocity.x>0){
            spriteRenderer.flipX = false;
        } else if (velocity.x<0){
            spriteRenderer.flipX = true;
        }
    }
}
