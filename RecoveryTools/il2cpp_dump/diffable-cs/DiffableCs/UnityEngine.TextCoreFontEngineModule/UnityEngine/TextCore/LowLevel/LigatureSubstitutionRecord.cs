namespace UnityEngine.TextCore.LowLevel;

[Token(Token = "0x2000018")]
[UsedByNativeCode]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.TextCoreTextEngineModule", "UnityEditor.TextCoreTextEngineModule"})]
internal struct LigatureSubstitutionRecord : IEquatable<LigatureSubstitutionRecord>
{
	[FieldOffset(Offset = "0x0")]
	[NativeName("componentGlyphs")]
	[SerializeField]
	[Token(Token = "0x400008C")]
	private UInt32[] m_ComponentGlyphIDs; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[NativeName("ligatureGlyph")]
	[SerializeField]
	[Token(Token = "0x400008D")]
	private uint m_LigatureGlyphID; //Field offset: 0x8

	[Token(Token = "0x17000039")]
	public UInt32[] componentGlyphIDs
	{
		[Address(RVA = "0x1ACB0BC", Offset = "0x1ACB0BC", Length = "0x8")]
		[Token(Token = "0x60000A6")]
		 get { } //Length: 8
		[Address(RVA = "0x1ACB0C4", Offset = "0x1ACB0C4", Length = "0x8")]
		[Token(Token = "0x60000A7")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700003A")]
	public uint ligatureGlyphID
	{
		[Address(RVA = "0x1ACB0CC", Offset = "0x1ACB0CC", Length = "0x8")]
		[Token(Token = "0x60000A8")]
		 get { } //Length: 8
		[Address(RVA = "0x1ACB0D4", Offset = "0x1ACB0D4", Length = "0x8")]
		[Token(Token = "0x60000A9")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1ACB0DC", Offset = "0x1ACB0DC", Length = "0x18")]
	[Token(Token = "0x60000AA")]
	public override bool Equals(LigatureSubstitutionRecord other) { }

	[Address(RVA = "0x1ACB150", Offset = "0x1ACB150", Length = "0x7C")]
	[Token(Token = "0x60000AB")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1ACB0BC", Offset = "0x1ACB0BC", Length = "0x8")]
	[Token(Token = "0x60000A6")]
	public UInt32[] get_componentGlyphIDs() { }

	[Address(RVA = "0x1ACB0CC", Offset = "0x1ACB0CC", Length = "0x8")]
	[Token(Token = "0x60000A8")]
	public uint get_ligatureGlyphID() { }

	[Address(RVA = "0x1ACB1CC", Offset = "0x1ACB1CC", Length = "0x1C")]
	[Token(Token = "0x60000AC")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1ACB0F4", Offset = "0x1ACB0F4", Length = "0x5C")]
	[Token(Token = "0x60000AD")]
	public static bool op_Equality(LigatureSubstitutionRecord lhs, LigatureSubstitutionRecord rhs) { }

	[Address(RVA = "0x1ACB0C4", Offset = "0x1ACB0C4", Length = "0x8")]
	[Token(Token = "0x60000A7")]
	public void set_componentGlyphIDs(UInt32[] value) { }

	[Address(RVA = "0x1ACB0D4", Offset = "0x1ACB0D4", Length = "0x8")]
	[Token(Token = "0x60000A9")]
	public void set_ligatureGlyphID(uint value) { }

}

