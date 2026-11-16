using Photon.Pun;
using UnityEngine;

public class TempShield : MonoBehaviourPunCallbacks
{
    private float shieldDuration = 180f;

    void Update()
    {
        shieldDuration -= 1f;
        if (shieldDuration <= 0)
            PhotonNetwork.Destroy(gameObject);
    }

    private void OnTriggerEnter(Collider other)
    {
        // this is broken, so I'm not even going to try it

        //if (gameObject.GetComponent<PhotonView>() != null && gameObject.GetComponent<PhotonView>().IsMine)
        //{
        //    if (other.gameObject.CompareTag("Bullet"))
        //    {
        //        PhotonView bulletPv = other.gameObject.GetComponent<PhotonView>();
        //        if (bulletPv != null && !bulletPv.IsMine)
        //        {
        //            Debug.Log("Thought you had me!");
        //            other.gameObject.GetComponent<TempBullet>().DestroySelf();
        //            PhotonNetwork.Destroy(gameObject);
        //        }
        //    }
        //}
    }
}
