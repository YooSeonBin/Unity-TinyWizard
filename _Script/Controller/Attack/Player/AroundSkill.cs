using System.Collections;
using System.Collections.Generic; 
using UnityEngine;

public class AroundSkill : MonoBehaviour
{
    private GameObject Target;

    private float _damage;
    private Vector3 _direction;
    private float _speed = 200f;  // 회전 속도
    private float _radius = 2f;  // 거리 (반지름)
    private float _yPosition = 0.5f;  // 거리 (반지름)
    private Vector3 _yOffset;

    private float _scope;

    private float _sizeAdd;

    private Vector3 lastTargetPosition;

    void Start()
    {
        Target = GameManager.Instance.playerData._obj; 
        _damage = (GameManager.Instance.PlayerAttackForce / 5) * GameManager.Instance.playerData._skillLevel._IceOrbLevel;
        _yOffset = new Vector3(0, _yPosition, 0);
        _scope = GameManager.Instance.playerData._attackRadius;

        _sizeAdd = GameManager.Instance.playerData._skillLevel._IceOrbLevel * 0.1f;

        //레벨별 사이즈 변경
        //transform.localScale = new Vector3(transform.localScale.x + _sizeAdd, transform.localScale.y + _sizeAdd, transform.localScale.z + _sizeAdd);

        //인식범위 증가시 스킬 벌어짐
        //transform.position = Target.transform.position + (_direction * (_radius + (_scope - 5))) + _yOffset;

        //범위 고정
        transform.position = Target.transform.position + (_direction * _radius) + _yOffset;
        lastTargetPosition = Target.transform.position;
    } 
    public void SetData(Vector3 dir)
    {
        _direction = dir;
    }

    void Update()
    {
        if (Target == null) return;

        if (_damage != (GameManager.Instance.PlayerAttackForce / 5) * GameManager.Instance.playerData._skillLevel._IceOrbLevel)
            _damage = (GameManager.Instance.PlayerAttackForce / 5) * GameManager.Instance.playerData._skillLevel._IceOrbLevel;

        //if (_scope != GameManager.Instance.playerData._attackRadius)
        //{
        //    _scope = GameManager.Instance.playerData._attackRadius;
              
        //    //transform.position = Target.transform.position + target.transform.forward * radius;
        //    //transform.position = Target.transform.position + new Vector3(_direction.x + dir_x, _yPosition, _direction.y + dir_z);

        //    transform.position = Target.transform.position + (_direction * (_radius + (_scope - 5))) + _yOffset;
        //}

        // 캐릭터가 이동한 만큼 나도 이동
        Vector3 distance = Target.transform.position - lastTargetPosition;
        transform.position += distance;
        lastTargetPosition = Target.transform.position;

        // 중심 기준으로 회전
        transform.RotateAround(Target.transform.position, Vector3.up, _speed * Time.deltaTime);

         
    } 
    void OnTriggerEnter(Collider other)
    {  
        if (other.gameObject.GetComponent<Monster>() != null)
        {
            if (!other.gameObject.GetComponent<Monster>().GetIsDie)
            {
                other.gameObject.GetComponent<Monster>().TakeDamage(_damage);
                PlayerSFXManager.Instance.IceOrb();
            }
        } 
    }
}
