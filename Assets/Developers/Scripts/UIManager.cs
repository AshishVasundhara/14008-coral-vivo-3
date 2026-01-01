using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{

    public GameObject[] screens;
    public TextMeshProUGUI title;
    public GameObject TitleBG , sendScreen,exitScreen;
    public  TMP_InputField[] inputFields , subscribeField;
    public Image titleTextImage , subscribeDone, subScribeImg;
    public Sprite gallery, aboutUs, floorPlans, contactUs;


    public GameObject[] contentLst, emptyLst;
    public Transform content, empty;

    public static UIManager Instance;



    private void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        if(PlayerPrefs.GetString("sub") == "done")
        {
            subScribeImg.gameObject.SetActive(false);

            subscribeDone.gameObject.SetActive(true);

        }
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.Escape))
        {
            exitScreen.SetActive(true);
        }
    }

    public void ExitYes()
    {
        Application.Quit();
    }

    public void ExitNo()
    {
        exitScreen.SetActive(false);
    }

    public void OnScreenShowHide(int index)
    {
        for (int i = 0; i < screens.Length; i++) {

            screens[i].SetActive(false);
        }
        screens[index].SetActive(true);

        if(index == 0)
        {
            for(int i=0;i< contentLst.Length; i++)
            {
                contentLst[i].SetActive(true);
                emptyLst[i].SetActive(false);
            }
            for (int i = 0; i < inputFields.Length; i++)
            {
                inputFields[i].text = "";
            }

            TitleBG.SetActive(false);

        }
        else
        {
            TitleBG.SetActive(true);
        }

        if(index == 1)
        {
            title.text = "Mailing List";
            //titleTextImage.SetNativeSize();
        }
        if (index == 2)
        {
            title.text = "Career";
            //titleTextImage.SetNativeSize();
        }
        if (index == 3)
        {
            title.text = "Programs";
            //titleTextImage.SetNativeSize();
        }
        if (index == 4)
        {
            title.text = "Brands we have worked with";
            //titleTextImage.SetNativeSize();
        }
        if (index == 5)
        {
            title.text = "About US";
            //titleTextImage.SetNativeSize();
        }
        if (index == 6)
        {
            title.text = "Contact US";
            //titleTextImage.SetNativeSize();
        }
        if (index == 7)
        {
            title.text = "E-mail Checker";
            //titleTextImage.SetNativeSize();
        }

    }
    public void OnClickSend()
    {
        int j = 0;
        for (int i = 0; i < inputFields.Length; i++)
        {
            if (inputFields[i].text != "")
            {
                j++;
            }
        }

        Debug.Log(j + " length.. " + inputFields.Length);

        if (j == inputFields.Length)
        {
            sendScreen.SetActive(true);
        }
    }

    public void OnClickSendOK()
    {

        for (int i = 0; i < inputFields.Length; i++)
        {
            inputFields[i].text = "";
        }
        sendScreen.SetActive(false);
      
    }

    public void OnclickSubscribe()
    {
        int j = 0;
        for (int i = 0; i < subscribeField.Length; i++)
        {
            if (subscribeField[i].text != "")
            {
                j++;
            }
        }

        Debug.Log(j + " length.. " + subscribeField.Length);

        if (j == subscribeField.Length )
        {
            subScribeImg.gameObject.SetActive(false);

            subscribeDone.gameObject.SetActive(true);


            PlayerPrefs.SetString("sub", "done");

        }
    }


    public void onTapPrivacyPolicy()
    {
        Application.OpenURL("https://www.888digital.com/privacy.php");
    }

    public void OnTapCareer(int index)
    {
        if(index == 0)
        {
            contentLst[0].SetActive(false);
            emptyLst[0].SetActive(true);
        }
        if (index == 1)
        {
            contentLst[1].SetActive(false);
            emptyLst[1].SetActive(true);
        }
        if (index == 2)
        {
            contentLst[2].SetActive(false);
            emptyLst[2].SetActive(true);
        }
        if (index == 3)
        {
            contentLst[3].SetActive(false);
            emptyLst[3].SetActive(true);
        }
        if (index == 11)
        {
            contentLst[0].SetActive(true);
            emptyLst[0].SetActive(false);
        }
        if (index == 22)
        {
            contentLst[1].SetActive(true);
            emptyLst[1].SetActive(false);
        }
        if (index == 33)
        {
            contentLst[2].SetActive(true);
            emptyLst[2].SetActive(false);
        }
        if (index == 44)
        {
            contentLst[3].SetActive(true);
            emptyLst[3].SetActive(false);
        }
    }

}
