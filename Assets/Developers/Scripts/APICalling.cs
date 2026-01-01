using System.Collections;
using System.Collections.Generic;
using SimpleJSON;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class APICalling : MonoBehaviour
{
    [SerializeField]
    public TMP_InputField SearchField;
    public TextMeshProUGUI validTxt;
    string apiKey = "897ba01addmsh6a4a1f70b7ed527p185cc4jsn8fabcf7cba2a";
    string searchTxt;

   

    // Update is called once per frame
    //void Update()
    //{

    //}



    public void SendMsg()
    {
        if (SearchField.text != null)
        {

            if (validTxt.gameObject.activeSelf)
            {
                validTxt.gameObject.SetActive(false);
            }

            searchTxt = SearchField.text;
           
            StartCoroutine(GetAns(searchTxt));

        }
}

    
    IEnumerator GetAns(string mail)
    {
        string url = $"https://mailcheck.p.rapidapi.com/?domain={mail}";



        using (UnityWebRequest www = UnityWebRequest.Get(url))
        {

            www.SetRequestHeader("X-RapidAPI-Key", apiKey);
            www.SetRequestHeader("X-RapidAPI-Host", "mailcheck.p.rapidapi.com");
            yield return www.SendWebRequest();

            if (www.result == UnityWebRequest.Result.Success)
            {
                Debug.Log($"ERROR {www.downloadHandler.text}");

                JSONNode jsonNode = JSONNode.Parse(www.downloadHandler.text);


                Debug.Log(jsonNode["valid"]);

                validTxt.gameObject.SetActive(true);

                if(jsonNode["valid"] == true)
                {
                    validTxt.text = "Your E-mail is Valid.";

                    if (ColorUtility.TryParseHtmlString("#96FE53", out Color green))
                    {
                        validTxt.color = green;
                    }
                }
                else
                {
                    validTxt.text = "Your E-mail is InValid.";
                    if (ColorUtility.TryParseHtmlString("#FF1500", out Color red))
                    {
                        validTxt.color = red;
                    }
                }
            }
            else
            {
                if (www.isNetworkError)
                {

                    Debug.Log($"NetWork ERROR {www.result} ");
                }

               
            }
        }



    }


    public void BackBtnClick()
    {
        validTxt.gameObject.SetActive(false);
        SearchField.text = "";
    }


}
