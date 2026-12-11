using TMPro;
using UnityEngine;

public class WoodCart : MonoBehaviour
{
    [SerializeField] private GameObject[] _wood =  new GameObject[3];
    [SerializeField] private GameObject[] _wood1 = new GameObject[3];
    [SerializeField] private GameObject _infoPopup;
    [SerializeField] private TextMeshProUGUI[] _conutText = new TextMeshProUGUI[3];

    private Outline _outline;

    private void Awake()
    {
        _outline = GetComponent<Outline>();
    }

    private void Update()
    {
        ChackWood();
    }

    #region ChackWood   
    private void ChackWood()
    {
        if (PlayerData.Instance._haveWood_W <= 0)
        {
            _wood[0].SetActive(false);
            _wood1[0].SetActive(false);
        }
        else if (PlayerData.Instance._haveWood_W <= 2)
        {
            _wood[0].SetActive(false);
            _wood1[0].SetActive(true);
        }
        else
        {
            _wood[0].SetActive(true);
            _wood1[0].SetActive(false);
        }
        //------------------------
       
        if (PlayerData.Instance._haveWood_Y <= 0)
        {
            _wood[1].SetActive(false);
            _wood1[1].SetActive(false);
        }
        else if (PlayerData.Instance._haveWood_Y <= 2)
        {
            _wood[1].SetActive(false);
            _wood1[1].SetActive(true);
        }
        else
        {
            _wood[1].SetActive(true);
            _wood1[1].SetActive(false);
        }
        
        //---------------------------
        if (PlayerData.Instance._haveWood_B <= 0)
        {
            _wood[2].SetActive(false);
            _wood1[2].SetActive(false);
        }
        else if (PlayerData.Instance._haveWood_B <= 2)
        {
            _wood[2].SetActive(false);
            _wood1[2].SetActive(true);
        }
        else
        {
            _wood[2].SetActive(true);
            _wood1[2].SetActive(false);
        }
    }
    #endregion

    public void OnContact()
    {
        _outline.enabled = true;
        _infoPopup.SetActive(true);
        _conutText[0].text = "화이트 / " + PlayerData.Instance._haveWood_W;
        _conutText[1].text = "옐로우 / " + PlayerData.Instance._haveWood_Y;
        _conutText[2].text = "브라운 / " + PlayerData.Instance._haveWood_B;
    }

    public void DisContact()
    {
        _outline.enabled = false;
        _infoPopup.SetActive(false);
    }


}
