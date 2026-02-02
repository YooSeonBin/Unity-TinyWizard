using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class SoundControl : MonoBehaviour
{
    public Slider MasterSlider;
    public Slider BgmSlider;
    public Slider SfxSlider;
    public Slider UiSlider; 
    public Slider BuffSlider;

    public AudioMixer _audioMixer;
    
    // 환경설정 전체 사운드 조정

    private void Start() // 오디오믹스에 설정된 값을 불러와 환경설정 UI의 Slider 값에 적용
    {
        float masterValue;
        _audioMixer.GetFloat("Master", out masterValue);
        MasterSlider.value = masterValue;

        float bgmValue;
        _audioMixer.GetFloat("BGM", out bgmValue);
        BgmSlider.value = bgmValue;

        float sfxValue;
        _audioMixer.GetFloat("SFX", out sfxValue);
        SfxSlider.value = sfxValue;

        float uiValue;
        _audioMixer.GetFloat("UI", out uiValue);
        UiSlider.value = uiValue;

        float buffValue;
        _audioMixer.GetFloat("Buff", out buffValue);
        BuffSlider.value = buffValue;

    }


    //환경설정 Slider의 값 변동시 호출되는 함수들
    //변동값을 그대로 적용한다.
    public void MasterChange()
    {
        _audioMixer.SetFloat("Master", MasterSlider.value);
    }
    public void BgmChange()
    {
        _audioMixer.SetFloat("BGM", BgmSlider.value);
    }
    public void SfxChange()
    {
        _audioMixer.SetFloat("SFX", SfxSlider.value);
    }
    public void UiChange()
    {
        _audioMixer.SetFloat("UI", UiSlider.value);
    }
    public void BuffChange()
    {
        _audioMixer.SetFloat("Buff", BuffSlider.value);
    }
}
