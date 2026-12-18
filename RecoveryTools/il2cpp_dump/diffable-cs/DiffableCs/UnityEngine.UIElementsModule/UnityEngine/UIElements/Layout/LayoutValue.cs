namespace UnityEngine.UIElements.Layout;

[Token(Token = "0x20005B3")]
internal struct LayoutValue
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400148B")]
	private float value; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x400148C")]
	private LayoutUnit unit; //Field offset: 0x4

	[Token(Token = "0x17000A26")]
	public LayoutUnit Unit
	{
		[Address(RVA = "0x1BF350C", Offset = "0x1BF350C", Length = "0x8")]
		[Token(Token = "0x60027BB")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000A27")]
	public float Value
	{
		[Address(RVA = "0x1BF3514", Offset = "0x1BF3514", Length = "0x8")]
		[Token(Token = "0x60027BC")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1BF1180", Offset = "0x1BF1180", Length = "0xC")]
	[Token(Token = "0x60027C2")]
	public static LayoutValue Auto() { }

	[Address(RVA = "0x1BF351C", Offset = "0x1BF351C", Length = "0x60")]
	[Token(Token = "0x60027BE")]
	public bool Equals(LayoutValue other) { }

	[Address(RVA = "0x1BF357C", Offset = "0x1BF357C", Length = "0x7C")]
	[Token(Token = "0x60027BF")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1BF350C", Offset = "0x1BF350C", Length = "0x8")]
	[Token(Token = "0x60027BB")]
	public LayoutUnit get_Unit() { }

	[Address(RVA = "0x1BF3514", Offset = "0x1BF3514", Length = "0x8")]
	[Token(Token = "0x60027BC")]
	public float get_Value() { }

	[Address(RVA = "0x1BF35F8", Offset = "0x1BF35F8", Length = "0x3C")]
	[Token(Token = "0x60027C0")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1BF3634", Offset = "0x1BF3634", Length = "0x20")]
	[Token(Token = "0x60027C4")]
	public static LayoutValue op_Implicit(float value) { }

	[Address(RVA = "0x1BF120C", Offset = "0x1BF120C", Length = "0x20")]
	[Token(Token = "0x60027C3")]
	public static LayoutValue Percent(float value) { }

	[Address(RVA = "0x1BF118C", Offset = "0x1BF118C", Length = "0x20")]
	[Token(Token = "0x60027BD")]
	public static LayoutValue Point(float value) { }

	[Address(RVA = "0x1BF122C", Offset = "0x1BF122C", Length = "0x8")]
	[Token(Token = "0x60027C1")]
	public static LayoutValue Undefined() { }

}

