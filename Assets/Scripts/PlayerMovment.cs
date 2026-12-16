using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovment : MonoBehaviour
{
    private Rigidbody2D myRigidBody;
    public float mSpeed;
    private float mInput;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        myRigidBody = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        getInput();
        flipSprites();
    }

    private void FixedUpdate()
    {
        Move();
    }

    void getInput()
    {
        mInput = 0f;
        if(Keyboard.current.aKey.IsPressed() || Keyboard.current.leftArrowKey.IsPressed())
            mInput = -1f;
        
        if(Keyboard.current.dKey.IsPressed() || Keyboard.current.rightArrowKey.IsPressed())
            mInput = 1f;

        //if(Keyboard.current.wKey.IsPressed() || Keyboard.current.upArrowKey.IsPressed() || Keyboard.current.spaceKey.IsPressed())
           // mInput = 1f;  (jump)
    }

    void Move()
    {
        myRigidBody.linearVelocity = new Vector2(mInput * mSpeed, myRigidBody.linearVelocityY);
    }

    void flipSprites()
    {
        
    }
}
