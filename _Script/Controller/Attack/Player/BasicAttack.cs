using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEditor.PackageManager;
using UnityEngine;

public class BasicAttack : MonoBehaviour
{
    private Vector3 _direction;
    private float _destroyTime = 3f;

    public void SetDirection(Vector3 dir)
    {
        _direction = dir;
        transform.rotation = Quaternion.LookRotation(_direction); // 발사 방향으로 회전
    }
    void Start()
    {
        Destroy(gameObject, _destroyTime);
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += _direction * GameManager.Instance.PlayerAttackFlyingSpeed * Time.deltaTime;
    }

    void OnTriggerEnter(Collider other)
    {
        if(!other.gameObject.CompareTag("Skill"))
            Destroy(gameObject);

        if (other.gameObject.GetComponent<Monster>() != null)
        {
            if(!other.gameObject.GetComponent<Monster>().GetIsDie)
                other.gameObject.GetComponent<Monster>().TakeDamage(GameManager.Instance.PlayerAttackForce); 
        }
    }
}
