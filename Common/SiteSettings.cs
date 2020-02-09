namespace Common
{
    public class SiteSettings
    {
        public string ElmahPath { get; set; }
        public JwtSettings JwtSettings { get; set; }
        public IdentitySettings IdentitySettings { get; set; }
        public string PassKeyEncrypt { get; set; }
        public MagfaSMSSettings MagfaSMSSettings { get; set; }
    }

    public class IdentitySettings
    {
        public bool PasswordRequireDigit { get; set; }
        public int PasswordRequiredLength { get; set; }
        public bool PasswordRequireNonAlphanumic { get; set; }
        public bool PasswordRequireUppercase { get; set; }
        public bool PasswordRequireLowercase { get; set; }
        public bool RequireUniqueEmail { get; set; }
    }
    public class JwtSettings
    {
        public string SecretKey { get; set; }
        public string Encryptkey { get; set; }
        public string Issuer { get; set; }
        public string Audience { get; set; }
        public int NotBeforeMinutes { get; set; }
        public int ExpirationMinutes { get; set; }
    }
    public class MagfaSMSSettings
    {   
    
        public string username { get; set; }
        public string password { get; set; }
        public string domain { get; set; }
        public string sndNumTextBox { get; set; }
        public int udh { get; set; }
        public int coding { get; set; }
        public string chkMessageId { get; set; }
        public string proxyHost { get; set; }
        public string proxyPassword { get; set; }
        public int proxy_port { get; set; }
        public string proxyUsername { get; set; }
        public string proxyPassword { get; set; }
    }
}
