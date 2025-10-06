using UnityEngine;
using UnityEngine.InputSystem.Controls;

public class PlayerControler : MonoBehaviour
{
    
    [SerializeField] float speed = 1f;
    
        
    
    void Start()
    {
        
    }


    void Update()
    {
        float hDirection = Input.GetAxisRaw("Horizontal");
        float vDirection = Input.GetAxisRaw("Vertical");
        transform.Translate(transform.right * hDirection * speed * Time.deltaTime);
        transform.Translate(transform.forward * vDirection * speed * Time.deltaTime);
        print($"x:(hDiretion), y:(vDirection)");
    }
}
