using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class WaterPot : MonoBehaviour
{
    [SerializeField] private InputActionReference _Button;
    [SerializeField] private GameObject _WaterPrefab;
    [SerializeField] private Transform _WaterPos;

    private Vector2 _vector2;
    
    public void OnSelect()
    {
        _Button.action.Enable();
        _Button.action.performed += Water;
    }

    private void Water(InputAction.CallbackContext context)
    {
            //이거 나중에 물 파티클로 바꾸기 + 오브젝트 풀 적용하기
           GameObject Water = Instantiate (_WaterPrefab,_WaterPos.position,_WaterPos.rotation);
        
           StartCoroutine(Dry(Water));
    }

    private IEnumerator Dry(GameObject Water)
    {
        yield return new WaitForSeconds(1f);
        Destroy(Water);
        
    }
}
