namespace System.Runtime.Serialization.Formatters.Binary;

[Token(Token = "0x200040B")]
internal sealed class NameCache
{
	[Token(Token = "0x40010BA")]
	private static ConcurrentDictionary<String, Object> ht; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40010BB")]
	private string name; //Field offset: 0x10

	[Address(RVA = "0x11D6160", Offset = "0x11D6160", Length = "0x8C")]
	[Token(Token = "0x6001F4C")]
	private static NameCache() { }

	[Address(RVA = "0x11D6158", Offset = "0x11D6158", Length = "0x8")]
	[Token(Token = "0x6001F4B")]
	public NameCache() { }

	[Address(RVA = "0x11D6020", Offset = "0x11D6020", Length = "0xA8")]
	[Token(Token = "0x6001F49")]
	internal object GetCachedValue(string name) { }

	[Address(RVA = "0x11D60C8", Offset = "0x11D60C8", Length = "0x90")]
	[Token(Token = "0x6001F4A")]
	internal void SetCachedValue(object value) { }

}

