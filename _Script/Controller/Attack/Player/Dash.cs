using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Dash : MonoBehaviour
{
    private bool isCheck = true;
    private float _destroyDelay = 0.7f;
    // Update is called once per frame
    void Update()
    {
        if (isCheck)
        {
            if (SkillManager.Instance.isUseDash)
            {
                transform.position = GameManager.Instance.playerData._obj.transform.position;
            }
            else
            {
                isCheck = false;
                Destroy(gameObject, _destroyDelay);
            }
        }
    }
}
