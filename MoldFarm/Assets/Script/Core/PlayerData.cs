using UnityEngine;

public class PlayerData : MonoBehaviour
{
    public static PlayerData Instance { get; set; }
    private void Awake() => SetSingleton();

    public int _haveWood_W;
    public int _haveWood_B;
    public int _haveWood_Y;
    
    
    
    
    
    
    
    
    private void SetSingleton()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
    
}
