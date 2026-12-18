namespace Unity.Services.Core.Configuration;

[Token(Token = "0x2000004")]
internal class ConfigurationEntry
{
	[FieldOffset(Offset = "0x10")]
	[JsonRequired]
	[SerializeField]
	[Token(Token = "0x4000001")]
	private string m_Value; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[JsonRequired]
	[SerializeField]
	[Token(Token = "0x4000002")]
	private bool m_IsReadOnly; //Field offset: 0x18

	[JsonIgnore]
	[Token(Token = "0x17000002")]
	public bool IsReadOnly
	{
		[Address(RVA = "0x1999134", Offset = "0x1999134", Length = "0x8")]
		[Token(Token = "0x6000007")]
		 get { } //Length: 8
	}

	[JsonIgnore]
	[Token(Token = "0x17000001")]
	public string Value
	{
		[Address(RVA = "0x199912C", Offset = "0x199912C", Length = "0x8")]
		[Token(Token = "0x6000006")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x199913C", Offset = "0x199913C", Length = "0x8")]
	[Token(Token = "0x6000008")]
	public ConfigurationEntry() { }

	[Address(RVA = "0x1999144", Offset = "0x1999144", Length = "0x30")]
	[Token(Token = "0x6000009")]
	public ConfigurationEntry(string value, bool isReadOnly = false) { }

	[Address(RVA = "0x1999134", Offset = "0x1999134", Length = "0x8")]
	[Token(Token = "0x6000007")]
	public bool get_IsReadOnly() { }

	[Address(RVA = "0x199912C", Offset = "0x199912C", Length = "0x8")]
	[Token(Token = "0x6000006")]
	public string get_Value() { }

	[Address(RVA = "0x1999100", Offset = "0x1999100", Length = "0x14")]
	[Token(Token = "0x600000B")]
	public static string op_Implicit(ConfigurationEntry entry) { }

	[Address(RVA = "0x19990A0", Offset = "0x19990A0", Length = "0x60")]
	[Token(Token = "0x600000C")]
	public static ConfigurationEntry op_Implicit(string value) { }

	[Address(RVA = "0x1999114", Offset = "0x1999114", Length = "0x18")]
	[Token(Token = "0x600000A")]
	public bool TrySetValue(string value) { }

}

