using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class end : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(run());
    }

    private IEnumerator run()
    {
        yield return new WaitForSeconds(3f);

        try
        {
            var dtObj = GameObject.Find("DataTransfer");
            string xpRaw = dtObj.GetComponent<DataTransfer>().xp;
            GameObject.Find("XP").GetComponent<TextMeshProUGUI>().text = "점수: " + xpRaw;

            try
            {
                if (int.TryParse(xpRaw, out int score))
                {
                    dtObj.GetComponent<GalleryScoreBridge>()?.SaveScoreValue(score);
                }
            }
            catch (Exception) { }
        }
        catch (NullReferenceException)
        {
            try { GameObject.Find("XP").GetComponent<TextMeshProUGUI>().text = "점수를 불러오지 못함"; }
            catch (Exception) { }
        }
        catch (Exception)
        {
            try { GameObject.Find("XP").GetComponent<TextMeshProUGUI>().text = "점수를 불러오지 못함"; }
            catch (Exception) { }
        }

        yield return new WaitForSeconds(5f);

        try { Destroy(GameObject.Find("Directional Light/Sound")); }
        catch (Exception) { }

        SceneManager.LoadScene("Loby");
    }
}

