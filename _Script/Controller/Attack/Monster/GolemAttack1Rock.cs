using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GolemAttack1Rock : MonoBehaviour
{
    private Rigidbody _rb;

    private bool isAttack = false;
    private bool isEnd = false;
    private GameObject GolemRightArm;
    private GameObject Destination; //RockTarget

    private float _speed = 15f;

    public GameObject RockBoomEffect;

    void Start()
    {
        _rb = transform.GetComponent<Rigidbody>();
    }

    public bool IsAttack
    {
        get { return isAttack; }
        set { isAttack = value; }
    }
    public bool IsEnd
    {
        get { return isEnd; }
        set { isEnd = value; }
    }

    public GameObject SetGolemRightArm
    {
        get { return GolemRightArm; }
        set { GolemRightArm = value; }
    }
    public GameObject SetDestination
    {
        get { return Destination; }
        set { Destination = value; }
    }

    void Update()
    {
        if (!isEnd) //공격이 완전히 끝나지 않았을 경우
        {
            if (!isAttack) // 돌을 던지기 전
            {
                //돌의 위치를 골렘의 팔부분에 위치시킨다.
                transform.position = GolemRightArm.transform.position+ new Vector3(0,1f,0);
            }
            else // 돌을 던질때
            {
                //돌을 Ground을 타겟으로 향하게 하여 이동시킨다.
                Vector3 dir = (Destination.transform.position - transform.position).normalized;

                _rb.velocity = dir * _speed;
            }
        }
        else
        {
            _rb.velocity = Vector3.zero;
        }
    }  

    private void OnTriggerEnter(Collider other)
    {
        //돌이 Target인 Ground를 만날경우
        if (other.CompareTag("RockTarget"))
        {
            //돌 삭제
            Destroy(gameObject);

            //이펙트 생성
            GameObject obj = Instantiate(RockBoomEffect,
                                        other.gameObject.transform.position,
                                        Quaternion.identity);

            //이펙트 1초뒤 삭제
            Destroy(obj, 1f);

            //Target인 Ground 삭제
            other.gameObject.GetComponent<GolemAttack1Ground>().Destroy(); 
        }
    }
}
