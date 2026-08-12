using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LoginView : MonoBehaviour
{
    [SerializeField] private TMP_InputField usernameInput;

    [SerializeField] private TMP_InputField passwordInput;

    [SerializeField] private Button loginButton;

    [SerializeField] private TMP_Text resultText;

    private ApiClient _apiClient;

    private void Awake()
    {
        _apiClient = new ApiClient(
            "http://localhost:5002"
        );

        loginButton.onClick.AddListener(OnClickLogin);
    }

    private void OnDestroy()
    {
        loginButton.onClick.RemoveListener(OnClickLogin);
    }

    private void OnClickLogin()
    {
        LoginRequest request = new LoginRequest
        {
            username = usernameInput.text,
            password = passwordInput.text
        };

        loginButton.interactable = false;

        resultText.text = "로그인 중...";

        StartCoroutine(
            _apiClient.Post<LoginRequest, LoginResponse>(
                "/api/auth/login",
                request,
                OnLoginCompleted
                )
            );
    }

    private void OnLoginCompleted(ApiResult<LoginResponse> result)
    {
        loginButton.interactable = true;

        if (!result.IsSuccess)
        {
            if (result.Response != null)
            {
                resultText.text = $"로그인 실패: {result.Response.errorCode}";
            }
            else
            {
                resultText.text = $"통신 실패: {result.Error}";
            }
            return;
        }

        resultText.text = $"환영합니다! {result.Response.data.nickname}";
    }
}
