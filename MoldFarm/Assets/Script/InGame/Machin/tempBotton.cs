using UnityEngine;
using UnityEngine.UI;

public class tempBotton : MonoBehaviour
{
    [SerializeField] private Image[] _lemp;
    [SerializeField] private TempLever _tempLever;
    
    private int _pos;
    private Color[] _temp = new []{Color.gray7 , Color.yellowNice , Color.orange, Color.softRed};
    
    public void SelectUP()
    {
        _pos = _tempLever._index;
        int _tempLevel = PlayerData.Instance._FarmTemp[_pos];

        if (_tempLevel < 3)
        {
            _tempLevel++;
            _lemp[_pos].color = _temp[_tempLevel];
            
            PlayerData.Instance._FarmTemp[_pos] = _tempLevel;
        }
        else return;
    }

    public void SelectDOWN()
    {
        _pos = _tempLever._index;
        int _tempLevel = PlayerData.Instance._FarmTemp[_pos];
        
        if (_tempLevel > 0)
        {
            _tempLevel--;
            _lemp[_pos].color = _temp[_tempLevel];

            PlayerData.Instance._FarmTemp[_pos] = _tempLevel;
        }
        else return;
    }

}
