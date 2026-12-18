namespace Unity.Services.Core.Configuration;

[Token(Token = "0x2000009")]
internal struct SerializableProjectConfiguration
{
	[FieldOffset(Offset = "0x0")]
	[JsonRequired]
	[SerializeField]
	[Token(Token = "0x4000006")]
	internal String[] Keys; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[JsonRequired]
	[SerializeField]
	[Token(Token = "0x4000007")]
	internal ConfigurationEntry[] Values; //Field offset: 0x8

	[Token(Token = "0x17000004")]
	public static SerializableProjectConfiguration Empty
	{
		[Address(RVA = "0x19993A8", Offset = "0x19993A8", Length = "0x104")]
		[Token(Token = "0x6000013")]
		 get { } //Length: 260
	}

	[Address(RVA = "0x19993A8", Offset = "0x19993A8", Length = "0x104")]
	[Token(Token = "0x6000013")]
	public static SerializableProjectConfiguration get_Empty() { }

}

