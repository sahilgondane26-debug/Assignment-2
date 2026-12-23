using UnityEngine;

public class Addforce : MonoBehaviour
{
    public Rigidbody rigidbody;
    public float force;
    public Vector2 direction;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //add force to the ball
        //rigidbody.AddForce(force * direction);
        //move at a constant speed
        rigidbody.linearVelocity = direction*force;
    }
}
