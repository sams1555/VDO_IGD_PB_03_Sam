using Unity.VisualScripting;
using UnityEngine;

public class Swichcase : MonoBehaviour
{
    [SerializeField] int currentHP = 10;
    // static aray, word 1 maal in lengte opgesteld en veranderd normaal niet meer.
    [SerializeField] int[] hplijst = new int[9];

    void Start()
    {
        /* hplijst [0] = 10;
        hplijst [1] = 20;
        hplijst [2] = 30;*/
    }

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
