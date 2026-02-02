using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UISoundManager : MonoBehaviour
{
    #region Singleton
    // * 싱글톤 패턴
    //- 객체의 인스턴스가 오직 1개인 코드 패턴
    //- 인스턴스를 전역적으로 공유한다.

    private static UISoundManager s_instance = null;

    public static UISoundManager Instance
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

    public AudioClip _basicClick;
    public AudioClip _gamePlayClick;

    private AudioSource audioSource;
    //public AudioMixer audioMixer;
    //public AudioMixerGroup bgmGroup;
      
    public void BasicClickPlay()
    {
        audioSource.Stop();
        // AudioClip을 설정합니다.
        audioSource.clip = _basicClick;

        // 오디오를 재생합니다.
        audioSource.Play();
    }

    public void GamePlayClickPlay()
    {
        audioSource.Stop();
        // AudioClip을 설정합니다.
        audioSource.clip = _gamePlayClick;

        // 오디오를 재생합니다.
        audioSource.Play();
    }
}
