using PurrNet.Transports;
using PurrNet;
using UnityEngine;
using UnityEngine.SceneManagement;

public class NetworkLanPlsWork : MonoBehaviour
{
   public static string IP = "127.0.0.1";
   public static bool isHost = false;

   void Awake()
    {
        transform.GetComponent<UDPTransport>().address = IP;

        if (isHost)
        {
            gameObject.GetComponent<NetworkManager>().StartHost();
        }
        else
        {
            gameObject.GetComponent<NetworkManager>().StartClient();
        }
    }

}
