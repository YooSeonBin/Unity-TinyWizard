using Benjathemaker;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class HealthPotion : MonoBehaviour
{
    private float _baseExp = 1f;
    private float _baseScaleXYZ = 0.06f;
    private float _setY = 0.5f;
    private float _speed = 10f;

    public GameObject HealingEffect;


    Rigidbody _rb;
    Collider _cd;

    void Start()
    {
        _rb = GetComponent<Rigidbody>();
    } 

    void Update()
    {
        float dist = Vector3.Distance(GameManager.Instance.playerData._obj.transform.position, transform.position);

        if (dist + 2f < GameManager.Instance.PlayerAttackRadius)
        { 
            Vector3 dir = (GameManager.Instance.playerData._obj.transform.position - transform.position).normalized;
            dir.y += _setY;
            transform.Translate(dir * _speed * Time.deltaTime);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Destroy(gameObject);


            GameObject obj = Instantiate(HealingEffect,
                                        other.gameObject.transform.position,
                                        Quaternion.identity, 
                                        other.gameObject.transform);

            BuffManager.Instance.HealSoundPlay();

            Destroy(obj, 1f);

            GameManager.Instance.AddHp(GameManager.Instance.PlayerMaxHp * 0.1f);
        }
    }
}
