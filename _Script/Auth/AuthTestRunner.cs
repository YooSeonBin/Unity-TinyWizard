using UnityEngine;

public class AuthTestRunner : MonoBehaviour
{
    public AuthApi api;

    private void Start()
    {
        // Inspector에서 api 연결하거나, 자동으로 찾기
        if (api == null) api = GetComponent<AuthApi>();

        // 1) 회원가입(이미 있으면 409)
        StartCoroutine(api.Register("sunbin3", "1234", (res, status, raw) =>
        {
            Debug.Log($"[REGISTER] status={status}, parsed={(res != null ? res.result : "null")}, raw={raw}");
        }));

        // 2) 로그인(성공하면 토큰 저장됨)
        StartCoroutine(api.Login("sunbin3", "1234", (res, status, raw) =>
        {
            Debug.Log($"[LOGIN] status={status}, result={(res != null ? res.result : "null")}, token={(res != null ? res.accessToken : "null")}, raw={raw}");

            // 3) 토큰으로 내 정보 확인
            StartCoroutine(api.GetMe((me, meStatus, meRaw) =>
            {
                Debug.Log($"[ME] status={meStatus}, username={(me != null ? me.username : "null")}, raw={meRaw}");
            }));
        }));
    }
}
