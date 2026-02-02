using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public class SkillManager : MonoBehaviour
{

    #region Singleton
    // * 싱글톤 패턴
    //- 객체의 인스턴스가 오직 1개인 코드 패턴
    //- 인스턴스를 전역적으로 공유한다.

    private static SkillManager s_instance = null;  
      
    public static SkillManager Instance
    {
        get
        {
            if (s_instance == null)
                return null;
            return s_instance;
        }
    }

    private void Awake()
    {
        if (s_instance == null)
        {
            s_instance = this;
            DontDestroyOnLoad(gameObject); //이렇게하면 씬을 전환해도 object가 삭제되지 않는다. 
        }
        else
        {
            Destroy(gameObject);
        }

    }
    #endregion

    public GameObject SkillBox;
    public GameObject Dash;

    public bool isUseDash = false;
    public bool isAbleDash = true;

    public void SkillBoxOn() //스킬 표시 구역 노출
    {
        SkillBox.SetActive(true);
    }
    public void SkillBoxOff() //스킬 표시 구역 감추기
    {
        SkillBox.SetActive(false);
    }

    public void DashCoolTime(float cooltime_max) // 쿨타임 적용
    {
        StartCoroutine(DashCoolTimeFunc(cooltime_max));
    }

    IEnumerator DashCoolTimeFunc(float cooltime_max)
    {
        float cooltime = cooltime_max;

        Image dashFill = Dash.transform.GetChild(1).GetComponent<Image>();
        TMP_Text dashCool = Dash.transform.GetChild(3).GetComponent<TMP_Text>();
        while (cooltime > 0.0f)
        {
            cooltime -= Time.deltaTime;


            TimeSpan cooltimeFormat = TimeSpan.FromSeconds(cooltime);

            //쿨타임 이미지 
            dashFill.fillAmount = cooltime / cooltime_max;

            //쿨타임 표시
            dashCool.text = cooltimeFormat.ToString("ss\\:ff");

            yield return new WaitForFixedUpdate();
        }

        //쿨타임 초기화
        TimeSpan cooltimemaxFormat = TimeSpan.FromSeconds(cooltime_max);
        dashCool.text = cooltimemaxFormat.ToString("ss\\:ff");
        
    }
}
