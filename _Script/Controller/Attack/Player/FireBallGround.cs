using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class FireBallGround : MonoBehaviour
{
    private float _damage;
    private float _radius;
    public LayerMask _enemyLayer;
    // Start is called before the first frame update
    void Start()
    {
        _damage = (GameManager.Instance.PlayerAttackForce / 2) * GameManager.Instance.playerData._skillLevel._fireballLevel;
        _radius = gameObject.transform.localScale.x/2;
    }
     
    public void Destroy()
    {
        Destroy(gameObject);
        Collider[] colliders = Physics.OverlapSphere(transform.position, _radius, _enemyLayer);

        if (colliders.Length > 0)
        {
            foreach (Collider collider in colliders)
            { 
                if (!collider.gameObject.GetComponent<Monster>().GetIsDie)
                    collider.gameObject.GetComponent<Monster>().TakeDamage(_damage);
            } 
        }
    }
}
