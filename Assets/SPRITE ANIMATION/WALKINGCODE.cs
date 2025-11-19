using UnityEngine;
using UnityEngine.InputSystem;
public class WALKINGCODE : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private Vector2 movement;
    private Rigidbody2D myBody;
    private Animator myAnimator;

    [SerializeField] private int speed = 5;


    private void Awake()
    {
        myBody = GetComponent<Rigidbody2D>();
        myAnimator = GetComponent<Animator>();
    }
    
    private void OnMovement(InputValue value)
    {
        movement = value.Get<Vector2>();

        if(movement.x != 0)
        {
            myAnimator.SetFloat("x", movement.x);
            myAnimator.SetBool("Walking", true);
        }
        else
        {
            myAnimator.SetBool("Walking", false);
        }
    }

    private void FixedUpdate()
    {
        myBody.linearVelocity = movement * speed;
    }
}
