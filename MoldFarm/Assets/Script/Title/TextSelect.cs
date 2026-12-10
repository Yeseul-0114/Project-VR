using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class TextSelect : MonoBehaviour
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

    private void OnFirstHoverEntered(HoverEnterEventArgs args)
    {
        Debug.Log("OnFirstHoverEntered");
        _image.color = new Color(255, 255, 0, 118);
    }

    private void OnLastHoverExited(HoverExitEventArgs args)
    {
        _image.color = _currentColor;
    }
}
