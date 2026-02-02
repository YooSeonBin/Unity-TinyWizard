using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonsterSFXManager : MonoBehaviour
{
    #region Singleton
    // * 싱글톤 패턴
    //- 객체의 인스턴스가 오직 1개인 코드 패턴
    //- 인스턴스를 전역적으로 공유한다.

    private static MonsterSFXManager s_instance = null;

    public static MonsterSFXManager Instance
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

            audioSource = gameObject.GetComponent<AudioSource>();

        }
        else
        {
            Destroy(gameObject);
        }

    }

    #endregion


    public AudioClip _golemRushUse; 
    public AudioClip _golemRushEnd;

    public AudioClip _golemHit;
    public AudioClip _enemyHit;
    public AudioClip _golemDeath;
    public AudioClip _enemyDeath;


    private AudioSource audioSource;

    public void GolemRushUse()
    {
        audioSource.PlayOneShot(_golemRushUse);
    } 
    public void GolemRushEnd()
    {
        audioSource.Stop();
        audioSource.PlayOneShot(_golemRushEnd);
    }

    public void SoundStop()
    {
        audioSource.Stop();
    }
}
