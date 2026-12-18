namespace System;

[IsReadOnly]
[Token(Token = "0x200009B")]
public struct char : IComparable, IComparable<Char>, IEquatable<Char>, IConvertible
{
	[Token(Token = "0x4000206")]
	private static readonly Byte[] s_categoryForLatin1; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000205")]
	private readonly char m_value; //Field offset: 0x0

	[Address(RVA = "0x122B9F4", Offset = "0x122B9F4", Length = "0x80")]
	[Token(Token = "0x600047F")]
	private static Char() { }

	[Address(RVA = "0x122A308", Offset = "0x122A308", Length = "0xC")]
	[Token(Token = "0x600044E")]
	internal static bool CheckLetter(UnicodeCategory uc) { }

	[Address(RVA = "0x122A5DC", Offset = "0x122A5DC", Length = "0x18")]
	[Token(Token = "0x6000456")]
	internal static bool CheckLetterOrDigit(UnicodeCategory uc) { }

	[Address(RVA = "0x122B14C", Offset = "0x122B14C", Length = "0x10")]
	[Token(Token = "0x600046F")]
	internal static bool CheckNumber(UnicodeCategory uc) { }

	[Address(RVA = "0x122A53C", Offset = "0x122A53C", Length = "0x10")]
	[Token(Token = "0x6000454")]
	internal static bool CheckPunctuation(UnicodeCategory uc) { }

	[Address(RVA = "0x122B37C", Offset = "0x122B37C", Length = "0x10")]
	[Token(Token = "0x6000472")]
	internal static bool CheckSeparator(UnicodeCategory uc) { }

	[Address(RVA = "0x122A158", Offset = "0x122A158", Length = "0x88")]
	[Token(Token = "0x6000446")]
	public override int CompareTo(object value) { }

	[Address(RVA = "0x122A1E0", Offset = "0x122A1E0", Length = "0xC")]
	[Token(Token = "0x6000447")]
	public override int CompareTo(char value) { }

	[Address(RVA = "0x122B8DC", Offset = "0x122B8DC", Length = "0x118")]
	[Token(Token = "0x600047E")]
	public static int ConvertToUtf32(char highSurrogate, char lowSurrogate) { }

	[Address(RVA = "0x122A148", Offset = "0x122A148", Length = "0x10")]
	[NonVersionable]
	[Token(Token = "0x6000445")]
	public override bool Equals(char obj) { }

	[Address(RVA = "0x122A100", Offset = "0x122A100", Length = "0x48")]
	[Token(Token = "0x6000444")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x122A0F4", Offset = "0x122A0F4", Length = "0xC")]
	[Token(Token = "0x6000443")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x122A094", Offset = "0x122A094", Length = "0x60")]
	[Token(Token = "0x6000442")]
	private static UnicodeCategory GetLatin1UnicodeCategory(char ch) { }

	[Address(RVA = "0x122A994", Offset = "0x122A994", Length = "0x8")]
	[Token(Token = "0x600045E")]
	public override TypeCode GetTypeCode() { }

	[Address(RVA = "0x122B650", Offset = "0x122B650", Length = "0x64")]
	[Token(Token = "0x6000478")]
	public static UnicodeCategory GetUnicodeCategory(char c) { }

	[Address(RVA = "0x122B6B4", Offset = "0x122B6B4", Length = "0x124")]
	[Token(Token = "0x6000479")]
	public static UnicodeCategory GetUnicodeCategory(string s, int index) { }

	[Address(RVA = "0x122A084", Offset = "0x122A084", Length = "0x10")]
	[Token(Token = "0x6000441")]
	private static bool IsAscii(char ch) { }

	[Address(RVA = "0x122B0DC", Offset = "0x122B0DC", Length = "0x70")]
	[Token(Token = "0x600046E")]
	public static bool IsControl(char c) { }

	[Address(RVA = "0x1224274", Offset = "0x1224274", Length = "0x60")]
	[Token(Token = "0x600044D")]
	public static bool IsDigit(char c) { }

	[Address(RVA = "0x122B7E8", Offset = "0x122B7E8", Length = "0xC8")]
	[Token(Token = "0x600047B")]
	public static bool IsHighSurrogate(string s, int index) { }

	[Address(RVA = "0x122B7D8", Offset = "0x122B7D8", Length = "0x10")]
	[Token(Token = "0x600047A")]
	public static bool IsHighSurrogate(char c) { }

	[Address(RVA = "0x122A074", Offset = "0x122A074", Length = "0x10")]
	[Token(Token = "0x6000440")]
	private static bool IsLatin1(char ch) { }

	[Address(RVA = "0x122A314", Offset = "0x122A314", Length = "0xBC")]
	[Token(Token = "0x600044F")]
	public static bool IsLetter(char c) { }

	[Address(RVA = "0x122A5F4", Offset = "0x122A5F4", Length = "0xB0")]
	[Token(Token = "0x6000457")]
	public static bool IsLetterOrDigit(char c) { }

	[Address(RVA = "0x122A49C", Offset = "0x122A49C", Length = "0xA0")]
	[Token(Token = "0x6000453")]
	public static bool IsLower(char c) { }

	[Address(RVA = "0x122B8B0", Offset = "0x122B8B0", Length = "0x10")]
	[Token(Token = "0x600047C")]
	public static bool IsLowSurrogate(char c) { }

	[Address(RVA = "0x122B15C", Offset = "0x122B15C", Length = "0xBC")]
	[Token(Token = "0x6000470")]
	public static bool IsNumber(char c) { }

	[Address(RVA = "0x122B218", Offset = "0x122B218", Length = "0x164")]
	[Token(Token = "0x6000471")]
	public static bool IsNumber(string s, int index) { }

	[Address(RVA = "0x122A54C", Offset = "0x122A54C", Length = "0x90")]
	[Token(Token = "0x6000455")]
	public static bool IsPunctuation(char c) { }

	[Address(RVA = "0x122B3A0", Offset = "0x122B3A0", Length = "0x90")]
	[Token(Token = "0x6000474")]
	public static bool IsSeparator(char c) { }

	[Address(RVA = "0x122B38C", Offset = "0x122B38C", Length = "0x14")]
	[Token(Token = "0x6000473")]
	private static bool IsSeparatorLatin1(char c) { }

	[Address(RVA = "0x122B430", Offset = "0x122B430", Length = "0x10")]
	[Token(Token = "0x6000475")]
	public static bool IsSurrogate(char c) { }

	[Address(RVA = "0x122B440", Offset = "0x122B440", Length = "0xC4")]
	[Token(Token = "0x6000476")]
	public static bool IsSurrogate(string s, int index) { }

	[Address(RVA = "0x122B8C0", Offset = "0x122B8C0", Length = "0x1C")]
	[Token(Token = "0x600047D")]
	public static bool IsSurrogatePair(char highSurrogate, char lowSurrogate) { }

	[Address(RVA = "0x122A3FC", Offset = "0x122A3FC", Length = "0xA0")]
	[Token(Token = "0x6000452")]
	public static bool IsUpper(char c) { }

	[Address(RVA = "0x1227ED0", Offset = "0x1227ED0", Length = "0x90")]
	[Token(Token = "0x6000451")]
	public static bool IsWhiteSpace(char c) { }

	[Address(RVA = "0x122B504", Offset = "0x122B504", Length = "0x14C")]
	[Token(Token = "0x6000477")]
	public static bool IsWhiteSpace(string s, int index) { }

	[Address(RVA = "0x122A3D0", Offset = "0x122A3D0", Length = "0x2C")]
	[Token(Token = "0x6000450")]
	private static bool IsWhiteSpaceLatin1(char c) { }

	[Address(RVA = "0x122A228", Offset = "0x122A228", Length = "0x9C")]
	[Token(Token = "0x600044B")]
	public static char Parse(string s) { }

	[Address(RVA = "0x122A99C", Offset = "0x122A99C", Length = "0x84")]
	[Token(Token = "0x600045F")]
	private override bool System.IConvertible.ToBoolean(IFormatProvider provider) { }

	[Address(RVA = "0x122AAE4", Offset = "0x122AAE4", Length = "0x58")]
	[Token(Token = "0x6000462")]
	private override byte System.IConvertible.ToByte(IFormatProvider provider) { }

	[Address(RVA = "0x122AA20", Offset = "0x122AA20", Length = "0x8")]
	[Token(Token = "0x6000460")]
	private override char System.IConvertible.ToChar(IFormatProvider provider) { }

	[Address(RVA = "0x122AFBC", Offset = "0x122AFBC", Length = "0x84")]
	[Token(Token = "0x600046C")]
	private override DateTime System.IConvertible.ToDateTime(IFormatProvider provider) { }

	[Address(RVA = "0x122AF38", Offset = "0x122AF38", Length = "0x84")]
	[Token(Token = "0x600046B")]
	private override decimal System.IConvertible.ToDecimal(IFormatProvider provider) { }

	[Address(RVA = "0x122AEB4", Offset = "0x122AEB4", Length = "0x84")]
	[Token(Token = "0x600046A")]
	private override double System.IConvertible.ToDouble(IFormatProvider provider) { }

	[Address(RVA = "0x122ABA0", Offset = "0x122ABA0", Length = "0x58")]
	[Token(Token = "0x6000463")]
	private override short System.IConvertible.ToInt16(IFormatProvider provider) { }

	[Address(RVA = "0x122ACB0", Offset = "0x122ACB0", Length = "0x58")]
	[Token(Token = "0x6000465")]
	private override int System.IConvertible.ToInt32(IFormatProvider provider) { }

	[Address(RVA = "0x122AD70", Offset = "0x122AD70", Length = "0x58")]
	[Token(Token = "0x6000467")]
	private override long System.IConvertible.ToInt64(IFormatProvider provider) { }

	[Address(RVA = "0x122AA28", Offset = "0x122AA28", Length = "0x58")]
	[Token(Token = "0x6000461")]
	private override sbyte System.IConvertible.ToSByte(IFormatProvider provider) { }

	[Address(RVA = "0x122AE30", Offset = "0x122AE30", Length = "0x84")]
	[Token(Token = "0x6000469")]
	private override float System.IConvertible.ToSingle(IFormatProvider provider) { }

	[Address(RVA = "0x122B040", Offset = "0x122B040", Length = "0x9C")]
	[Token(Token = "0x600046D")]
	private override object System.IConvertible.ToType(Type type, IFormatProvider provider) { }

	[Address(RVA = "0x122AC54", Offset = "0x122AC54", Length = "0x58")]
	[Token(Token = "0x6000464")]
	private override ushort System.IConvertible.ToUInt16(IFormatProvider provider) { }

	[Address(RVA = "0x122AD10", Offset = "0x122AD10", Length = "0x58")]
	[Token(Token = "0x6000466")]
	private override uint System.IConvertible.ToUInt32(IFormatProvider provider) { }

	[Address(RVA = "0x122ADD0", Offset = "0x122ADD0", Length = "0x58")]
	[Token(Token = "0x6000468")]
	private override ulong System.IConvertible.ToUInt64(IFormatProvider provider) { }

	[Address(RVA = "0x122A89C", Offset = "0x122A89C", Length = "0x7C")]
	[Token(Token = "0x600045C")]
	public static char ToLower(char c) { }

	[Address(RVA = "0x122A81C", Offset = "0x122A81C", Length = "0x80")]
	[Token(Token = "0x600045B")]
	public static char ToLower(char c, CultureInfo culture) { }

	[Address(RVA = "0x122A918", Offset = "0x122A918", Length = "0x7C")]
	[Token(Token = "0x600045D")]
	public static char ToLowerInvariant(char c) { }

	[Address(RVA = "0x122A1EC", Offset = "0x122A1EC", Length = "0x8")]
	[Token(Token = "0x600044A")]
	public static string ToString(char c) { }

	[Address(RVA = "0x122A1F4", Offset = "0x122A1F4", Length = "0x34")]
	[Token(Token = "0x6000449")]
	public override string ToString(IFormatProvider provider) { }

	[Address(RVA = "0x121A7E8", Offset = "0x121A7E8", Length = "0x34")]
	[Token(Token = "0x6000448")]
	public virtual string ToString() { }

	[Address(RVA = "0x122A724", Offset = "0x122A724", Length = "0x7C")]
	[Token(Token = "0x6000459")]
	public static char ToUpper(char c) { }

	[Address(RVA = "0x122A6A4", Offset = "0x122A6A4", Length = "0x80")]
	[Token(Token = "0x6000458")]
	public static char ToUpper(char c, CultureInfo culture) { }

	[Address(RVA = "0x122A7A0", Offset = "0x122A7A0", Length = "0x7C")]
	[Token(Token = "0x600045A")]
	public static char ToUpperInvariant(char c) { }

	[Address(RVA = "0x122A2C4", Offset = "0x122A2C4", Length = "0x44")]
	[Token(Token = "0x600044C")]
	public static bool TryParse(string s, out char result) { }

}

