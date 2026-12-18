namespace UnityEngine.TextCore.LowLevel;

[Token(Token = "0x2000011")]
[UsedByNativeCode]
public struct GlyphAdjustmentRecord : IEquatable<GlyphAdjustmentRecord>
{
	[FieldOffset(Offset = "0x0")]
	[NativeName("glyphIndex")]
	[SerializeField]
	[Token(Token = "0x4000079")]
	private uint m_GlyphIndex; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[NativeName("glyphValueRecord")]
	[SerializeField]
	[Token(Token = "0x400007A")]
	private GlyphValueRecord m_GlyphValueRecord; //Field offset: 0x4

	[Token(Token = "0x17000028")]
	public uint glyphIndex
	{
		[Address(RVA = "0x1ACAC74", Offset = "0x1ACAC74", Length = "0x8")]
		[Token(Token = "0x6000081")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000029")]
	public GlyphValueRecord glyphValueRecord
	{
		[Address(RVA = "0x1ACAC7C", Offset = "0x1ACAC7C", Length = "0xC")]
		[Token(Token = "0x6000082")]
		 get { } //Length: 12
	}

	[Address(RVA = "0x1ACAC88", Offset = "0x1ACAC88", Length = "0x10")]
	[Token(Token = "0x6000083")]
	public GlyphAdjustmentRecord(uint glyphIndex, GlyphValueRecord glyphValueRecord) { }

	[Address(RVA = "0x1ACAD04", Offset = "0x1ACAD04", Length = "0x80")]
	[ExcludeFromDocs]
	[Token(Token = "0x6000085")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1ACAD84", Offset = "0x1ACAD84", Length = "0xA4")]
	[ExcludeFromDocs]
	[Token(Token = "0x6000086")]
	public override bool Equals(GlyphAdjustmentRecord other) { }

	[Address(RVA = "0x1ACAC74", Offset = "0x1ACAC74", Length = "0x8")]
	[Token(Token = "0x6000081")]
	public uint get_glyphIndex() { }

	[Address(RVA = "0x1ACAC7C", Offset = "0x1ACAC7C", Length = "0xC")]
	[Token(Token = "0x6000082")]
	public GlyphValueRecord get_glyphValueRecord() { }

	[Address(RVA = "0x1ACAC98", Offset = "0x1ACAC98", Length = "0x6C")]
	[ExcludeFromDocs]
	[Token(Token = "0x6000084")]
	public virtual int GetHashCode() { }

}

