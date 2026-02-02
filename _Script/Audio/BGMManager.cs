using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

public class BGMManager : MonoBehaviour
{
    #region Singleton
    // * 싱글톤 패턴
    //- 객체의 인스턴스가 오직 1개인 코드 패턴
    //- 인스턴스를 전역적으로 공유한다.

    private static BGMManager s_instance = null;

    public static BGMManager Instance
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

    public AudioClip _mainBgm;
    public AudioClip _gameBgm;
    public AudioClip _bossBgm;
    public AudioClip _endBgm;

    private AudioSource audioSource;
    //public AudioMixer audioMixer;
    //public AudioMixerGroup bgmGroup;

    private void Start()
    {
        BgmSet();
    }

    public void BgmSet()
    {

        string sceneName = SceneManager.GetActiveScene().name;

        if (sceneName == "MainScene")
            MainBgmPlay();
        else
            GameBgmPlay();
    }

    public void BgmStop()
    {
        audioSource.Stop();
    }
    public void BgmStart()
    {
        audioSource.Play();
    }

    public void MainBgmPlay()
    {
        // 오디오 재생을 멈춥니다.
        audioSource.Stop();

        // AudioClip을 설정합니다.
        audioSource.clip = _mainBgm;

        // 오디오를 재생합니다.
        audioSource.Play();
    }

    public void GameBgmPlay()
    {
        // 오디오 재생을 멈춥니다.
        audioSource.Stop();

        // AudioClip을 설정합니다.
        audioSource.clip = _gameBgm;

        // 오디오를 재생합니다.
        audioSource.Play();
    }
    public void BossBgmPlay()
    {
        // 오디오 재생을 멈춥니다.
        audioSource.Stop();

        // AudioClip을 설정합니다.
        audioSource.clip = _bossBgm;

        // 오디오를 재생합니다.
        audioSource.Play();
    }
    public void EndBgmPlay()
    {
        // 오디오 재생을 멈춥니다.
        audioSource.Stop();

        // AudioClip을 설정합니다.
        audioSource.clip = _endBgm;

        // 오디오를 재생합니다.
        audioSource.Play();
    }
}
