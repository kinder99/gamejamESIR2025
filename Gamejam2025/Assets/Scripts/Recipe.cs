using System;
using UnityEngine;

public class Recipe : MonoBehaviour{
    public String codeString;
    public String objectCrafted;
    public static GameObject pickaxe;
    public static GameObject shovel;
    public GameObject Instantiate_Obj(){
        switch(objectCrafted){
            case "pickaxe":
            return Instantiate(pickaxe);
            case "shovel":
            return Instantiate(shovel);
            default:
            throw new Exception("GetGameObject : game object not found");
        }
    }
}