using System;
using System.Collections.Generic;
using UnityEngine;

public class Recipe : ScriptableObject
{
    public GameObject item;
    public Dictionary<string, int> resourcesNeeded = new Dictionary<string, int>();

    public Recipe Init(GameObject newItem, Dictionary<string, int> resources)
    {
        item = newItem;
        resourcesNeeded = resources;
        return this; // Retourne l'instance pour chaînage
    }
}