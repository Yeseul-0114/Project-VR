using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class TitleSelect : MonoBehaviour
{
    [SerializeField] private XRSimpleInteractable _interactable;
    [SerializeField] private Image _image;
    
    private Color _currentColor;

    private void Awake()
    {
        _currentColor = _image.color;
    }      
    
    private void OnEnable()
    {
        _interactable.firstHoverEntered.AddListener(OnFirstHoverEntered);
        _interactable.lastHoverExited.AddListener(OnLastHoverExited);
    }

    private void OnDisable()
    {
        _interactable.firstHoverEntered.RemoveListener(OnFirstHoverEntered);
        _interactable.lastHoverExited.AddListener(OnLastHoverExited);
    }

    public void OnFirstHoverEntered(HoverEnterEventArgs args)
    {
        _image.color = Color.softYellow;
    }

    public void OnLastHoverExited(HoverExitEventArgs args)
    {
        _image.color = _currentColor;
    }
    //===============================================================
    
    public void Exit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
    
}
