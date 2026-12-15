using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class TempLever : MonoBehaviour
{
    [SerializeField] private InputActionReference _buttonMove;
    
    [SerializeField] private GameObject _arrow;
    [SerializeField] private Transform[] _arrowTransform;
    [SerializeField] private Image[] _lamp;
    
    public int _index = 0;
    private bool _isCorutine;
    
    private Vector2 _vector2;
    private bool _isSelected;
    private Coroutine _currentCoroutine;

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
        
        if (_isCorutine)
        {
            StopCoroutine(_currentCoroutine);
            _isCorutine = false;
        }
        _currentCoroutine = StartCoroutine(OffUi());
    }

    private void ButtonMove()
    {
        if(!_isSelected) return;
        // 선택 상태로 조작키 아래/ 위

        if (_vector2.y < 0 && _index < 2 )
        {
            _index++;
            gameObject.transform.position += new Vector3(0,-0.15f,0);
        }
        else if (_vector2.y > 0 && _index <= 2 && _index != 0 )
        {
            _index--;
            gameObject.transform.position += new Vector3(0,0.15f,0);
        }
        _arrow.transform.position = _arrowTransform[_index].position;

        /*for (int i = 0; i < _lamp.Length; i++)
        {
            if (i == _index) _lamp[i].enabled = true;
            else _lamp[i].enabled = false;
        }*/
    }

    private IEnumerator OffUi()
    {
        _isCorutine = true;
        yield return new WaitForSeconds(3f);
        _arrow.SetActive(false);
        // _lamp[_index].enabled = false;
        
        _isCorutine =  false;
    }
}
