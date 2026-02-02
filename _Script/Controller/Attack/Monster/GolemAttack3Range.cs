using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GolemAttack3Range : MonoBehaviour
{
    private bool isLock = false;
    public GameObject Golem;
    private Vector3 _destination = Vector3.zero;
    private Material _material;
    private float _defaultA = 255f;
    private float _rgbA = 255f;
    private bool isColorUp = false;

    // Update is called once per frame

    void Start()
    {
        _material = gameObject.GetComponent<Renderer>().material;
    }

    public bool LockUp
    {
        get { return isLock; }
        set { isLock = value; }
    } 
    public Vector3 SetDestination
    {
        get { return _destination; }
        set { _destination = value; }
    }
    void Update()
    {
        if (!isLock) //안잠겼을때
        {
            float dis = Vector3.Distance(GameManager.Instance.playerData._obj.transform.position, Golem.transform.position);

            transform.localScale = new Vector3(4.2f, dis, 1f);
            transform.localPosition = new Vector3(0,0.01f, dis / 2);

            if (_rgbA == 255f)
                isColorUp = false;

            if (_rgbA == 150f)
                isColorUp = true;

            if(isColorUp) // 색상 변경
                _material.color = new Color(1f, 0, 0, ++_rgbA/_defaultA);
            else
                _material.color = new Color(1f, 0, 0, --_rgbA/_defaultA);
        }
        else // 잠겼을때
        { 
            float dis = Vector3.Distance(_destination, Golem.transform.position);

            _material.color = new Color(1f, 0, 0, _defaultA / _defaultA);
            transform.localScale = new Vector3(4.2f, dis, 1f);
            transform.localPosition = new Vector3(0, 0.01f, dis / 2);
        }
    }
}
