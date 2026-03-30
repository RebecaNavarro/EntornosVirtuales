using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    
    public TMP_Text collectibleText;
    public static GameManager Instance { get; set; }

    private int collectibleValue;

    void Start()
    {
        Instance = this;
    }

    void Update()
    {
        
    }

    public void AddCollectibles()
    {
        collectibleValue++;
        collectibleText.text = collectibleValue.ToString();
    }
}
