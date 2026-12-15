using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class TempBottun : MonoBehaviour
{
    [SerializeField] private InputActionReference _buttonMove;
    
    [SerializeField] private GameObject _arrow;
    [SerializeField] private Transform[] _arrowTransform;
    [SerializeField] private Image[] _lamp;
    
    private int _index = 0;

    private Vector2 _vector2;
    private bool _isSelected;

    private void OnEnable()
    {
        _buttonMove.action.Enable();
        _buttonMove.action.performed += GetValue;
    }

    private void OnDisable()
    {
        _buttonMove.action.Disable();
        _buttonMove.action.performed -= GetValue;
    }

    private void GetValue(InputAction.CallbackContext ctx)
    {
        _vector2 = _buttonMove.action.ReadValue<Vector2>().normalized;
        Debug.Log(_vector2);
        ButtonMove();
    }
    
    public void Select()
    {
        _isSelected = true;
        _arrow.SetActive(true);
    }

    public void Deselect()
    {
        _isSelected = false;
       // _arrow.SetActive(false);
    }

    private void ButtonMove()
    {
        if(!_isSelected) return;
        // 선택 상태로 조작키 아래/ 위

        if (_vector2.y < 0 && _index < 2 )
        {
            _index++;
            gameObject.transform.position += new Vector3(0,-0.15f,0);
            Debug.Log(_index);
        }
        else if (_vector2.y > 0 && _index <= 2 && _index != 0 )
        {
            _index--;
            gameObject.transform.position += new Vector3(0,0.15f,0);
            Debug.Log(_index);
          
        }
        _arrow.transform.position = _arrowTransform[_index].position;
    }
    

}
