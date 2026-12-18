namespace UnityEngine.UIElements;

[Token(Token = "0x2000436")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
internal class StyleProperty
{
	[FieldOffset(Offset = "0x10")]
	[SerializeField]
	[Token(Token = "0x4000DB4")]
	private string m_Name; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	[Token(Token = "0x4000DB5")]
	private int m_Line; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	[Token(Token = "0x4000DB6")]
	private StyleValueHandle[] m_Values; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000DB7")]
	internal bool isCustomProperty; //Field offset: 0x28
	[FieldOffset(Offset = "0x29")]
	[Token(Token = "0x4000DB8")]
	internal bool requireVariableResolve; //Field offset: 0x29

	[Token(Token = "0x1700087F")]
	public string name
	{
		[Address(RVA = "0x1B8B518", Offset = "0x1B8B518", Length = "0x8")]
		[Token(Token = "0x6001F7E")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000880")]
	public StyleValueHandle[] values
	{
		[Address(RVA = "0x1B8B520", Offset = "0x1B8B520", Length = "0x8")]
		[Token(Token = "0x6001F7F")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1B8B528", Offset = "0x1B8B528", Length = "0x8")]
	[Token(Token = "0x6001F80")]
	public StyleProperty() { }

	[Address(RVA = "0x1B8B518", Offset = "0x1B8B518", Length = "0x8")]
	[Token(Token = "0x6001F7E")]
	public string get_name() { }

	[Address(RVA = "0x1B8B520", Offset = "0x1B8B520", Length = "0x8")]
	[Token(Token = "0x6001F7F")]
	public StyleValueHandle[] get_values() { }

}

