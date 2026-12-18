namespace System.Data.SqlTypes;

[Token(Token = "0x20000AD")]
[XmlSchemaProvider("GetXsdType")]
public struct SqlDecimal : INullable, IComparable, IXmlSerializable
{
	[Token(Token = "0x400038A")]
	private static readonly byte s_NUMERIC_MAX_PRECISION; //Field offset: 0x0
	[Token(Token = "0x400038B")]
	public static readonly byte MaxPrecision; //Field offset: 0x1
	[Token(Token = "0x400038C")]
	public static readonly byte MaxScale; //Field offset: 0x2
	[Token(Token = "0x400038D")]
	private static readonly byte s_bNullMask; //Field offset: 0x3
	[Token(Token = "0x400038E")]
	private static readonly byte s_bIsNull; //Field offset: 0x4
	[Token(Token = "0x400038F")]
	private static readonly byte s_bNotNull; //Field offset: 0x5
	[Token(Token = "0x4000390")]
	private static readonly byte s_bReverseNullMask; //Field offset: 0x6
	[Token(Token = "0x4000391")]
	private static readonly byte s_bSignMask; //Field offset: 0x7
	[Token(Token = "0x4000392")]
	private static readonly byte s_bPositive; //Field offset: 0x8
	[Token(Token = "0x4000393")]
	private static readonly byte s_bNegative; //Field offset: 0x9
	[Token(Token = "0x4000394")]
	private static readonly byte s_bReverseSignMask; //Field offset: 0xA
	[Token(Token = "0x4000395")]
	private static readonly uint s_uiZero; //Field offset: 0xC
	[Token(Token = "0x4000396")]
	private static readonly int s_cNumeMax; //Field offset: 0x10
	[Token(Token = "0x4000397")]
	private static readonly long s_lInt32Base; //Field offset: 0x18
	[Token(Token = "0x4000398")]
	private static readonly ulong s_ulInt32Base; //Field offset: 0x20
	[Token(Token = "0x4000399")]
	private static readonly ulong s_ulInt32BaseForMod; //Field offset: 0x28
	[Token(Token = "0x400039A")]
	internal static readonly ulong s_llMax; //Field offset: 0x30
	[Token(Token = "0x400039B")]
	private static readonly uint s_ulBase10; //Field offset: 0x38
	[Token(Token = "0x400039C")]
	private static readonly double s_DUINT_BASE; //Field offset: 0x40
	[Token(Token = "0x400039D")]
	private static readonly double s_DUINT_BASE2; //Field offset: 0x48
	[Token(Token = "0x400039E")]
	private static readonly double s_DUINT_BASE3; //Field offset: 0x50
	[Token(Token = "0x400039F")]
	private static readonly double s_DMAX_NUME; //Field offset: 0x58
	[Token(Token = "0x40003A0")]
	private static readonly uint s_DBL_DIG; //Field offset: 0x60
	[Token(Token = "0x40003A1")]
	private static readonly byte s_cNumeDivScaleMin; //Field offset: 0x64
	[Token(Token = "0x40003A2")]
	private static readonly UInt32[] s_rgulShiftBase; //Field offset: 0x68
	[Token(Token = "0x40003A3")]
	private static readonly UInt32[] s_decimalHelpersLo; //Field offset: 0x70
	[Token(Token = "0x40003A4")]
	private static readonly UInt32[] s_decimalHelpersMid; //Field offset: 0x78
	[Token(Token = "0x40003A5")]
	private static readonly UInt32[] s_decimalHelpersHi; //Field offset: 0x80
	[Token(Token = "0x40003A6")]
	private static readonly UInt32[] s_decimalHelpersHiHi; //Field offset: 0x88
	[Token(Token = "0x40003A7")]
	private static readonly Byte[] s_rgCLenFromPrec; //Field offset: 0x90
	[Token(Token = "0x40003A8")]
	private static readonly uint s_ulT1; //Field offset: 0x98
	[Token(Token = "0x40003A9")]
	private static readonly uint s_ulT2; //Field offset: 0x9C
	[Token(Token = "0x40003AA")]
	private static readonly uint s_ulT3; //Field offset: 0xA0
	[Token(Token = "0x40003AB")]
	private static readonly uint s_ulT4; //Field offset: 0xA4
	[Token(Token = "0x40003AC")]
	private static readonly uint s_ulT5; //Field offset: 0xA8
	[Token(Token = "0x40003AD")]
	private static readonly uint s_ulT6; //Field offset: 0xAC
	[Token(Token = "0x40003AE")]
	private static readonly uint s_ulT7; //Field offset: 0xB0
	[Token(Token = "0x40003AF")]
	private static readonly uint s_ulT8; //Field offset: 0xB4
	[Token(Token = "0x40003B0")]
	private static readonly uint s_ulT9; //Field offset: 0xB8
	[Token(Token = "0x40003B1")]
	private static readonly ulong s_dwlT10; //Field offset: 0xC0
	[Token(Token = "0x40003B2")]
	private static readonly ulong s_dwlT11; //Field offset: 0xC8
	[Token(Token = "0x40003B3")]
	private static readonly ulong s_dwlT12; //Field offset: 0xD0
	[Token(Token = "0x40003B4")]
	private static readonly ulong s_dwlT13; //Field offset: 0xD8
	[Token(Token = "0x40003B5")]
	private static readonly ulong s_dwlT14; //Field offset: 0xE0
	[Token(Token = "0x40003B6")]
	private static readonly ulong s_dwlT15; //Field offset: 0xE8
	[Token(Token = "0x40003B7")]
	private static readonly ulong s_dwlT16; //Field offset: 0xF0
	[Token(Token = "0x40003B8")]
	private static readonly ulong s_dwlT17; //Field offset: 0xF8
	[Token(Token = "0x40003B9")]
	private static readonly ulong s_dwlT18; //Field offset: 0x100
	[Token(Token = "0x40003BA")]
	private static readonly ulong s_dwlT19; //Field offset: 0x108
	[Token(Token = "0x40003BB")]
	public static readonly SqlDecimal Null; //Field offset: 0x110
	[Token(Token = "0x40003BC")]
	public static readonly SqlDecimal MinValue; //Field offset: 0x124
	[Token(Token = "0x40003BD")]
	public static readonly SqlDecimal MaxValue; //Field offset: 0x138
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000382")]
	internal byte _bStatus; //Field offset: 0x0
	[FieldOffset(Offset = "0x1")]
	[Token(Token = "0x4000383")]
	internal byte _bLen; //Field offset: 0x1
	[FieldOffset(Offset = "0x2")]
	[Token(Token = "0x4000384")]
	internal byte _bPrec; //Field offset: 0x2
	[FieldOffset(Offset = "0x3")]
	[Token(Token = "0x4000385")]
	internal byte _bScale; //Field offset: 0x3
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x4000386")]
	internal uint _data1; //Field offset: 0x4
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000387")]
	internal uint _data2; //Field offset: 0x8
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000388")]
	internal uint _data3; //Field offset: 0xC
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000389")]
	internal uint _data4; //Field offset: 0x10

	[Token(Token = "0x1700015E")]
	public Int32[] Data
	{
		[Address(RVA = "0x14DAF6C", Offset = "0x14DAF6C", Length = "0xFC")]
		[Token(Token = "0x6000909")]
		 get { } //Length: 252
	}

	[Token(Token = "0x1700015A")]
	public override bool IsNull
	{
		[Address(RVA = "0x14DAB60", Offset = "0x14DAB60", Length = "0x70")]
		[Token(Token = "0x6000903")]
		 get { } //Length: 112
	}

	[Token(Token = "0x1700015C")]
	public bool IsPositive
	{
		[Address(RVA = "0x14DAD84", Offset = "0x14DAD84", Length = "0xC0")]
		[Token(Token = "0x6000905")]
		 get { } //Length: 192
	}

	[Token(Token = "0x1700015D")]
	public byte Scale
	{
		[Address(RVA = "0x14DAED8", Offset = "0x14DAED8", Length = "0x94")]
		[Token(Token = "0x6000908")]
		 get { } //Length: 148
	}

	[Token(Token = "0x1700015B")]
	public decimal Value
	{
		[Address(RVA = "0x14DABD0", Offset = "0x14DABD0", Length = "0x54")]
		[Token(Token = "0x6000904")]
		 get { } //Length: 84
	}

	[Address(RVA = "0x14E00EC", Offset = "0x14E00EC", Length = "0x364")]
	[Token(Token = "0x6000943")]
	private static SqlDecimal() { }

	[Address(RVA = "0x14DA120", Offset = "0x14DA120", Length = "0x68")]
	[Token(Token = "0x60008FE")]
	private SqlDecimal(bool fNull) { }

	[Address(RVA = "0x14DA188", Offset = "0x14DA188", Length = "0x164")]
	[Token(Token = "0x60008FF")]
	public SqlDecimal(decimal value) { }

	[Address(RVA = "0x14DA2EC", Offset = "0x14DA2EC", Length = "0xD4")]
	[Token(Token = "0x6000900")]
	public SqlDecimal(int value) { }

	[Address(RVA = "0x14DA528", Offset = "0x14DA528", Length = "0xCC")]
	[Token(Token = "0x6000901")]
	public SqlDecimal(long value) { }

	[Address(RVA = "0x14DA8A0", Offset = "0x14DA8A0", Length = "0x160")]
	[Token(Token = "0x6000902")]
	private SqlDecimal(UInt32[] rglData, byte bLen, byte bPrec, byte bScale, bool fPositive) { }

	[Address(RVA = "0x14DBB90", Offset = "0x14DBB90", Length = "0x1B0")]
	[Token(Token = "0x6000920")]
	private void AddULong(uint ulAdd) { }

	[Address(RVA = "0x14DC62C", Offset = "0x14DC62C", Length = "0x350")]
	[Token(Token = "0x6000923")]
	internal void AdjustScale(int digits, bool fRound) { }

	[Address(RVA = "0x14DA3C0", Offset = "0x14DA3C0", Length = "0x168")]
	[Token(Token = "0x600091E")]
	private static byte BGetPrecUI4(uint value) { }

	[Address(RVA = "0x14DA5F4", Offset = "0x14DA5F4", Length = "0x2AC")]
	[Token(Token = "0x600091F")]
	private static byte BGetPrecUI8(ulong dwlVal) { }

	[Address(RVA = "0x14D9CD8", Offset = "0x14D9CD8", Length = "0x22C")]
	[Token(Token = "0x60008FC")]
	private byte CalculatePrecision() { }

	[Address(RVA = "0x14DAA00", Offset = "0x14DAA00", Length = "0xD8")]
	[Token(Token = "0x600092F")]
	private static void CheckValidPrecScale(byte bPrec, byte bScale) { }

	[Address(RVA = "0x14DB468", Offset = "0x14DB468", Length = "0x8")]
	[Token(Token = "0x6000938")]
	private static char ChFromDigit(uint uiDigit) { }

	[Address(RVA = "0x14DED8C", Offset = "0x14DED8C", Length = "0x264")]
	[Token(Token = "0x600092E")]
	private EComparison CompareNm(SqlDecimal snumOp) { }

	[Address(RVA = "0x14DF9C0", Offset = "0x14DF9C0", Length = "0x190")]
	[Token(Token = "0x600093C")]
	public int CompareTo(SqlDecimal value) { }

	[Address(RVA = "0x14DF8A0", Offset = "0x14DF8A0", Length = "0x120")]
	[Token(Token = "0x600093B")]
	public override int CompareTo(object value) { }

	[Address(RVA = "0x14DE9E4", Offset = "0x14DE9E4", Length = "0x1A8")]
	[Token(Token = "0x6000922")]
	private uint DivByULong(uint iDivisor) { }

	[Address(RVA = "0x14DED80", Offset = "0x14DED80", Length = "0xC")]
	[Token(Token = "0x600092A")]
	internal static ulong DWL(uint lo, uint hi) { }

	[Address(RVA = "0x14DFB50", Offset = "0x14DFB50", Length = "0x17C")]
	[Token(Token = "0x600093D")]
	public virtual bool Equals(object value) { }

	[Address(RVA = "0x14DCAE8", Offset = "0x14DCAE8", Length = "0x68")]
	[Token(Token = "0x600091C")]
	private bool FGt10_38() { }

	[Address(RVA = "0x14DE914", Offset = "0x14DE914", Length = "0x78")]
	[Token(Token = "0x600091D")]
	private bool FGt10_38(UInt32[] rglData) { }

	[Address(RVA = "0x14DAAD8", Offset = "0x14DAAD8", Length = "0x20")]
	[Token(Token = "0x600091B")]
	private bool FZero() { }

	[Address(RVA = "0x14DAF6C", Offset = "0x14DAF6C", Length = "0xFC")]
	[Token(Token = "0x6000909")]
	public Int32[] get_Data() { }

	[Address(RVA = "0x14DAB60", Offset = "0x14DAB60", Length = "0x70")]
	[Token(Token = "0x6000903")]
	public override bool get_IsNull() { }

	[Address(RVA = "0x14DAD84", Offset = "0x14DAD84", Length = "0xC0")]
	[Token(Token = "0x6000905")]
	public bool get_IsPositive() { }

	[Address(RVA = "0x14DAED8", Offset = "0x14DAED8", Length = "0x94")]
	[Token(Token = "0x6000908")]
	public byte get_Scale() { }

	[Address(RVA = "0x14DABD0", Offset = "0x14DABD0", Length = "0x54")]
	[Token(Token = "0x6000904")]
	public decimal get_Value() { }

	[Address(RVA = "0x14DFCCC", Offset = "0x14DFCCC", Length = "0x110")]
	[Token(Token = "0x600093E")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x14E0060", Offset = "0x14E0060", Length = "0x8C")]
	[Token(Token = "0x6000942")]
	public static XmlQualifiedName GetXsdType(XmlSchemaSet schemaSet) { }

	[Address(RVA = "0x14DF368", Offset = "0x14DF368", Length = "0x90")]
	[Token(Token = "0x6000934")]
	public static SqlBoolean GreaterThan(SqlDecimal x, SqlDecimal y) { }

	[Address(RVA = "0x14DED74", Offset = "0x14DED74", Length = "0x8")]
	[Token(Token = "0x600092B")]
	private static uint HI(ulong x) { }

	[Address(RVA = "0x14DC97C", Offset = "0x14DC97C", Length = "0x16C")]
	[Token(Token = "0x6000924")]
	private int LAbsCmp(SqlDecimal snumOp) { }

	[Address(RVA = "0x14DF2D8", Offset = "0x14DF2D8", Length = "0x90")]
	[Token(Token = "0x6000933")]
	public static SqlBoolean LessThan(SqlDecimal x, SqlDecimal y) { }

	[Address(RVA = "0x14DED7C", Offset = "0x14DED7C", Length = "0x4")]
	[Token(Token = "0x600092C")]
	private static uint LO(ulong x) { }

	[Address(RVA = "0x14DD9D8", Offset = "0x14DD9D8", Length = "0x834")]
	[Token(Token = "0x600092D")]
	private static void MpDiv(UInt32[] rgulU, int ciulU, UInt32[] rgulD, int ciulD, UInt32[] rgulQ, out int ciulQ, UInt32[] rgulR, out int ciulR) { }

	[Address(RVA = "0x14DB398", Offset = "0x14DB398", Length = "0xD0")]
	[Token(Token = "0x6000929")]
	private static void MpDiv1(UInt32[] rgulU, ref int ciulU, uint iulD, out uint iulR) { }

	[Address(RVA = "0x14DEB8C", Offset = "0x14DEB8C", Length = "0x64")]
	[Token(Token = "0x6000925")]
	private static void MpMove(UInt32[] rgulS, int ciulS, UInt32[] rgulD, out int ciulD) { }

	[Address(RVA = "0x14DEC74", Offset = "0x14DEC74", Length = "0x100")]
	[Token(Token = "0x6000928")]
	private static void MpMul1(UInt32[] piulD, ref int ciulD, uint iulX) { }

	[Address(RVA = "0x14DEC1C", Offset = "0x14DEC1C", Length = "0x58")]
	[Token(Token = "0x6000927")]
	private static void MpNormalize(UInt32[] rgulU, ref int ciulU) { }

	[Address(RVA = "0x14DEBF0", Offset = "0x14DEBF0", Length = "0x2C")]
	[Token(Token = "0x6000926")]
	private static void MpSet(UInt32[] rgulD, out int ciulD, uint iulN) { }

	[Address(RVA = "0x14DB988", Offset = "0x14DB988", Length = "0x208")]
	[Token(Token = "0x6000921")]
	private void MultByULong(uint uiMultiplier) { }

	[Address(RVA = "0x14DC038", Offset = "0x14DC038", Length = "0x5F4")]
	[Token(Token = "0x6000911")]
	public static SqlDecimal op_Addition(SqlDecimal x, SqlDecimal y) { }

	[Address(RVA = "0x14DD5BC", Offset = "0x14DD5BC", Length = "0x41C")]
	[Token(Token = "0x6000914")]
	public static SqlDecimal op_Division(SqlDecimal x, SqlDecimal y) { }

	[Address(RVA = "0x14DEFF0", Offset = "0x14DEFF0", Length = "0xF8")]
	[Token(Token = "0x6000930")]
	public static SqlBoolean op_Equality(SqlDecimal x, SqlDecimal y) { }

	[Address(RVA = "0x14DF1E0", Offset = "0x14DF1E0", Length = "0xF8")]
	[Token(Token = "0x6000932")]
	public static SqlBoolean op_GreaterThan(SqlDecimal x, SqlDecimal y) { }

	[Address(RVA = "0x14DE6FC", Offset = "0x14DE6FC", Length = "0xF4")]
	[Token(Token = "0x6000919")]
	public static SqlDecimal op_Implicit(SqlMoney x) { }

	[Address(RVA = "0x14DBE8C", Offset = "0x14DBE8C", Length = "0x18")]
	[Token(Token = "0x600090E")]
	public static SqlDecimal op_Implicit(decimal x) { }

	[Address(RVA = "0x14DBEA4", Offset = "0x14DBEA4", Length = "0x68")]
	[Token(Token = "0x600090F")]
	public static SqlDecimal op_Implicit(long x) { }

	[Address(RVA = "0x14DE288", Offset = "0x14DE288", Length = "0xDC")]
	[Token(Token = "0x6000915")]
	public static SqlDecimal op_Implicit(SqlByte x) { }

	[Address(RVA = "0x14DE364", Offset = "0x14DE364", Length = "0xDC")]
	[Token(Token = "0x6000916")]
	public static SqlDecimal op_Implicit(SqlInt16 x) { }

	[Address(RVA = "0x14DE498", Offset = "0x14DE498", Length = "0xDC")]
	[Token(Token = "0x6000917")]
	public static SqlDecimal op_Implicit(SqlInt32 x) { }

	[Address(RVA = "0x14DE614", Offset = "0x14DE614", Length = "0xE8")]
	[Token(Token = "0x6000918")]
	public static SqlDecimal op_Implicit(SqlInt64 x) { }

	[Address(RVA = "0x14DF0E8", Offset = "0x14DF0E8", Length = "0xF8")]
	[Token(Token = "0x6000931")]
	public static SqlBoolean op_LessThan(SqlDecimal x, SqlDecimal y) { }

	[Address(RVA = "0x14DCC04", Offset = "0x14DCC04", Length = "0x9B8")]
	[Token(Token = "0x6000913")]
	public static SqlDecimal op_Multiply(SqlDecimal x, SqlDecimal y) { }

	[Address(RVA = "0x14DCB50", Offset = "0x14DCB50", Length = "0xB4")]
	[Token(Token = "0x6000912")]
	public static SqlDecimal op_Subtraction(SqlDecimal x, SqlDecimal y) { }

	[Address(RVA = "0x14DBF0C", Offset = "0x14DBF0C", Length = "0x12C")]
	[Token(Token = "0x6000910")]
	public static SqlDecimal op_UnaryNegation(SqlDecimal x) { }

	[Address(RVA = "0x14DB470", Offset = "0x14DB470", Length = "0x4A0")]
	[Token(Token = "0x600090B")]
	public static SqlDecimal Parse(string s) { }

	[Address(RVA = "0x14DAAF8", Offset = "0x14DAAF8", Length = "0x68")]
	[Token(Token = "0x6000906")]
	private void SetPositive() { }

	[Address(RVA = "0x14DAE44", Offset = "0x14DAE44", Length = "0x94")]
	[Token(Token = "0x6000907")]
	private void SetSignBit(bool fPositive) { }

	[Address(RVA = "0x14DB910", Offset = "0x14DB910", Length = "0x78")]
	[Token(Token = "0x600093A")]
	private void SetToZero() { }

	[Address(RVA = "0x14DE98C", Offset = "0x14DE98C", Length = "0x58")]
	[Token(Token = "0x6000939")]
	private void StoreFromWorkingArray(UInt32[] rguiData) { }

	[Address(RVA = "0x14DFDDC", Offset = "0x14DFDDC", Length = "0x8")]
	[Token(Token = "0x600093F")]
	private override XmlSchema System.Xml.Serialization.IXmlSerializable.GetSchema() { }

	[Address(RVA = "0x14DFDE4", Offset = "0x14DFDE4", Length = "0x164")]
	[Token(Token = "0x6000940")]
	private override void System.Xml.Serialization.IXmlSerializable.ReadXml(XmlReader reader) { }

	[Address(RVA = "0x14DFF48", Offset = "0x14DFF48", Length = "0x118")]
	[Token(Token = "0x6000941")]
	private override void System.Xml.Serialization.IXmlSerializable.WriteXml(XmlWriter writer) { }

	[Address(RVA = "0x14DAC24", Offset = "0x14DAC24", Length = "0x160")]
	[Token(Token = "0x600090D")]
	private decimal ToDecimal() { }

	[Address(RVA = "0x14DBD40", Offset = "0x14DBD40", Length = "0x14C")]
	[Token(Token = "0x600090C")]
	public double ToDouble() { }

	[Address(RVA = "0x14DF3F8", Offset = "0x14DF3F8", Length = "0x70")]
	[Token(Token = "0x6000935")]
	public SqlDouble ToSqlDouble() { }

	[Address(RVA = "0x14DF52C", Offset = "0x14DF52C", Length = "0x70")]
	[Token(Token = "0x6000936")]
	public SqlInt64 ToSqlInt64() { }

	[Address(RVA = "0x14DF75C", Offset = "0x14DF75C", Length = "0x70")]
	[Token(Token = "0x6000937")]
	public SqlMoney ToSqlMoney() { }

	[Address(RVA = "0x14DB068", Offset = "0x14DB068", Length = "0x330")]
	[Token(Token = "0x600090A")]
	public virtual string ToString() { }

	[Address(RVA = "0x14D9F04", Offset = "0x14D9F04", Length = "0x21C")]
	[Token(Token = "0x60008FD")]
	private bool VerifyPrecision(byte precision) { }

	[Address(RVA = "0x14DE20C", Offset = "0x14DE20C", Length = "0x7C")]
	[Token(Token = "0x600091A")]
	private static void ZeroToMaxLen(UInt32[] rgulData, int cUI4sCur) { }

}

