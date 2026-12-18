namespace Mono;

[Flags]
[Token(Token = "0x200000E")]
internal enum CertificateImportFlags
{
	None = 0,
	DisableNativeBackend = 1,
	DisableAutomaticFallback = 2,
}

