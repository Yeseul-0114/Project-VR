using UnityEngine;

public class ContactWood : MonoBehaviour
{
    [SerializeField] private GameObject _woodW;
    [SerializeField] private GameObject _woodY;
    [SerializeField] private GameObject _woodB;

    [SerializeField] private Transform _spawnPoint;
    
    public void getWood()
    {
        Debug.Log($"{gameObject.name}나무 컨텍함");
        
        if (gameObject.name == "Wood_W" || gameObject.name == "Wood_W1" && PlayerData.Instance._haveWood_W > 0)
        { 
            // 나중에 오브젝트 풀로 변경하기
           Instantiate(_woodW, _spawnPoint.position, _woodW.transform.rotation);
           PlayerData.Instance._haveWood_W--;
        }
        
        if (gameObject.name == "Wood_Y" || gameObject.name == "Wood_Y1" && PlayerData.Instance._haveWood_Y > 0)
        { 
            // 나중에 오브젝트 풀로 변경하기
            Instantiate(_woodY, _spawnPoint.position, _woodY.transform.rotation);
            PlayerData.Instance._haveWood_Y--;
        }
        if (gameObject.name == "Wood_B" || gameObject.name == "Wood_B1" && PlayerData.Instance._haveWood_B > 0)
        { 
            // 나중에 오브젝트 풀로 변경하기
            Instantiate(_woodB, _spawnPoint.position, _woodB.transform.rotation);
            PlayerData.Instance._haveWood_B--;
        }
    }

}
