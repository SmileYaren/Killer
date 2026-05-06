using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace UI
{
    public class UITipPanel: SingletonBehaviour<UITipPanel>
    {
        public GameObject panel;
        public Text Text_Info;
        public Image Image_Info;

       public Color normalColor;
        public Color errorColor;
        public void ShowTip(string tip,bool isError = false)
        {
          
            panel.gameObject.SetActive(true);
            Image_Info.color = !isError ? normalColor : errorColor;
            
            Text_Info.text = tip;
            StartCoroutine(WaitForShowTip());
        }

        IEnumerator WaitForShowTip()
        {
            yield return new WaitForSeconds(2);
            panel. gameObject.SetActive(false);
            
        }
    }
}