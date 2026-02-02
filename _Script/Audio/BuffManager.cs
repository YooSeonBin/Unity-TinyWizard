using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BuffManager : MonoBehaviour
{
    #region Singleton
    // * 싱글톤 패턴
    //- 객체의 인스턴스가 오직 1개인 코드 패턴
    //- 인스턴스를 전역적으로 공유한다.

    private static BuffManager s_instance = null;

    public static BuffManager Instance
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

    public AudioClip _healSound;
    public AudioClip _upgradeSound;

    private AudioSource audioSource;
    //public AudioMixer audioMixer;
    //public AudioMixerGroup bgmGroup;

    public void HealSoundPlay()
    {
        audioSource.Stop();
        // AudioClip을 설정합니다.
        audioSource.clip = _healSound;

        // 오디오를 재생합니다.
        audioSource.Play();
    }

    public void UpgradeSoundPlay()
    {
        audioSource.Stop();
        // AudioClip을 설정합니다.
        audioSource.clip = _upgradeSound;

        // 오디오를 재생합니다.
        audioSource.Play();
    }
}
