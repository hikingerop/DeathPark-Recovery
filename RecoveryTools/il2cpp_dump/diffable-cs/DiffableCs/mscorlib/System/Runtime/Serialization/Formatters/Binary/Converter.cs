namespace System.Runtime.Serialization.Formatters.Binary;

[Token(Token = "0x20003F9")]
internal sealed class Converter
{
	[Token(Token = "0x4000FC2")]
	private static int primitiveTypeEnumLength; //Field offset: 0x0
	[Token(Token = "0x4000FC3")]
	private static Type[] typeA; //Field offset: 0x8
	[Token(Token = "0x4000FC4")]
	private static Type[] arrayTypeA; //Field offset: 0x10
	[Token(Token = "0x4000FC5")]
	private static String[] valueA; //Field offset: 0x18
	[Token(Token = "0x4000FC6")]
	private static TypeCode[] typeCodeA; //Field offset: 0x20
	[Token(Token = "0x4000FC7")]
	private static InternalPrimitiveTypeE[] codeA; //Field offset: 0x28
	[Token(Token = "0x4000FC8")]
	internal static Type typeofISerializable; //Field offset: 0x30
	[Token(Token = "0x4000FC9")]
	internal static Type typeofString; //Field offset: 0x38
	[Token(Token = "0x4000FCA")]
	internal static Type typeofConverter; //Field offset: 0x40
	[Token(Token = "0x4000FCB")]
	internal static Type typeofBoolean; //Field offset: 0x48
	[Token(Token = "0x4000FCC")]
	internal static Type typeofByte; //Field offset: 0x50
	[Token(Token = "0x4000FCD")]
	internal static Type typeofChar; //Field offset: 0x58
	[Token(Token = "0x4000FCE")]
	internal static Type typeofDecimal; //Field offset: 0x60
	[Token(Token = "0x4000FCF")]
	internal static Type typeofDouble; //Field offset: 0x68
	[Token(Token = "0x4000FD0")]
	internal static Type typeofInt16; //Field offset: 0x70
	[Token(Token = "0x4000FD1")]
	internal static Type typeofInt32; //Field offset: 0x78
	[Token(Token = "0x4000FD2")]
	internal static Type typeofInt64; //Field offset: 0x80
	[Token(Token = "0x4000FD3")]
	internal static Type typeofSByte; //Field offset: 0x88
	[Token(Token = "0x4000FD4")]
	internal static Type typeofSingle; //Field offset: 0x90
	[Token(Token = "0x4000FD5")]
	internal static Type typeofTimeSpan; //Field offset: 0x98
	[Token(Token = "0x4000FD6")]
	internal static Type typeofDateTime; //Field offset: 0xA0
	[Token(Token = "0x4000FD7")]
	internal static Type typeofUInt16; //Field offset: 0xA8
	[Token(Token = "0x4000FD8")]
	internal static Type typeofUInt32; //Field offset: 0xB0
	[Token(Token = "0x4000FD9")]
	internal static Type typeofUInt64; //Field offset: 0xB8
	[Token(Token = "0x4000FDA")]
	internal static Type typeofObject; //Field offset: 0xC0
	[Token(Token = "0x4000FDB")]
	internal static Type typeofSystemVoid; //Field offset: 0xC8
	[Token(Token = "0x4000FDC")]
	internal static Assembly urtAssembly; //Field offset: 0xD0
	[Token(Token = "0x4000FDD")]
	internal static string urtAssemblyString; //Field offset: 0xD8
	[Token(Token = "0x4000FDE")]
	internal static Type typeofTypeArray; //Field offset: 0xE0
	[Token(Token = "0x4000FDF")]
	internal static Type typeofObjectArray; //Field offset: 0xE8
	[Token(Token = "0x4000FE0")]
	internal static Type typeofStringArray; //Field offset: 0xF0
	[Token(Token = "0x4000FE1")]
	internal static Type typeofBooleanArray; //Field offset: 0xF8
	[Token(Token = "0x4000FE2")]
	internal static Type typeofByteArray; //Field offset: 0x100
	[Token(Token = "0x4000FE3")]
	internal static Type typeofCharArray; //Field offset: 0x108
	[Token(Token = "0x4000FE4")]
	internal static Type typeofDecimalArray; //Field offset: 0x110
	[Token(Token = "0x4000FE5")]
	internal static Type typeofDoubleArray; //Field offset: 0x118
	[Token(Token = "0x4000FE6")]
	internal static Type typeofInt16Array; //Field offset: 0x120
	[Token(Token = "0x4000FE7")]
	internal static Type typeofInt32Array; //Field offset: 0x128
	[Token(Token = "0x4000FE8")]
	internal static Type typeofInt64Array; //Field offset: 0x130
	[Token(Token = "0x4000FE9")]
	internal static Type typeofSByteArray; //Field offset: 0x138
	[Token(Token = "0x4000FEA")]
	internal static Type typeofSingleArray; //Field offset: 0x140
	[Token(Token = "0x4000FEB")]
	internal static Type typeofTimeSpanArray; //Field offset: 0x148
	[Token(Token = "0x4000FEC")]
	internal static Type typeofDateTimeArray; //Field offset: 0x150
	[Token(Token = "0x4000FED")]
	internal static Type typeofUInt16Array; //Field offset: 0x158
	[Token(Token = "0x4000FEE")]
	internal static Type typeofUInt32Array; //Field offset: 0x160
	[Token(Token = "0x4000FEF")]
	internal static Type typeofUInt64Array; //Field offset: 0x168
	[Token(Token = "0x4000FF0")]
	internal static Type typeofMarshalByRefObject; //Field offset: 0x170

	[Address(RVA = "0x11C7E14", Offset = "0x11C7E14", Length = "0x6E4")]
	[Token(Token = "0x6001E53")]
	private static Converter() { }

	[Address(RVA = "0x11C7558", Offset = "0x11C7558", Length = "0x120")]
	[Token(Token = "0x6001E4A")]
	internal static Array CreatePrimitiveArray(InternalPrimitiveTypeE code, int length) { }

	[Address(RVA = "0x11C7D28", Offset = "0x11C7D28", Length = "0xEC")]
	[Token(Token = "0x6001E52")]
	internal static object FromString(string value, InternalPrimitiveTypeE code) { }

	[Address(RVA = "0x11C6DE8", Offset = "0x11C6DE8", Length = "0x3B8")]
	[Token(Token = "0x6001E48")]
	private static void InitArrayTypeA() { }

	[Address(RVA = "0x11C7B80", Offset = "0x11C7B80", Length = "0x1A8")]
	[Token(Token = "0x6001E50")]
	private static void InitCodeA() { }

	[Address(RVA = "0x11C71A0", Offset = "0x11C71A0", Length = "0x3B8")]
	[Token(Token = "0x6001E47")]
	private static void InitTypeA() { }

	[Address(RVA = "0x11C7934", Offset = "0x11C7934", Length = "0x194")]
	[Token(Token = "0x6001E4E")]
	private static void InitTypeCodeA() { }

	[Address(RVA = "0x11C7678", Offset = "0x11C7678", Length = "0x2BC")]
	[Token(Token = "0x6001E4C")]
	private static void InitValueA() { }

	[Address(RVA = "0x11C21B0", Offset = "0x11C21B0", Length = "0x2A8")]
	[Token(Token = "0x6001E4B")]
	internal static bool IsPrimitiveArray(Type type, out object typeInformation) { }

	[Address(RVA = "0x11C6DA8", Offset = "0x11C6DA8", Length = "0x1C")]
	[Token(Token = "0x6001E44")]
	internal static bool IsWriteAsByteArray(InternalPrimitiveTypeE code) { }

	[Address(RVA = "0x11C31D0", Offset = "0x11C31D0", Length = "0xB8")]
	[Token(Token = "0x6001E46")]
	internal static Type ToArrayType(InternalPrimitiveTypeE code) { }

	[Address(RVA = "0x11C26F4", Offset = "0x11C26F4", Length = "0x118")]
	[Token(Token = "0x6001E43")]
	internal static InternalPrimitiveTypeE ToCode(Type type) { }

	[Address(RVA = "0x11C3060", Offset = "0x11C3060", Length = "0xB8")]
	[Token(Token = "0x6001E4D")]
	internal static string ToComType(InternalPrimitiveTypeE code) { }

	[Address(RVA = "0x11C6CF0", Offset = "0x11C6CF0", Length = "0xB8")]
	[Token(Token = "0x6001E51")]
	internal static InternalPrimitiveTypeE ToPrimitiveTypeEnum(TypeCode typeCode) { }

	[Address(RVA = "0x11C3118", Offset = "0x11C3118", Length = "0xB8")]
	[Token(Token = "0x6001E49")]
	internal static Type ToType(InternalPrimitiveTypeE code) { }

	[Address(RVA = "0x11C7AC8", Offset = "0x11C7AC8", Length = "0xB8")]
	[Token(Token = "0x6001E4F")]
	internal static TypeCode ToTypeCode(InternalPrimitiveTypeE code) { }

	[Address(RVA = "0x11C6DC4", Offset = "0x11C6DC4", Length = "0x24")]
	[Token(Token = "0x6001E45")]
	internal static int TypeLength(InternalPrimitiveTypeE code) { }

}

