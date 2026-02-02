using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DamageText : MonoBehaviour
{
    private Transform _target;     // 따라다닐 캐릭터 (플레이어, 몹)
    private Vector3 _offset;       // 머리 위로 띄우기
    private Camera _cam;
    public TMP_Text Damage;
    private float destroyDelayTime = 1.0f;

    public void Init(Transform target, Vector3 offset)
    {
        this._target = target;
        this._offset = offset;
        _cam = Camera.main;
    }

    public void SetDamageText(float damage)
    {
        Damage.text = damage.ToString();
        // 캐릭터 머리 위 위치
        transform.position = _target.position + _offset;

        StartCoroutine(DestoryDamageText());
    }
    public void SetDamageTextColor(Color color)
    {
        Damage.color = color;
    } 
    void LateUpdate()
    {
        if (_target == null) return;

        if (!GameManager.Instance.isPlaying) return;

        _offset+= new Vector3(0, 0.001f, 0);
        //transform.Translate(_offset * 0.1f * Time.deltaTime);
        transform.position = _target.position + _offset;

        // 카메라를 바라보게
        transform.LookAt(transform.position + _cam.transform.rotation * Vector3.forward);
    }

    IEnumerator DestoryDamageText()
    {
        yield return new WaitForSeconds(destroyDelayTime);

        Destroy(gameObject);
    }
}
