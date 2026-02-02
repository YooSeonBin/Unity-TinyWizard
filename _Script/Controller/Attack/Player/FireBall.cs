using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FireBall : MonoBehaviour
{
    private Vector3 _direction;
    private Collider _enemy;
    private float _destroyTime = 1f;
    private float _delayTime = 0.35f;
    private bool _isGoing = true;
    private float _speed = 1.5f;

    private GameObject Ground;
    public GameObject FireBoomEffect;

    private AudioSource _audioSource;
    public AudioClip _fireBall;


    public void SetData(Vector3 dir, GameObject fireGround)
    {
        _direction = dir;
        Ground = fireGround;
        transform.rotation = Quaternion.LookRotation(_direction); // 발사 방향으로 회전
    }

    void Start()
    {
        _audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (_isGoing)
            transform.position += _direction * GameManager.Instance.PlayerAttackFlyingSpeed * _speed * Time.deltaTime;
    }

    IEnumerator FireBallDelay()
    {
        yield return new WaitForSeconds(_delayTime);
        _isGoing=true;
        _audioSource.clip = _fireBall;
        _audioSource.Play();
    }

    void OnTriggerEnter(Collider other)
    {  
        if (other.gameObject == Ground)
        {
            Destroy(gameObject);

            float fireBallLevel = GameManager.Instance.playerData._skillLevel._fireballLevel;

            //effect 생성
            GameObject obj = Instantiate(FireBoomEffect,
                                        other.gameObject.transform.position, 
                                        Quaternion.identity, 
                                        other.transform.parent.transform);

            obj.transform.localScale += new Vector3(fireBallLevel / 10, fireBallLevel / 10, fireBallLevel / 10);

            Destroy(obj, _destroyTime);

            //TODO 발판 기준 데미지 적용
            other.gameObject.GetComponent<FireBallGround>().Destroy(); 
        } 
    } 
}
