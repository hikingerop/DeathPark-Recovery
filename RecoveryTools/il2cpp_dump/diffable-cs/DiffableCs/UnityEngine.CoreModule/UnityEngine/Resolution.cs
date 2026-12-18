namespace UnityEngine;

[RequiredByNativeCode]
[Token(Token = "0x20000C7")]
public struct Resolution
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000240")]
	private int m_Width; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x4000241")]
	private int m_Height; //Field offset: 0x4
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000242")]
	private RefreshRate m_RefreshRate; //Field offset: 0x8

	[Token(Token = "0x170000C1")]
	public int height
	{
		[Address(RVA = "0x1A04904", Offset = "0x1A04904", Length = "0x8")]
		[Token(Token = "0x60003D9")]
		 get { } //Length: 8
	}

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[Obsolete("Resolution.refreshRate is obsolete. Use refreshRateRatio instead.", False)]
	[Token(Token = "0x170000C2")]
	public int refreshRate
	{
		[Address(RVA = "0x1A0490C", Offset = "0x1A0490C", Length = "0xE8")]
		[Token(Token = "0x60003DA")]
		 get { } //Length: 232
	}

	[Token(Token = "0x170000C0")]
	public int width
	{
		[Address(RVA = "0x1A048FC", Offset = "0x1A048FC", Length = "0x8")]
		[Token(Token = "0x60003D8")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1A04904", Offset = "0x1A04904", Length = "0x8")]
	[Token(Token = "0x60003D9")]
	public int get_height() { }

	[Address(RVA = "0x1A0490C", Offset = "0x1A0490C", Length = "0xE8")]
	[Token(Token = "0x60003DA")]
	public int get_refreshRate() { }

	[Address(RVA = "0x1A048FC", Offset = "0x1A048FC", Length = "0x8")]
	[Token(Token = "0x60003D8")]
	public int get_width() { }

	[Address(RVA = "0x1A049F4", Offset = "0x1A049F4", Length = "0x174")]
	[Token(Token = "0x60003DB")]
	public virtual string ToString() { }

}

