using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class WoodSockat : MonoBehaviour
{
    [SerializeField] private GameObject _nutrient;
    [SerializeField] private Image _nutrientRang;

    private GameObject _crrunteWood;
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Wood"))
        {
            _nutrient.SetActive(true);
            _nutrientRang.fillAmount = 1;
            other.gameObject.GetComponent<XRGrabInteractable>().enabled = false; // 다시 못 뺌
            _crrunteWood = other.gameObject;
            
        }
    }
}
