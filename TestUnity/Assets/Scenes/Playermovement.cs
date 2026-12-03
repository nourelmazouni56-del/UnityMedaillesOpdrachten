using UnityEngine;

public class Playermovement : MonoBehaviour
{
    [SerializeField] private float _moveSpeed = 5;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKey(KeyCode.W))
        {

            print("Ik beweeg 1");
           
            transform.position += Vector3.up * Time.deltaTime * _moveSpeed;
        }
        if (Input.GetKey(KeyCode.A)) 
        {
            print("Ik beweeg 2");
            transform.position += Vector3.left * Time.deltaTime * _moveSpeed;
        }
        if (Input.GetKey(KeyCode.S)) 
        {
            print("Ik beweeg 3");
            transform.position += Vector3.right * Time.deltaTime * _moveSpeed;
        }
        if (Input.GetKey(KeyCode.D)) 
        {
            print("Ik beweeg 4");
            transform.position += Vector3.down * Time.deltaTime * _moveSpeed;
        }
        if (Input.GetKey(KeyCode.Space)) 
        {
            print("Ik ga omhoog");
        }
        if (Input.GetKey(KeyCode.LeftShift)) 
        {
            print("Ik ren");
        }
        if (Input.GetKeyDown(KeyCode.RightShift)) 
        {
            print("Ik ren");
        }

       
    }
}
