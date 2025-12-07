namespace WebApplication1.API_Request_Model
{
    public class LoginRequest
    {
        public string user_name { get; set; }=string.Empty;
        public string password { get; set; } = string.Empty;
        public int otp { get; set; } 
        public bool remeberMe { get; set; }
    }

    public class RefreshTokenRequest
    {
        public string Token { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;
    }

}
