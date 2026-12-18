namespace UnityEngine.TextCore.LowLevel;

[DebuggerDisplay("First glyphIndex = {m_FirstAdjustmentRecord.m_GlyphIndex},  Second glyphIndex = {m_SecondAdjustmentRecord.m_GlyphIndex}")]
[Token(Token = "0x2000012")]
[UsedByNativeCode]
public struct GlyphPairAdjustmentRecord : IEquatable<GlyphPairAdjustmentRecord>
{
	[FieldOffset(Offset = "0x0")]
	[NativeName("firstAdjustmentRecord")]
	[SerializeField]
	[Token(Token = "0x400007B")]
	private GlyphAdjustmentRecord m_FirstAdjustmentRecord; //Field offset: 0x0
	[FieldOffset(Offset = "0x14")]
	[NativeName("secondAdjustmentRecord")]
	[SerializeField]
	[Token(Token = "0x400007C")]
	private GlyphAdjustmentRecord m_SecondAdjustmentRecord; //Field offset: 0x14
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	[Token(Token = "0x400007D")]
	private FontFeatureLookupFlags m_FeatureLookupFlags; //Field offset: 0x28

	[Token(Token = "0x1700002C")]
	public FontFeatureLookupFlags featureLookupFlags
	{
		[Address(RVA = "0x1ACAE64", Offset = "0x1ACAE64", Length = "0x8")]
		[Token(Token = "0x600008A")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700002A")]
	public GlyphAdjustmentRecord firstAdjustmentRecord
	{
		[Address(RVA = "0x1ACAE28", Offset = "0x1ACAE28", Length = "0x14")]
		[Token(Token = "0x6000087")]
		 get { } //Length: 20
		[Address(RVA = "0x1ACAE3C", Offset = "0x1ACAE3C", Length = "0x14")]
		[Token(Token = "0x6000088")]
		 set { } //Length: 20
	}

	[Token(Token = "0x1700002B")]
	public GlyphAdjustmentRecord secondAdjustmentRecord
	{
		[Address(RVA = "0x1ACAE50", Offset = "0x1ACAE50", Length = "0x14")]
		[Token(Token = "0x6000089")]
		 get { } //Length: 20
	}

	[Address(RVA = "0x1ACAED8", Offset = "0x1ACAED8", Length = "0x80")]
	[ExcludeFromDocs]
	[Token(Token = "0x600008C")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1ACAF58", Offset = "0x1ACAF58", Length = "0xA4")]
	[ExcludeFromDocs]
	[Token(Token = "0x600008D")]
	public override bool Equals(GlyphPairAdjustmentRecord other) { }

	[Address(RVA = "0x1ACAE64", Offset = "0x1ACAE64", Length = "0x8")]
	[Token(Token = "0x600008A")]
	public FontFeatureLookupFlags get_featureLookupFlags() { }

	[Address(RVA = "0x1ACAE28", Offset = "0x1ACAE28", Length = "0x14")]
	[Token(Token = "0x6000087")]
	public GlyphAdjustmentRecord get_firstAdjustmentRecord() { }

	[Address(RVA = "0x1ACAE50", Offset = "0x1ACAE50", Length = "0x14")]
	[Token(Token = "0x6000089")]
	public GlyphAdjustmentRecord get_secondAdjustmentRecord() { }

	[Address(RVA = "0x1ACAE6C", Offset = "0x1ACAE6C", Length = "0x6C")]
	[ExcludeFromDocs]
	[Token(Token = "0x600008B")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1ACAE3C", Offset = "0x1ACAE3C", Length = "0x14")]
	[Token(Token = "0x6000088")]
	public void set_firstAdjustmentRecord(GlyphAdjustmentRecord value) { }

}

