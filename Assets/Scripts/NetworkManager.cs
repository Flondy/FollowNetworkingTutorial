using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class NetworkManager : MonoBehaviour {

    public Transform serverButtonPref;
    public GameObject serverListImage;

    #region ServerVariables
    string registeredGameName = "UMS_Just_To_Test_Out_Networking_Tutorial";
    bool isRefreshing = false;
    float refreshRequestLenght = 3.0f;
    HostData[] hostdata; 
    #endregion





    void Update() {



        if (Network.isClient)
        {

            if (!GameObject.Find("SamplePlayer(Clone)"))
            {
                //SpawnPlayer();
            }
        }



    }




    //public void ConnectToServer() {
    //Network.Connect(hostdata[buttonId]);
    //}





    //private void spawnplayer()
    //{
    //    debug.log("spawning player ...");
    //    playerclone = (gameobject)network.instantiate(spielerprefab, spielerprefab.transform.position, spielerprefab.transform.rotation, 0);
    //    playerclone.name = spielername;
    //}





    public void RefreshServerList()
    {

        if (GameObject.Find("ServersScreen").GetComponent<SetNameScri>().spielerName.Length == 0)
        {
            GameObject.Find("ServersScreen").GetComponent<SetNameScri>().firstSetUpYourNameText.GetComponent<Text>().enabled = true;
        }

        else
        {
            StartCoroutine("RefreshHostList");
        }

    }






    public IEnumerator RefreshHostList()
    {
        Debug.Log("Is refreshing ...");
        MasterServer.RequestHostList(registeredGameName);
        float timeStardet = Time.time;
        float timeEnd = Time.time + refreshRequestLenght;

        while (Time.time < timeEnd)
        {
            hostdata = MasterServer.PollHostList();
            yield return new WaitForEndOfFrame();
        }


        if (hostdata.Length == 0 || hostdata == null)
        {
            Debug.Log("Keine aktiven Server wurden gefunden");
        }

        else
        {
            Debug.Log(hostdata.Length + " Server wurde/n gefunden");

            InstanziereServerButtons();
        }

    }





    void InstanziereServerButtons()
    {


        if (hostdata != null)
        {

            for (int i = 0; i < hostdata.Length; i++)
            {

                
                GameObject neuerButton;
                neuerButton = (GameObject)Instantiate(serverButtonPref);
                neuerButton.transform.parent = serverListImage.transform;
                neuerButton.name = "ServerButton " + i;
                neuerButton.GetComponent<Text>().text = "" + hostdata[i].gameName;

            }

        }



    }







}
