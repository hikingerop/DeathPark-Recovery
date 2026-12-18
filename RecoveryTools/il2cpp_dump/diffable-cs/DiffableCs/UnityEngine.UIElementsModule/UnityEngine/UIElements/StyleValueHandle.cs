namespace UnityEngine.UIElements;

[Token(Token = "0x2000442")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
internal struct StyleValueHandle
{
	[FieldOffset(Offset = "0x0")]
	[SerializeField]
	[Token(Token = "0x4000DF2")]
	private StyleValueType m_ValueType; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[SerializeField]
	[Token(Token = "0x4000DF3")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal int valueIndex; //Field offset: 0x4

	[Token(Token = "0x1700088D")]
	public internal StyleValueType valueType
	{
		[Address(RVA = "0x1B8C3B0", Offset = "0x1B8C3B0", Length = "0x8")]
		[Token(Token = "0x6001FBF")]
		 get { } //Length: 8
		[Address(RVA = "0x1B8CEE4", Offset = "0x1B8CEE4", Length = "0x8")]
		[Token(Token = "0x6001FC0")]
		internal set { } //Length: 8
	}

	[Address(RVA = "0x1B8C3B0", Offset = "0x1B8C3B0", Length = "0x8")]
	[Token(Token = "0x6001FBF")]
	public StyleValueType get_valueType() { }

	[Address(RVA = "0x1B8CEE4", Offset = "0x1B8CEE4", Length = "0x8")]
	[Token(Token = "0x6001FC0")]
	internal void set_valueType(StyleValueType value) { }

}

