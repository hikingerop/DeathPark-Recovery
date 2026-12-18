namespace UnityEngine.TextCore.LowLevel;

[Token(Token = "0x2000014")]
[UsedByNativeCode]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.TextCoreTextEngineModule"})]
internal struct MarkPositionAdjustment
{
	[FieldOffset(Offset = "0x0")]
	[NativeName("xCoordinate")]
	[SerializeField]
	[Token(Token = "0x4000080")]
	private float m_XPositionAdjustment; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[NativeName("yCoordinate")]
	[SerializeField]
	[Token(Token = "0x4000081")]
	private float m_YPositionAdjustment; //Field offset: 0x4

	[Token(Token = "0x1700002F")]
	public float xPositionAdjustment
	{
		[Address(RVA = "0x1ACB01C", Offset = "0x1ACB01C", Length = "0x8")]
		[Token(Token = "0x6000092")]
		 get { } //Length: 8
		[Address(RVA = "0x1ACB024", Offset = "0x1ACB024", Length = "0x8")]
		[Token(Token = "0x6000093")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000030")]
	public float yPositionAdjustment
	{
		[Address(RVA = "0x1ACB02C", Offset = "0x1ACB02C", Length = "0x8")]
		[Token(Token = "0x6000094")]
		 get { } //Length: 8
		[Address(RVA = "0x1ACB034", Offset = "0x1ACB034", Length = "0x8")]
		[Token(Token = "0x6000095")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1ACB01C", Offset = "0x1ACB01C", Length = "0x8")]
	[Token(Token = "0x6000092")]
	public float get_xPositionAdjustment() { }

	[Address(RVA = "0x1ACB02C", Offset = "0x1ACB02C", Length = "0x8")]
	[Token(Token = "0x6000094")]
	public float get_yPositionAdjustment() { }

	[Address(RVA = "0x1ACB024", Offset = "0x1ACB024", Length = "0x8")]
	[Token(Token = "0x6000093")]
	public void set_xPositionAdjustment(float value) { }

	[Address(RVA = "0x1ACB034", Offset = "0x1ACB034", Length = "0x8")]
	[Token(Token = "0x6000095")]
	public void set_yPositionAdjustment(float value) { }

}

