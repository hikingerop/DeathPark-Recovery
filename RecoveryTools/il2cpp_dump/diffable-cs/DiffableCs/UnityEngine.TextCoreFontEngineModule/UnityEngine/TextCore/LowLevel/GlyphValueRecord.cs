namespace UnityEngine.TextCore.LowLevel;

[Token(Token = "0x2000010")]
[UsedByNativeCode]
public struct GlyphValueRecord : IEquatable<GlyphValueRecord>
{
	[FieldOffset(Offset = "0x0")]
	[NativeName("xPlacement")]
	[SerializeField]
	[Token(Token = "0x4000075")]
	private float m_XPlacement; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[NativeName("yPlacement")]
	[SerializeField]
	[Token(Token = "0x4000076")]
	private float m_YPlacement; //Field offset: 0x4
	[FieldOffset(Offset = "0x8")]
	[NativeName("xAdvance")]
	[SerializeField]
	[Token(Token = "0x4000077")]
	private float m_XAdvance; //Field offset: 0x8
	[FieldOffset(Offset = "0xC")]
	[NativeName("yAdvance")]
	[SerializeField]
	[Token(Token = "0x4000078")]
	private float m_YAdvance; //Field offset: 0xC

	[Token(Token = "0x17000026")]
	public float xAdvance
	{
		[Address(RVA = "0x1ACAAC4", Offset = "0x1ACAAC4", Length = "0x8")]
		[Token(Token = "0x600007A")]
		 get { } //Length: 8
		[Address(RVA = "0x1ACAACC", Offset = "0x1ACAACC", Length = "0x8")]
		[Token(Token = "0x600007B")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000024")]
	public float xPlacement
	{
		[Address(RVA = "0x1ACAAA4", Offset = "0x1ACAAA4", Length = "0x8")]
		[Token(Token = "0x6000076")]
		 get { } //Length: 8
		[Address(RVA = "0x1ACAAAC", Offset = "0x1ACAAAC", Length = "0x8")]
		[Token(Token = "0x6000077")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000027")]
	public float yAdvance
	{
		[Address(RVA = "0x1ACAAD4", Offset = "0x1ACAAD4", Length = "0x8")]
		[Token(Token = "0x600007C")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000025")]
	public float yPlacement
	{
		[Address(RVA = "0x1ACAAB4", Offset = "0x1ACAAB4", Length = "0x8")]
		[Token(Token = "0x6000078")]
		 get { } //Length: 8
		[Address(RVA = "0x1ACAABC", Offset = "0x1ACAABC", Length = "0x8")]
		[Token(Token = "0x6000079")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1ACAB54", Offset = "0x1ACAB54", Length = "0x78")]
	[Token(Token = "0x600007F")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1ACABCC", Offset = "0x1ACABCC", Length = "0xA8")]
	[Token(Token = "0x6000080")]
	public override bool Equals(GlyphValueRecord other) { }

	[Address(RVA = "0x1ACAAC4", Offset = "0x1ACAAC4", Length = "0x8")]
	[Token(Token = "0x600007A")]
	public float get_xAdvance() { }

	[Address(RVA = "0x1ACAAA4", Offset = "0x1ACAAA4", Length = "0x8")]
	[Token(Token = "0x6000076")]
	public float get_xPlacement() { }

	[Address(RVA = "0x1ACAAD4", Offset = "0x1ACAAD4", Length = "0x8")]
	[Token(Token = "0x600007C")]
	public float get_yAdvance() { }

	[Address(RVA = "0x1ACAAB4", Offset = "0x1ACAAB4", Length = "0x8")]
	[Token(Token = "0x6000078")]
	public float get_yPlacement() { }

	[Address(RVA = "0x1ACAAF0", Offset = "0x1ACAAF0", Length = "0x64")]
	[Token(Token = "0x600007E")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1ACAADC", Offset = "0x1ACAADC", Length = "0x14")]
	[Token(Token = "0x600007D")]
	public static GlyphValueRecord op_Addition(GlyphValueRecord a, GlyphValueRecord b) { }

	[Address(RVA = "0x1ACAACC", Offset = "0x1ACAACC", Length = "0x8")]
	[Token(Token = "0x600007B")]
	public void set_xAdvance(float value) { }

	[Address(RVA = "0x1ACAAAC", Offset = "0x1ACAAAC", Length = "0x8")]
	[Token(Token = "0x6000077")]
	public void set_xPlacement(float value) { }

	[Address(RVA = "0x1ACAABC", Offset = "0x1ACAABC", Length = "0x8")]
	[Token(Token = "0x6000079")]
	public void set_yPlacement(float value) { }

}

