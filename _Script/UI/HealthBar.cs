using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    public Image _fillImage;       // Fill 연결
    private Transform _target;     // 따라다닐 캐릭터
    private Vector3 _offset;       // 머리 위로 띄우기
    private Camera _cam; 

    public void Init(Transform target, Vector3 offset)
    {
        this._target = target;
        this._offset = offset;
        _cam = Camera.main;
    }

    public void SetHealth(float current, float max)
    {
        _fillImage.fillAmount = current / max;
    }

    public void SetHealthColor(Color color)
    {
        _fillImage.color = color;
    }

    void LateUpdate()
    {
        if (_target == null) return;

        // 캐릭터 머리 위 위치
        transform.position = _target.position + _offset;

        // 카메라를 바라보게
        transform.LookAt(transform.position + _cam.transform.rotation * Vector3.forward);
    }
}
