using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerScript : MonoBehaviour
{
    PlayerInput input;
    Rigidbody2D playerBody;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        input = GetComponent<PlayerInput>();
        playerBody = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 Move = input.actions["Move"].ReadValue<Vector2>();
        float Jump = input.actions["Jump"].ReadValue<float>();
        Vector2 JumpVector = new Vector2 (0f, Jump);

        playerBody.linearVelocity = new Vector2(Move.x, playerBody.linearVelocity.y);
        playerBody.AddForce(JumpVector * 10f);

    }
   
}
