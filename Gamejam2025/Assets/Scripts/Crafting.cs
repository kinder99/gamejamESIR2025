using System;
using System.Linq;
using System.Collections.Generic;
using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Xml.Linq;
using Mono.Cecil.Cil;
using UnityEditor.PackageManager.Requests;
 
public class Crafting : MonoBehaviour
{
    public List<GameObject> m_orders;
    public List<GameObject> m_iron;
    public List<GameObject> m_wood;
    public GameObject pickaxe;
    public GameObject shovel;
    public float timer = 10f;
    public bool loseState = false;
    public List<String> keyLogger;
    public String[] keys = {"z","q","s","d"}; //zzz
    public Dictionary<String, GameObject> recipes;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        keyLogger = new List<String>();
        recipes = new Dictionary<string, GameObject>();
        recipes.Add("zzz", pickaxe);
        recipes.Add("qzq", shovel);
    }

    // Update is called once per frame
    void Update()
    {
        timer -= Time.deltaTime;
        
        if(Input.GetKeyDown(KeyCode.Space)){
            Craft();
            keyLogger.Clear();
        }
        else if(Input.anyKey && keys.Contains(Input.inputString)){
            if(keyLogger.Count() == 3){
                keyLogger.Remove(keyLogger.First());
            }
            // Debug.Log("i pressed " + Input.inputString);
            keyLogger.Add(Input.inputString); //check if stack is overridden
        }
         if(loseState){Menu_Manager.Change_scene("Lose_Screen");}
    }

    public void Craft(){
        String recipe = String.Join("",keyLogger);
        if(recipes.Keys.Contains(recipe)){
            Instantiate(recipes.GetValueOrDefault(recipe));
            Debug.Log("here");
        }
    }

    private static List<Recipe> LoadXml(string path)
    {
        return (
            from entry in XElement.Load(path).Elements("entry")
            select new Recipe
            {
                codeString = entry.Attribute("codeString").Value,
                objectCrafted = entry.Attribute("objectCrafted").Value
            }
        ).ToList();
    }
}
