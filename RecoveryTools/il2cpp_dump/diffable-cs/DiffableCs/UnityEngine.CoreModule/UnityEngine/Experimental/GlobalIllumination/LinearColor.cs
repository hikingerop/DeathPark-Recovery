namespace UnityEngine.Experimental.GlobalIllumination;

[Token(Token = "0x2000372")]
public struct LinearColor
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000B83")]
	private float m_red; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x4000B84")]
	private float m_green; //Field offset: 0x4
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000B85")]
	private float m_blue; //Field offset: 0x8
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000B86")]
	private float m_intensity; //Field offset: 0xC

	[Token(Token = "0x170002EA")]
	public float blue
	{
		[Address(RVA = "0x1A6DEC8", Offset = "0x1A6DEC8", Length = "0x8")]
		[Token(Token = "0x60012BB")]
		 get { } //Length: 8
		[Address(RVA = "0x1A6DED0", Offset = "0x1A6DED0", Length = "0xAC")]
		[Token(Token = "0x60012BC")]
		 set { } //Length: 172
	}

	[Token(Token = "0x170002E9")]
	public float green
	{
		[Address(RVA = "0x1A6DE14", Offset = "0x1A6DE14", Length = "0x8")]
		[Token(Token = "0x60012B9")]
		 get { } //Length: 8
		[Address(RVA = "0x1A6DE1C", Offset = "0x1A6DE1C", Length = "0xAC")]
		[Token(Token = "0x60012BA")]
		 set { } //Length: 172
	}

	[Token(Token = "0x170002E8")]
	public float red
	{
		[Address(RVA = "0x1A6DD60", Offset = "0x1A6DD60", Length = "0x8")]
		[Token(Token = "0x60012B7")]
		 get { } //Length: 8
		[Address(RVA = "0x1A6DD68", Offset = "0x1A6DD68", Length = "0xAC")]
		[Token(Token = "0x60012B8")]
		 set { } //Length: 172
	}

	[Address(RVA = "0x1A6E214", Offset = "0x1A6E214", Length = "0x14")]
	[Token(Token = "0x60012BE")]
	public static LinearColor Black() { }

	[Address(RVA = "0x1A6DF7C", Offset = "0x1A6DF7C", Length = "0x298")]
	[Token(Token = "0x60012BD")]
	public static LinearColor Convert(Color color, float intensity) { }

	[Address(RVA = "0x1A6DEC8", Offset = "0x1A6DEC8", Length = "0x8")]
	[Token(Token = "0x60012BB")]
	public float get_blue() { }

	[Address(RVA = "0x1A6DE14", Offset = "0x1A6DE14", Length = "0x8")]
	[Token(Token = "0x60012B9")]
	public float get_green() { }

	[Address(RVA = "0x1A6DD60", Offset = "0x1A6DD60", Length = "0x8")]
	[Token(Token = "0x60012B7")]
	public float get_red() { }

	[Address(RVA = "0x1A6DED0", Offset = "0x1A6DED0", Length = "0xAC")]
	[Token(Token = "0x60012BC")]
	public void set_blue(float value) { }

	[Address(RVA = "0x1A6DE1C", Offset = "0x1A6DE1C", Length = "0xAC")]
	[Token(Token = "0x60012BA")]
	public void set_green(float value) { }

	[Address(RVA = "0x1A6DD68", Offset = "0x1A6DD68", Length = "0xAC")]
	[Token(Token = "0x60012B8")]
	public void set_red(float value) { }

}

