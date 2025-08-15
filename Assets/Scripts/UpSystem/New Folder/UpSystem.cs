using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class UpSystem : MonoBehaviour
{
    public GameObject _UpSystem;
    void Start()
    {
       _UpSystem.SetActive(false);
    }

    public void Victory()
    {
        _UpSystem.SetActive(true);
        Time.timeScale = 0;   
    }

    public void EndPopup()
    {
        _UpSystem.SetActive(false);
        Time.timeScale = 1;
    }
    
    
   
}
