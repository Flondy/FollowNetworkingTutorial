using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class SetNameScri : MonoBehaviour {

    public GameObject ServerScreenObj;
    public GameObject setNameObj;

    public InputField spielerNameInputF;
    public GameObject showPlayerNameText;
    public GameObject firstSetUpYourNameText;


    public string spielerName;


	// Use this for initialization
	void Start () {
    showPlayerNameText.SetActive(false);
    setNameObj.SetActive(true);
    ServerScreenObj.SetActive(false);
    firstSetUpYourNameText.GetComponent<Text>().enabled = false;
	}
	
	// Update is called once per frame
	void Update () {

        

        if (firstSetUpYourNameText.GetComponent<Text>().enabled == false)
        {
        firstSetUpYourNameText.SetActive(false);
        }

        if (firstSetUpYourNameText.GetComponent<Text>().enabled == true)
        {
        firstSetUpYourNameText.SetActive(true);
        }

	}





    public void SpeichereNamen()
    {
        if (spielerNameInputF.value.Length > 0)
        {
            spielerName = spielerNameInputF.value;
            showPlayerNameText.GetComponent<Text>().text += "\n\n" + spielerName;
            showPlayerNameText.SetActive(true);
            setNameObj.SetActive(false);

        }

    }



                                        }
