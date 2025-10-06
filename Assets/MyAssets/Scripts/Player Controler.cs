using UnityEngine;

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

        print($"x:(hDiretion), y:(vDirection)");
    }
}
