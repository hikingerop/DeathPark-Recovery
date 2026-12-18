namespace System.Security.Cryptography;

[Token(Token = "0x20000CD")]
internal enum AsnDecodeStatus
{
	NotDecoded = -1,
	Ok = 0,
	BadAsn = 1,
	BadTag = 2,
	BadLength = 3,
	InformationNotAvailable = 4,
}

