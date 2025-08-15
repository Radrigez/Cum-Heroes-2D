using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class CoinManager : MonoBehaviour
{
    public Text coinText;
    public int coinValue;
    void Start()
    {
        coinValue = 0;
    }

    public void AddCoin()
    {
        coinValue += 10 ;
    }
    public void SubtractCoin()
    {
        if (coinValue <= 0)
        {
            coinValue = 0;
        }
        else
        {
            coinValue -= 10;
        }
    }
    void Update()
    {
        coinText.text = coinValue.ToString();
    }
}
