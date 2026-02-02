using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerSFXManager : MonoBehaviour
{
    #region Singleton
    // * 싱글톤 패턴
    //- 객체의 인스턴스가 오직 1개인 코드 패턴
    //- 인스턴스를 전역적으로 공유한다.

    private static PlayerSFXManager s_instance = null;

    public static PlayerSFXManager Instance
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


    public AudioClip _basicAttack;

    public AudioClip _iceOrb;

    public AudioClip _fireWalk;


    private AudioSource audioSource;

    public void BasicAttack()
    {
        audioSource.PlayOneShot(_basicAttack);
    }

    public void IceOrb()
    {
        audioSource.PlayOneShot(_iceOrb);
    }
    public void FireWalk()
    {
        audioSource.PlayOneShot(_fireWalk);
    }

}
