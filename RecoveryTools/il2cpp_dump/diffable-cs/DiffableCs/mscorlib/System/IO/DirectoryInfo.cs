namespace System.IO;

[Token(Token = "0x2000626")]
public sealed class DirectoryInfo : FileSystemInfo
{

	[Address(RVA = "0x1260464", Offset = "0x1260464", Length = "0x48")]
	[Token(Token = "0x6002E24")]
	internal DirectoryInfo(string originalPath, string fullPath = null, string fileName = null, bool isNormalized = false) { }

	[Address(RVA = "0x1260C84", Offset = "0x1260C84", Length = "0x4")]
	[Token(Token = "0x6002E26")]
	private DirectoryInfo(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x1260A08", Offset = "0x1260A08", Length = "0x27C")]
	[Token(Token = "0x6002E25")]
	private void Init(string originalPath, string fullPath = null, string fileName = null, bool isNormalized = false) { }

}

