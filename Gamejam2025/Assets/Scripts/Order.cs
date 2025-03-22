using System;
using System.Data;
using Microsoft.Unity.VisualStudio.Editor;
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
        gameObject.GetComponent<SpriteRenderer>().sprite = wantedItem.GetComponent<SpriteRenderer>().sprite;
        gameObject.GetComponent<SpriteRenderer>().transform.localScale *= 2;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void checkOrderClear(String name){
        Debug.Log("order exists");
        if(GameObject.FindGameObjectWithTag(name)){
            Destroy(GameObject.FindGameObjectWithTag(name));
            Debug.Log("order cleared");
            Destroy(gameObject);
        }
    }
}
