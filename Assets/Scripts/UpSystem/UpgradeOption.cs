using UnityEngine;


[System.Serializable]
public class UpgradeOption
{ 
    public string name; 
    public Sprite icon; 
    [TextArea] public string description;
    public System.Action ApplyUpgrade;
}

