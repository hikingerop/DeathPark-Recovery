namespace Firebase.RemoteConfig;

[Token(Token = "0x2000013")]
internal sealed class RemoteConfigUtil
{
	[Token(Token = "0x2000014")]
	public sealed class ConfigUpdateDelegate : MulticastDelegate
	{

		[Address(RVA = "0xEE92C0", Offset = "0xEE92C0", Length = "0xA0")]
		[Token(Token = "0x6000074")]
		public ConfigUpdateDelegate(object object, IntPtr method) { }

		[Address(RVA = "0xEEBECC", Offset = "0xEEBECC", Length = "0x14")]
		[Token(Token = "0x6000075")]
		public override void Invoke(string appName, IntPtr configUpdatePtr, int error) { }

	}


	[Address(RVA = "0xEE7BCC", Offset = "0xEE7BCC", Length = "0xD50")]
	[Token(Token = "0x6000073")]
	internal static StringStringMap ConvertDictionaryToMap(IDictionary<String, Object> oldMap) { }

}

