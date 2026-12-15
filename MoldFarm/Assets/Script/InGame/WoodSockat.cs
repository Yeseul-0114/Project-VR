using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class WoodSockat : MonoBehaviour
{
    [SerializeField] private UnityEngine.XR.Interaction.Toolkit.Interactors.XRSocketInteractor  _interactable;
    [SerializeField] private GameObject _nutrient;
    [SerializeField] private Image _nutrientRang;

    private IXRSelectInteractable _temp;
    
    private void OnEnable()
    {
        _interactable.selectEntered.AddListener(OnSelectEntered);
        _interactable.selectExited.AddListener(OnSelectExited);
    }

    private void OnDisable()
    {
        _interactable.selectEntered.RemoveListener(OnSelectEntered);
        _interactable.selectExited.RemoveListener(OnSelectExited);
    }

    private void OnSelectEntered(SelectEnterEventArgs args)
    {
        _nutrient.SetActive(true);
        _nutrientRang.fillAmount = 1;

        _temp = args.interactableObject;
        // 꽂은 나무 다시 빼지 못하게하기.
        
        args.interactableObject.transform.GetComponent<BoxCollider>().enabled = false;
       // args.interactableObject.transform.GetComponent<XRSimpleInteractable>().enabled = false;
       // args.interactableObject.transform.GetComponent<Rigidbody>().isKinematic = true;
    }

    private void Update()
    {
        if (_nutrientRang.fillAmount <= 0)
        {
            _temp.transform.GetComponent<BoxCollider>().enabled = true;
          //  _temp.transform.GetComponent<XRSimpleInteractable>().enabled = true;
           // _temp.transform.GetComponent<Rigidbody>().isKinematic = false;
        }
    }

    private void OnSelectExited(SelectExitEventArgs args)
    {
        _nutrient.SetActive(false);
    }
}
