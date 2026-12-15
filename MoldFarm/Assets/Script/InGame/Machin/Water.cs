using System;
using UnityEngine;

public class Water : MonoBehaviour
{
    private GameObject _current;
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Water"))
        {
            other.gameObject.GetComponent<WaterGage>()._isWater = true;
            _current = other.gameObject;
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Water"))
        {
            Debug.Log("물 안줌");
            other.gameObject.GetComponent<WaterGage>()._isWater = false;
        }
    }

    private void OnDestroy()
    {
        Debug.Log("파괴하면서 수정");
        if (_current == null) return;
        _current.GetComponent<WaterGage>()._isWater = false;
    }
}
