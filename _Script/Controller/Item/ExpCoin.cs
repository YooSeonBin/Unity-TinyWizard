using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ExpCoin : MonoBehaviour
{
    private float _baseExp = 1f;
    private float _baseScaleXYZ = 0.06f;
    private float _setY = 0.5f;
    private float _speed = 10f;


    Rigidbody _rb;
    Collider _cd;

    void Start()
    {
        _rb = GetComponent<Rigidbody>(); 
    }
    public void SetData(float exp) // 몬스터별 경험치 세팅
    {
        _baseExp = exp;
        exp = exp > 5 ? 5 : exp;
        transform.position += new Vector3(0, _setY, 0);
        transform.localScale = new Vector3(_baseScaleXYZ * exp, _baseScaleXYZ * exp, _baseScaleXYZ * exp);
        transform.GetComponent<ItemRotate>().enabled = true;
    }

    void Update()
    { 
        float dist = Vector3.Distance(GameManager.Instance.playerData._obj.transform.position, transform.position);

        if(dist+2f < GameManager.Instance.PlayerAttackRadius)
        {
            transform.GetComponent<ItemRotate>().enabled = false;
            transform.rotation = Quaternion.identity;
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
            GameManager.Instance.AddExp(_baseExp);
        }
    } 
}
