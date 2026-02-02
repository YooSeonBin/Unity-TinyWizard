using System;
using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

public class AuthApi : MonoBehaviour
{
    private const string BASE_URL = "http://localhost:8081";
     
    private const string TOKEN_KEY = ""; //리턴으로 뱉어진 토큰값

    public class RegisterRequest // 회원가입용
    {
        public string username;
        public string password;
    }

    public class RegisterResponse // 회원가입 리턴용
    {
        public string result; 
    }

    public class LoginRequest // 로그인 용
    {
        public string username;
        public string password;
    }

    [Serializable]
    public class LoginResponse // 로그인 리턴용
    {
        public string result;        // OK / FAIL
        public string reason;        // optional
        public string accessToken;   // JWT
        public string tokenType;     // Bearer
    }

    [Serializable]
    public class MeResponse // 본인 정보 체크용
    {
        public long id;
        public string username;
    }

    // =========================
    // Public APIs
    // =========================

    public IEnumerator Register(string username, string password, Action<RegisterResponse, long, string> onDone)
    {
        var reqObj = new RegisterRequest { username = username, password = password }; //값 담기
        string json = JsonUtility.ToJson(reqObj); //담긴 값 json으로 변환

        using var req = new UnityWebRequest($"{BASE_URL}/api/auth/register", "POST"); //목적지 지정
        req.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(json)); //post 값 담기
        req.downloadHandler = new DownloadHandlerBuffer(); // 버퍼설정 (기본 설정개념)
        req.SetRequestHeader("Content-Type", "application/json"); // header 추가

        yield return req.SendWebRequest();

        long status = req.responseCode;
        string body = req.downloadHandler.text;

        RegisterResponse parsed = null;
        if (!string.IsNullOrEmpty(body))
        {
            try { parsed = JsonUtility.FromJson<RegisterResponse>(body); } // 리턴값 parsed에 저장
            catch { /* ignore */ }
        }

        onDone?.Invoke(parsed, status, body); // 해당 함수 호출한 곳으로 리턴
    }

    public IEnumerator Login(string username, string password, Action<LoginResponse, long, string> onDone)
    {
        var reqObj = new LoginRequest { username = username, password = password };
        string json = JsonUtility.ToJson(reqObj);

        using var req = new UnityWebRequest($"{BASE_URL}/api/auth/login", "POST");
        req.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(json));
        req.downloadHandler = new DownloadHandlerBuffer();
        req.SetRequestHeader("Content-Type", "application/json");

        yield return req.SendWebRequest();

        long status = req.responseCode;
        string body = req.downloadHandler.text;

        LoginResponse parsed = null;
        if (!string.IsNullOrEmpty(body))
        {
            try { parsed = JsonUtility.FromJson<LoginResponse>(body); }
            catch { /* ignore */ }
        }

        if (status == 200 && parsed != null && parsed.result == "OK" && !string.IsNullOrEmpty(parsed.accessToken))
        {
            SaveToken(parsed.accessToken);
        }

        onDone?.Invoke(parsed, status, body);
    }

    public IEnumerator GetMe(Action<MeResponse, long, string> onDone)
    {
        using var req = new UnityWebRequest($"{BASE_URL}/api/me", "GET");
        req.downloadHandler = new DownloadHandlerBuffer();

        string token = LoadToken();
        if (!string.IsNullOrEmpty(token))
        {
            req.SetRequestHeader("Authorization", $"Bearer {token}");
        }

        yield return req.SendWebRequest();

        long status = req.responseCode;
        string body = req.downloadHandler.text;

        MeResponse parsed = null;
        if (status == 200 && !string.IsNullOrEmpty(body))
        {
            try { parsed = JsonUtility.FromJson<MeResponse>(body); }
            catch { /* ignore */ }
        }

        onDone?.Invoke(parsed, status, body);
    }

    public void Logout() //로그아웃
    {
        PlayerPrefs.DeleteKey("TOKEN_KEY");
    }
     

    private static void SaveToken(string token) //로그인 성공시 토큰값 저장
    {
        PlayerPrefs.SetString("TOKEN_KEY", token);
        PlayerPrefs.Save();
    }

    private static string LoadToken() // 저장된 토큰 확인
    {
        return PlayerPrefs.GetString("TOKEN_KEY", "");
    }
}
