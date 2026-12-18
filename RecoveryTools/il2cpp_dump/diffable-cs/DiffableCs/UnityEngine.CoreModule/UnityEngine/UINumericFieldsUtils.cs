namespace UnityEngine;

[Token(Token = "0x20001B6")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule", "UnityEditor.UIBuilderModule"})]
internal static class UINumericFieldsUtils
{
	[Token(Token = "0x400064B")]
	public static readonly string k_AllowedCharactersForFloat; //Field offset: 0x0
	[Token(Token = "0x400064C")]
	public static readonly string k_AllowedCharactersForInt; //Field offset: 0x8
	[Token(Token = "0x400064D")]
	public static readonly string k_DoubleFieldFormatString; //Field offset: 0x10
	[Token(Token = "0x400064E")]
	public static readonly string k_FloatFieldFormatString; //Field offset: 0x18
	[Token(Token = "0x400064F")]
	public static readonly string k_IntFieldFormatString; //Field offset: 0x20

	[Address(RVA = "0x1A3DF84", Offset = "0x1A3DF84", Length = "0xE0")]
	[Token(Token = "0x6000C0D")]
	private static UINumericFieldsUtils() { }

	[Address(RVA = "0x1A3D7B4", Offset = "0x1A3D7B4", Length = "0x190")]
	[Token(Token = "0x6000C04")]
	public static bool TryConvertStringToDouble(string str, out double value, out Expression expr) { }

	[Address(RVA = "0x1A3D944", Offset = "0x1A3D944", Length = "0x11C")]
	[Token(Token = "0x6000C05")]
	public static bool TryConvertStringToDouble(string str, string initialValueAsString, out double value, out Expression expression) { }

	[Address(RVA = "0x1A3DA60", Offset = "0x1A3DA60", Length = "0x9C")]
	[Token(Token = "0x6000C06")]
	public static bool TryConvertStringToFloat(string str, string initialValueAsString, out float value, out Expression expression) { }

	[Address(RVA = "0x1A3DE3C", Offset = "0x1A3DE3C", Length = "0xA4")]
	[Token(Token = "0x6000C0B")]
	public static bool TryConvertStringToInt(string str, string initialValueAsString, out int value, out Expression expression) { }

	[Address(RVA = "0x1A3DAFC", Offset = "0x1A3DAFC", Length = "0x84")]
	[Token(Token = "0x6000C07")]
	public static bool TryConvertStringToLong(string str, out long value, out Expression expr) { }

	[Address(RVA = "0x1A3DB80", Offset = "0x1A3DB80", Length = "0x11C")]
	[Token(Token = "0x6000C08")]
	public static bool TryConvertStringToLong(string str, string initialValueAsString, out long value, out Expression expression) { }

	[Address(RVA = "0x1A3DEE0", Offset = "0x1A3DEE0", Length = "0xA4")]
	[Token(Token = "0x6000C0C")]
	public static bool TryConvertStringToUInt(string str, string initialValueAsString, out uint value, out Expression expression) { }

	[Address(RVA = "0x1A3DC9C", Offset = "0x1A3DC9C", Length = "0x84")]
	[Token(Token = "0x6000C09")]
	public static bool TryConvertStringToULong(string str, out ulong value, out Expression expr) { }

	[Address(RVA = "0x1A3DD20", Offset = "0x1A3DD20", Length = "0x11C")]
	[Token(Token = "0x6000C0A")]
	public static bool TryConvertStringToULong(string str, string initialValueAsString, out ulong value, out Expression expression) { }

}

