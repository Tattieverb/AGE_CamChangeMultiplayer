using System.Security.Cryptography;
using PurrNet;
using UnityEngine;

public class TestNetwork : NetworkBehaviour
{
    public Camera Cam1;
    public Camera Cam2;
    public Camera Cam3;
    public Camera MainPOV;
    public bool isCams = false;
    public KeyCode forward;
    public KeyCode backward;

   //[SerializeField] private Button hostButton;
   //[SerializeField] private Button clientButton;

    void Start(){
        Cam1.enabled = false;
        Cam2.enabled = false;
        Cam3.enabled = false;
        MainPOV.enabled = false;
    
        //hostButton.onClick.AddListener(HostButtonOnClick);
        //clientButton.onClick.AddListener(clientButtonOnClick);
    
    }

    protected override void OnSpawned(){

        //enabled = isOwner;

        if (!isServer){
            Cam1.enabled = true;
            isCams = true;
        }else{
            MainPOV.enabled = true;
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(forward)){
                MyStaticRpc("D key pressed.");//testing to see if the key works
            }

        if (isCams == true)
        {
            if (Input.GetKeyDown(forward)){
                MyStaticRpc("D key pressed again");//testing to make the key work again. is it needed? im not chancing it, it works
                if(Cam1.enabled == true){ //cycle cameras forward
                    Cam1.enabled = false;
                    Cam2.enabled = true;
                }else if(Cam2.enabled == true)
                {
                    Cam2.enabled = false;
                    Cam3.enabled = true;
                }
                else if (Cam3.enabled == true)
                {
                    Cam3.enabled = false;
                    Cam1.enabled = true;
                }
            }

            if (Input.GetKeyDown(backward)){ //cycle cameras backwards
                if(Cam1.enabled == true){
                    Cam1.enabled = false;
                    Cam3.enabled = true;
                }else if(Cam2.enabled == true)
                {
                    Cam2.enabled = false;
                    Cam1.enabled = true;
                }
                else if (Cam3.enabled == true)
                {
                    Cam3.enabled = false;
                    Cam2.enabled = true;
                }
            }
        }
    }
    [ServerRpc(requireOwnership:false)]
    public static void MyStaticRpc(string message)
    {
        Debug.Log(message);
    }

}
