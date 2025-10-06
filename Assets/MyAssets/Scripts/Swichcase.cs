using Unity.VisualScripting;
using Unity.VisualScripting.FullSerializer;
using UnityEngine;
using UnityEngine.InputSystem.Interactions;

public class Swichcase : MonoBehaviour
{
    [SerializeField] int currentHP = 10;
    // static aray, word 1 maal in lengte opgesteld en veranderd normaal niet meer.

    void Update()
    {
//value om in de gaten te houden.
        switch (currentHP) 
        {
            //requirements/case
            case 10:
                print($"case 1");
                break;
            case 20:
                print($"case 2");
                break;
            case 100:
                print($"case 3");
                break;
    }     

    }
}
