using System;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class Text : MonoBehaviour
{
    [SerializeField] private XRSimpleInteractable _interactable;
    
    private Animator _animator;

    private void Awake() => _animator = GetComponent<Animator>();
    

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
        _animator.SetBool("Hover", true);
    }

    private void OnLastHoverExited(HoverExitEventArgs args)
    {
        _animator.SetBool("Hover", false);
    }
}
