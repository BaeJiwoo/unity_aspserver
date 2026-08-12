using System;

[Serializable]
public class  LoginRequest
{
    public string username;
    public string password;
}

[Serializable]
public class UserDto
{
    public int userId;
    public string username;
    public string nickname;
    public int level;
}

[Serializable]
public class LoginResponse
{
    public bool success;
    public UserDto data;
    public string errorCode;
}