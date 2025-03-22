using System.Data;
using UnityEngine;

public class Order : MonoBehaviour
{
    public GameObject wantedItem;

    public void setItem(GameObject gameObject){
        wantedItem = gameObject;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void checkOrderClear(){
        Debug.Log("order exists");
        if(GameObject.FindGameObjectWithTag("pickaxe")){
            Destroy(GameObject.FindGameObjectWithTag("pickaxe"));
            Debug.Log("order cleared");
            Destroy(gameObject);
        }
    }
}
