namespace UnityEngine.TextCore.Text;

[Token(Token = "0x200001E")]
public class FontFeatureTable
{
	[CompilerGenerated]
	[Token(Token = "0x200001F")]
	private sealed class <>c
	{
		[Token(Token = "0x400008C")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x400008D")]
		public static Func<GlyphPairAdjustmentRecord, UInt32> <>9__24_0; //Field offset: 0x8
		[Token(Token = "0x400008E")]
		public static Func<GlyphPairAdjustmentRecord, UInt32> <>9__24_1; //Field offset: 0x10
		[Token(Token = "0x400008F")]
		public static Func<MarkToBaseAdjustmentRecord, UInt32> <>9__25_0; //Field offset: 0x18
		[Token(Token = "0x4000090")]
		public static Func<MarkToBaseAdjustmentRecord, UInt32> <>9__25_1; //Field offset: 0x20
		[Token(Token = "0x4000091")]
		public static Func<MarkToMarkAdjustmentRecord, UInt32> <>9__26_0; //Field offset: 0x28
		[Token(Token = "0x4000092")]
		public static Func<MarkToMarkAdjustmentRecord, UInt32> <>9__26_1; //Field offset: 0x30

		[Address(RVA = "0x1AD0F4C", Offset = "0x1AD0F4C", Length = "0x5C")]
		[Token(Token = "0x6000040")]
		private static <>c() { }

		[Address(RVA = "0x1AD0FA8", Offset = "0x1AD0FA8", Length = "0x8")]
		[Token(Token = "0x6000041")]
		public <>c() { }

		[Address(RVA = "0x1AD0FB0", Offset = "0x1AD0FB0", Length = "0x48")]
		[Token(Token = "0x6000042")]
		internal uint <SortGlyphPairAdjustmentRecords>b__24_0(GlyphPairAdjustmentRecord s) { }

		[Address(RVA = "0x1AD0FF8", Offset = "0x1AD0FF8", Length = "0x48")]
		[Token(Token = "0x6000043")]
		internal uint <SortGlyphPairAdjustmentRecords>b__24_1(GlyphPairAdjustmentRecord s) { }

		[Address(RVA = "0x1AD1040", Offset = "0x1AD1040", Length = "0xC")]
		[Token(Token = "0x6000044")]
		internal uint <SortMarkToBaseAdjustmentRecords>b__25_0(MarkToBaseAdjustmentRecord s) { }

		[Address(RVA = "0x1AD104C", Offset = "0x1AD104C", Length = "0xC")]
		[Token(Token = "0x6000045")]
		internal uint <SortMarkToBaseAdjustmentRecords>b__25_1(MarkToBaseAdjustmentRecord s) { }

		[Address(RVA = "0x1AD1058", Offset = "0x1AD1058", Length = "0xC")]
		[Token(Token = "0x6000046")]
		internal uint <SortMarkToMarkAdjustmentRecords>b__26_0(MarkToMarkAdjustmentRecord s) { }

		[Address(RVA = "0x1AD1064", Offset = "0x1AD1064", Length = "0xC")]
		[Token(Token = "0x6000047")]
		internal uint <SortMarkToMarkAdjustmentRecords>b__26_1(MarkToMarkAdjustmentRecord s) { }

	}

	[FieldOffset(Offset = "0x10")]
	[SerializeField]
	[Token(Token = "0x4000083")]
	internal List<MultipleSubstitutionRecord> m_MultipleSubstitutionRecords; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	[Token(Token = "0x4000084")]
	internal List<LigatureSubstitutionRecord> m_LigatureSubstitutionRecords; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	[Token(Token = "0x4000085")]
	private List<GlyphPairAdjustmentRecord> m_GlyphPairAdjustmentRecords; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	[Token(Token = "0x4000086")]
	internal List<MarkToBaseAdjustmentRecord> m_MarkToBaseAdjustmentRecords; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	[Token(Token = "0x4000087")]
	internal List<MarkToMarkAdjustmentRecord> m_MarkToMarkAdjustmentRecords; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000088")]
	internal Dictionary<UInt32, List`1<LigatureSubstitutionRecord>> m_LigatureSubstitutionRecordLookup; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000089")]
	internal Dictionary<UInt32, GlyphPairAdjustmentRecord> m_GlyphPairAdjustmentRecordLookup; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400008A")]
	internal Dictionary<UInt32, MarkToBaseAdjustmentRecord> m_MarkToBaseAdjustmentRecordLookup; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x400008B")]
	internal Dictionary<UInt32, MarkToMarkAdjustmentRecord> m_MarkToMarkAdjustmentRecordLookup; //Field offset: 0x50

	[Token(Token = "0x17000008")]
	internal List<GlyphPairAdjustmentRecord> glyphPairAdjustmentRecords
	{
		[Address(RVA = "0x1AD0720", Offset = "0x1AD0720", Length = "0x8")]
		[Token(Token = "0x6000039")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000009")]
	internal List<MarkToBaseAdjustmentRecord> MarkToBaseAdjustmentRecords
	{
		[Address(RVA = "0x1AD0728", Offset = "0x1AD0728", Length = "0x8")]
		[Token(Token = "0x600003A")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x1700000A")]
	internal List<MarkToMarkAdjustmentRecord> MarkToMarkAdjustmentRecords
	{
		[Address(RVA = "0x1AD0730", Offset = "0x1AD0730", Length = "0x8")]
		[Token(Token = "0x600003B")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x1AD0738", Offset = "0x1AD0738", Length = "0x258")]
	[Token(Token = "0x600003C")]
	internal FontFeatureTable() { }

	[Address(RVA = "0x1AD0720", Offset = "0x1AD0720", Length = "0x8")]
	[Token(Token = "0x6000039")]
	internal List<GlyphPairAdjustmentRecord> get_glyphPairAdjustmentRecords() { }

	[Address(RVA = "0x1AD0728", Offset = "0x1AD0728", Length = "0x8")]
	[Token(Token = "0x600003A")]
	internal List<MarkToBaseAdjustmentRecord> get_MarkToBaseAdjustmentRecords() { }

	[Address(RVA = "0x1AD0730", Offset = "0x1AD0730", Length = "0x8")]
	[Token(Token = "0x600003B")]
	internal List<MarkToMarkAdjustmentRecord> get_MarkToMarkAdjustmentRecords() { }

	[Address(RVA = "0x1AD0990", Offset = "0x1AD0990", Length = "0x1E4")]
	[Token(Token = "0x600003D")]
	public void SortGlyphPairAdjustmentRecords() { }

	[Address(RVA = "0x1AD0B74", Offset = "0x1AD0B74", Length = "0x1EC")]
	[Token(Token = "0x600003E")]
	public void SortMarkToBaseAdjustmentRecords() { }

	[Address(RVA = "0x1AD0D60", Offset = "0x1AD0D60", Length = "0x1EC")]
	[Token(Token = "0x600003F")]
	public void SortMarkToMarkAdjustmentRecords() { }

}

