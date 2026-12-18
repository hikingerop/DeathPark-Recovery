namespace Unity.Services.Core.Configuration;

[Token(Token = "0x200000C")]
internal static class StreamingAssetsUtils
{

	[Address(RVA = "0x19998B0", Offset = "0x19998B0", Length = "0x98")]
	[Token(Token = "0x6000018")]
	public static Task<String> GetFileTextFromStreamingAssetsAsync(string path) { }

}

