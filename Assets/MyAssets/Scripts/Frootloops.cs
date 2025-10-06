using Unity.VisualScripting;
using UnityEngine;

public class Frootloops : MonoBehaviour
{

    enum LoopType { printLijst, printKeys, printTransform,None }
    [SerializeField] LoopType selectedtype = LoopType.None;
    [SerializeField] string[] hplijst;
    [SerializeField] Transform[] transformArray;
    void Start()
    {
        /*hile (true)
        {
            int ohshit = 10;
            int[] oshitArray = new int[100];
            print(ohshit);
            }*/
        switch (selectedtype)
        {
            case LoopType.printLijst:
                for (int i = 0; i < hplijst.Length; i++)
                {
                    print($"value: {hplijst[i]} @ index :{i}");
                }
                break;


            case LoopType.printKeys:
                KeyCode[] kvals = System.Enum.GetValues(typeof(KeyCode)) as KeyCode[];
                foreach (KeyCode key in kvals)
                {
                    print(key);
                }
                break;

            case LoopType.printTransform:
            
                if (transformArray.Length > 0)
                    foreach (Transform trans in transformArray)
                    {
                        print(trans.name);
                    }
                else
                {
                    Debug.LogError("transformArray is empty!");
                }
                break;
        }

    }

}
