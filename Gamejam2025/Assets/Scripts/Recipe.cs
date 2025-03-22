using System;
using System.Collections.Generic;
using UnityEngine;

public class Recipe : ScriptableObject
{
    public GameObject item;
    public Dictionary<string, int> resourcesNeeded = new Dictionary<string, int>();

    public int boredomValue;

    public Recipe Init(GameObject newItem, int newBoredomValue, Dictionary<string, int> resources)
    {
        item = newItem;
        resourcesNeeded = resources;
        boredomValue = newBoredomValue;
        return this; // Retourne l'instance pour chaînage
    }
}