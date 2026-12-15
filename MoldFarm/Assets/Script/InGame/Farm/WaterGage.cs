using UnityEngine;
using UnityEngine.UI;

public class WaterGage : MonoBehaviour
{
    [SerializeField] private int _lineNum;
    [SerializeField] private Image _waterGage;
    
    public bool _isWater;

    private void OnEnable() => Reset();

    private void Update()
    {
        Water();
        Dry();
    }

    private void Reset()
    {
        _waterGage.fillAmount = 0.1f;
    }
    
    private void Water()
    {
        if (_isWater && _waterGage.fillAmount < 1)
        {
            _waterGage.fillAmount += 0.05f * Time.deltaTime;
        }
    }

    private void Dry()
    {
        if (!_isWater && _waterGage.fillAmount > 0.1f)
        {
            int _tempLevel = PlayerData.Instance._FarmTemp[_lineNum];
            if (_tempLevel > 0)
            {
                _waterGage.fillAmount -= 0.001f * Time.deltaTime * _tempLevel;
            }
        }
    }
}
