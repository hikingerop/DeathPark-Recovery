namespace System.Net.Security;

[Token(Token = "0x20002BD")]
public enum EncryptionPolicy
{
	RequireEncryption = 0,
	AllowNoEncryption = 1,
	NoEncryption = 2,
}

