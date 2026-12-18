namespace UnityEngine.UIElements;

[Token(Token = "0x2000437")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
internal class StyleRule
{
	[FieldOffset(Offset = "0x10")]
	[SerializeField]
	[Token(Token = "0x4000DB9")]
	private StyleProperty[] m_Properties; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	[Token(Token = "0x4000DBA")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal int line; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000DBB")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal int customPropertiesCount; //Field offset: 0x1C

	[Token(Token = "0x17000881")]
	public StyleProperty[] properties
	{
		[Address(RVA = "0x1B8B530", Offset = "0x1B8B530", Length = "0x8")]
		[Token(Token = "0x6001F81")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1B8B538", Offset = "0x1B8B538", Length = "0x8")]
	[Token(Token = "0x6001F82")]
	public StyleRule() { }

	[Address(RVA = "0x1B8B530", Offset = "0x1B8B530", Length = "0x8")]
	[Token(Token = "0x6001F81")]
	public StyleProperty[] get_properties() { }

}

