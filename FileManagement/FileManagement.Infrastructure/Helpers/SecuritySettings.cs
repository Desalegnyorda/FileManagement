namespace FileManagement.Core.Settings
{
    public class SecuritySettings
    {
        public string EncryptionKey { get; set; } = string.Empty;
        public string EncryptionIV { get; set; } = string.Empty;
    }
}
