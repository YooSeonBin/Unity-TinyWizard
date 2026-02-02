using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class CameraController : MonoBehaviour
{
    public GameObject target;
    private Vector3 _offset;


    private float rotationSpeed = 5f;
    private float followSpeed = 10f;
    private float minYAngle = 85f; //최소각도
    private float maxYAngle = 135f; //최대 각도

    private float currentX = 0f;
    private float currentY = 20f;

    // 줌 관련
    private float zoomSpeed = 5f;
    private float minZoom = 6f;   // 가까운 거리
    private float maxZoom = 10f;  // 먼 거리
    void Start()
    {
        transform.position = new Vector3(target.transform.position.x, target.transform.position.y + 9, target.transform.position.z - 3);
        _offset = transform.position - target.transform.position;
    }
    void LateUpdate()
    {
        if (GameManager.Instance.isChoice || !GameManager.Instance.isPlaying)
            return;

        if (target == null)
            return;

        float scroll = Input.GetAxis("Mouse ScrollWheel"); // + 앞으로 / - 뒤로
        if (scroll != 0f)
        {
            float distance = _offset.magnitude;
            distance -= scroll * zoomSpeed;
            distance = Mathf.Clamp(distance, minZoom, maxZoom);

            // offset 방향 유지 + 거리만 변경
            _offset = _offset.normalized * distance;
        }

        float mouseX = Input.GetAxis("Mouse X");
        float mouseY = Input.GetAxis("Mouse Y");

        currentX += mouseX * rotationSpeed;
        currentY += mouseY * rotationSpeed;
        currentY = Mathf.Clamp(currentY, minYAngle, maxYAngle);


        // 카메라의 회전 계산
        Quaternion rotation = Quaternion.Euler(currentY, currentX, 0);
        Vector3 desiredPosition = target.transform.position + rotation * _offset;
        desiredPosition.y += 5f;
        // 부드럽게 따라가기
        transform.position = Vector3.Lerp(transform.position, desiredPosition, Time.deltaTime * followSpeed);
        transform.LookAt(target.transform);

        if (Input.GetMouseButton(1) || Input.GetMouseButtonUp(1))
        {
            Vector3 lookDirection = new Vector3(transform.forward.x, 0, transform.forward.z);
            target.transform.rotation = Quaternion.LookRotation(lookDirection.normalized);
        }

    }
}

