using UnityEngine;

public class PlayerController : MonoBehaviour
{
   private int speed = 30;
    private float horizontal;
    private float vertical;
    private bool onIsland;
    public Rigidbody rb;
    public int force = 10;
    void Update()
    {
        horizontal = Input.GetAxis("Horizontal");
        vertical = Input.GetAxis("Vertical");

        transform.Translate(Vector3.forward * Time.deltaTime * speed * vertical);
        transform.Rotate(Vector3.up * Time.deltaTime * speed * horizontal);

        if (Input.GetKeyDown(KeyCode.Space) && onIsland == true)
        {
            rb.AddForce(Vector3.up * force, ForceMode.Impulse ); 
            onIsland = false;
        }
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Island"))
        {
            onIsland = true;
        }
    }
}
