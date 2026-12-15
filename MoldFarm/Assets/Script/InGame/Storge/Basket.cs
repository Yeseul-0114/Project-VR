using UnityEngine;

public class Basket : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Wood"))
        {
            PlayerData.Instance._haveWood_B++;
            Destroy(collision.gameObject);
        }
    }
}
