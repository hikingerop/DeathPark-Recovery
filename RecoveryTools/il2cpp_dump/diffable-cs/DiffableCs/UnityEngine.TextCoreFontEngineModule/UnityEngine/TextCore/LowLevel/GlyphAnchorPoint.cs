namespace UnityEngine.TextCore.LowLevel;

[Token(Token = "0x2000013")]
[UsedByNativeCode]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.TextCoreTextEngineModule"})]
internal struct GlyphAnchorPoint
{
	[FieldOffset(Offset = "0x0")]
	[NativeName("xPositionAdjustment")]
	[SerializeField]
	[Token(Token = "0x400007E")]
	private float m_XCoordinate; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[NativeName("yPositionAdjustment")]
	[SerializeField]
	[Token(Token = "0x400007F")]
	private float m_YCoordinate; //Field offset: 0x4

	[Token(Token = "0x1700002D")]
	public float xCoordinate
	{
		[Address(RVA = "0x1ACAFFC", Offset = "0x1ACAFFC", Length = "0x8")]
		[Token(Token = "0x600008E")]
		 get { } //Length: 8
		[Address(RVA = "0x1ACB004", Offset = "0x1ACB004", Length = "0x8")]
		[Token(Token = "0x600008F")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700002E")]
	public float yCoordinate
	{
		[Address(RVA = "0x1ACB00C", Offset = "0x1ACB00C", Length = "0x8")]
		[Token(Token = "0x6000090")]
		 get { } //Length: 8
		[Address(RVA = "0x1ACB014", Offset = "0x1ACB014", Length = "0x8")]
		[Token(Token = "0x6000091")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1ACAFFC", Offset = "0x1ACAFFC", Length = "0x8")]
	[Token(Token = "0x600008E")]
	public float get_xCoordinate() { }

	[Address(RVA = "0x1ACB00C", Offset = "0x1ACB00C", Length = "0x8")]
	[Token(Token = "0x6000090")]
	public float get_yCoordinate() { }

	[Address(RVA = "0x1ACB004", Offset = "0x1ACB004", Length = "0x8")]
	[Token(Token = "0x600008F")]
	public void set_xCoordinate(float value) { }

	[Address(RVA = "0x1ACB014", Offset = "0x1ACB014", Length = "0x8")]
	[Token(Token = "0x6000091")]
	public void set_yCoordinate(float value) { }

}

