using NUnit.Framework.Constraints;
using UnityEngine;

public class IfStatesments : MonoBehaviour
{
    int myint = 0;
    const int myconstint = 3;//constant/consistent/constante
    const float myconstfloat = 3.0f;
    const Transform myconstTrans = null;
    //een constatnte is een private variable die NIET meer van value of referance kan veranderen.
    const int hpcap = 200;
    [SerializeField] int maxHP = 100;
    [SerializeField] int currentHP = 100;

    void Start()
    {
        //'==' positive vergelijking '!=' negative vergelijking
        //if (currentHP < maxHP || currentHP > maxHP)


        //'==' positive vergelijking '!=' negative vergelijking
        // if (currentHP < maxHP || currentHP > maxHP)

        //Hieronder overschrijven we onze hp als die afwijkt van de maxHP.
        /*  if (currentHP != maxHP)
          {
              currentHP = maxHP;
              print("currentHP: " + currentHP + ", maxHP: " + maxHP);
          }
          else
          {
              print("Nothing changed!");
          }
          //Ofwel aangezien we het ongeacht toch overschrijven. Kunnen we ook direct the waarde toewijzen.
          currentHP = maxHP; */
        print($"before: hpcap: {hpcap}, maxhp:{maxHP}, currentHP: {currentHP}");
        //we kijken of maxhp boven onze hpcap komt, zoja overschrijf de waarde.
        if (maxHP > hpcap)
        {
            maxHP = hpcap;
        }
        currentHP = maxHP;

        print($"after: hpcap: {hpcap}, maxhp:{maxHP}, currentHP: {currentHP}");
        
    }

 
}
