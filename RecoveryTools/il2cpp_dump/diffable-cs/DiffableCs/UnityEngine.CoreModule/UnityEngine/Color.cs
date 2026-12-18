namespace UnityEngine;

[DefaultMember("Item")]
[NativeClass("ColorRGBAf")]
[NativeHeader("Runtime/Math/Color.h")]
[RequiredByNativeCode(Optional = True, GenerateProxy = True)]
[Token(Token = "0x200011E")]
public struct Color : IEquatable<Color>, IFormattable
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40004EE")]
	public float r; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x40004EF")]
	public float g; //Field offset: 0x4
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x40004F0")]
	public float b; //Field offset: 0x8
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x40004F1")]
	public float a; //Field offset: 0xC

	[Token(Token = "0x1700015B")]
	public static Color black
	{
		[Address(RVA = "0x1A1EBA0", Offset = "0x1A1EBA0", Length = "0x14")]
		[Token(Token = "0x600079A")]
		 get { } //Length: 20
	}

	[Token(Token = "0x17000159")]
	public static Color blue
	{
		[Address(RVA = "0x1A1EB78", Offset = "0x1A1EB78", Length = "0x14")]
		[Token(Token = "0x6000798")]
		 get { } //Length: 20
	}

	[Token(Token = "0x17000161")]
	public static Color clear
	{
		[Address(RVA = "0x1A1EC20", Offset = "0x1A1EC20", Length = "0x14")]
		[Token(Token = "0x60007A0")]
		 get { } //Length: 20
	}

	[Token(Token = "0x1700015D")]
	public static Color cyan
	{
		[Address(RVA = "0x1A1EBD0", Offset = "0x1A1EBD0", Length = "0x14")]
		[Token(Token = "0x600079C")]
		 get { } //Length: 20
	}

	[Token(Token = "0x17000163")]
	public Color gamma
	{
		[Address(RVA = "0x1A1EC90", Offset = "0x1A1EC90", Length = "0x5C")]
		[Token(Token = "0x60007A2")]
		 get { } //Length: 92
	}

	[Token(Token = "0x1700015F")]
	public static Color gray
	{
		[Address(RVA = "0x1A1EBF8", Offset = "0x1A1EBF8", Length = "0x14")]
		[Token(Token = "0x600079E")]
		 get { } //Length: 20
	}

	[Token(Token = "0x17000158")]
	public static Color green
	{
		[Address(RVA = "0x1A1EB64", Offset = "0x1A1EB64", Length = "0x14")]
		[Token(Token = "0x6000797")]
		 get { } //Length: 20
	}

	[Token(Token = "0x17000160")]
	public static Color grey
	{
		[Address(RVA = "0x1A1EC0C", Offset = "0x1A1EC0C", Length = "0x14")]
		[Token(Token = "0x600079F")]
		 get { } //Length: 20
	}

	[Token(Token = "0x17000162")]
	public Color linear
	{
		[Address(RVA = "0x1A1EC34", Offset = "0x1A1EC34", Length = "0x5C")]
		[Token(Token = "0x60007A1")]
		 get { } //Length: 92
	}

	[Token(Token = "0x1700015E")]
	public static Color magenta
	{
		[Address(RVA = "0x1A1EBE4", Offset = "0x1A1EBE4", Length = "0x14")]
		[Token(Token = "0x600079D")]
		 get { } //Length: 20
	}

	[Token(Token = "0x17000164")]
	public float maxColorComponent
	{
		[Address(RVA = "0x1A1ECEC", Offset = "0x1A1ECEC", Length = "0x1C")]
		[Token(Token = "0x60007A3")]
		 get { } //Length: 28
	}

	[Token(Token = "0x17000157")]
	public static Color red
	{
		[Address(RVA = "0x1A1EB50", Offset = "0x1A1EB50", Length = "0x14")]
		[Token(Token = "0x6000796")]
		 get { } //Length: 20
	}

	[Token(Token = "0x1700015A")]
	public static Color white
	{
		[Address(RVA = "0x1A1EB8C", Offset = "0x1A1EB8C", Length = "0x14")]
		[Token(Token = "0x6000799")]
		 get { } //Length: 20
	}

	[Token(Token = "0x1700015C")]
	public static Color yellow
	{
		[Address(RVA = "0x1A1EBB4", Offset = "0x1A1EBB4", Length = "0x1C")]
		[Token(Token = "0x600079B")]
		 get { } //Length: 28
	}

	[Address(RVA = "0x1A1E59C", Offset = "0x1A1E59C", Length = "0xC")]
	[Token(Token = "0x6000783")]
	public Color(float r, float g, float b, float a) { }

	[Address(RVA = "0x1A1E5A8", Offset = "0x1A1E5A8", Length = "0x14")]
	[Token(Token = "0x6000784")]
	public Color(float r, float g, float b) { }

	[Address(RVA = "0x1A1E85C", Offset = "0x1A1E85C", Length = "0xD4")]
	[Token(Token = "0x6000789")]
	public virtual bool Equals(object other) { }

	[Address(RVA = "0x1A1E930", Offset = "0x1A1E930", Length = "0x80")]
	[Token(Token = "0x600078A")]
	public override bool Equals(Color other) { }

	[Address(RVA = "0x1A1EBA0", Offset = "0x1A1EBA0", Length = "0x14")]
	[Token(Token = "0x600079A")]
	public static Color get_black() { }

	[Address(RVA = "0x1A1EB78", Offset = "0x1A1EB78", Length = "0x14")]
	[Token(Token = "0x6000798")]
	public static Color get_blue() { }

	[Address(RVA = "0x1A1EC20", Offset = "0x1A1EC20", Length = "0x14")]
	[Token(Token = "0x60007A0")]
	public static Color get_clear() { }

	[Address(RVA = "0x1A1EBD0", Offset = "0x1A1EBD0", Length = "0x14")]
	[Token(Token = "0x600079C")]
	public static Color get_cyan() { }

	[Address(RVA = "0x1A1EC90", Offset = "0x1A1EC90", Length = "0x5C")]
	[Token(Token = "0x60007A2")]
	public Color get_gamma() { }

	[Address(RVA = "0x1A1EBF8", Offset = "0x1A1EBF8", Length = "0x14")]
	[Token(Token = "0x600079E")]
	public static Color get_gray() { }

	[Address(RVA = "0x1A1EB64", Offset = "0x1A1EB64", Length = "0x14")]
	[Token(Token = "0x6000797")]
	public static Color get_green() { }

	[Address(RVA = "0x1A1EC0C", Offset = "0x1A1EC0C", Length = "0x14")]
	[Token(Token = "0x600079F")]
	public static Color get_grey() { }

	[Address(RVA = "0x1A1EC34", Offset = "0x1A1EC34", Length = "0x5C")]
	[Token(Token = "0x60007A1")]
	public Color get_linear() { }

	[Address(RVA = "0x1A1EBE4", Offset = "0x1A1EBE4", Length = "0x14")]
	[Token(Token = "0x600079D")]
	public static Color get_magenta() { }

	[Address(RVA = "0x1A1ECEC", Offset = "0x1A1ECEC", Length = "0x1C")]
	[Token(Token = "0x60007A3")]
	public float get_maxColorComponent() { }

	[Address(RVA = "0x1A1EB50", Offset = "0x1A1EB50", Length = "0x14")]
	[Token(Token = "0x6000796")]
	public static Color get_red() { }

	[Address(RVA = "0x1A1EB8C", Offset = "0x1A1EB8C", Length = "0x14")]
	[Token(Token = "0x6000799")]
	public static Color get_white() { }

	[Address(RVA = "0x1A1EBB4", Offset = "0x1A1EBB4", Length = "0x1C")]
	[Token(Token = "0x600079B")]
	public static Color get_yellow() { }

	[Address(RVA = "0x1A1E7E0", Offset = "0x1A1E7E0", Length = "0x7C")]
	[Token(Token = "0x6000788")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1A1EAAC", Offset = "0x1A1EAAC", Length = "0x50")]
	[Token(Token = "0x6000793")]
	public static Color Lerp(Color a, Color b, float t) { }

	[Address(RVA = "0x1A1EAFC", Offset = "0x1A1EAFC", Length = "0x38")]
	[Token(Token = "0x6000794")]
	public static Color LerpUnclamped(Color a, Color b, float t) { }

	[Address(RVA = "0x1A1E9B0", Offset = "0x1A1E9B0", Length = "0x14")]
	[Token(Token = "0x600078B")]
	public static Color op_Addition(Color a, Color b) { }

	[Address(RVA = "0x1A1EA18", Offset = "0x1A1EA18", Length = "0x14")]
	[Token(Token = "0x6000790")]
	public static Color op_Division(Color a, float b) { }

	[Address(RVA = "0x1A1EA2C", Offset = "0x1A1EA2C", Length = "0x40")]
	[Token(Token = "0x6000791")]
	public static bool op_Equality(Color lhs, Color rhs) { }

	[Address(RVA = "0x1A1ED08", Offset = "0x1A1ED08", Length = "0x4")]
	[Token(Token = "0x60007A4")]
	public static Vector4 op_Implicit(Color c) { }

	[Address(RVA = "0x1A1ED0C", Offset = "0x1A1ED0C", Length = "0x4")]
	[Token(Token = "0x60007A5")]
	public static Color op_Implicit(Vector4 v) { }

	[Address(RVA = "0x1A1EA6C", Offset = "0x1A1EA6C", Length = "0x40")]
	[Token(Token = "0x6000792")]
	public static bool op_Inequality(Color lhs, Color rhs) { }

	[Address(RVA = "0x1A1E9D8", Offset = "0x1A1E9D8", Length = "0x14")]
	[Token(Token = "0x600078D")]
	public static Color op_Multiply(Color a, Color b) { }

	[Address(RVA = "0x1A1E9EC", Offset = "0x1A1E9EC", Length = "0x14")]
	[Token(Token = "0x600078E")]
	public static Color op_Multiply(Color a, float b) { }

	[Address(RVA = "0x1A1EA00", Offset = "0x1A1EA00", Length = "0x18")]
	[Token(Token = "0x600078F")]
	public static Color op_Multiply(float b, Color a) { }

	[Address(RVA = "0x1A1E9C4", Offset = "0x1A1E9C4", Length = "0x14")]
	[Token(Token = "0x600078C")]
	public static Color op_Subtraction(Color a, Color b) { }

	[Address(RVA = "0x1A1EB34", Offset = "0x1A1EB34", Length = "0x1C")]
	[Token(Token = "0x6000795")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal Color RGBMultiplied(float multiplier) { }

	[Address(RVA = "0x1A1ED10", Offset = "0x1A1ED10", Length = "0x140")]
	[Token(Token = "0x60007A6")]
	public static void RGBToHSV(Color rgbColor, out float H, out float S, out float V) { }

	[Address(RVA = "0x1A1EE50", Offset = "0x1A1EE50", Length = "0x70")]
	[Token(Token = "0x60007A7")]
	private static void RGBToHSVHelper(float offset, float dominantcolor, float colorone, float colortwo, out float H, out float S, out float V) { }

	[Address(RVA = "0x1A1E5D8", Offset = "0x1A1E5D8", Length = "0x208")]
	[Token(Token = "0x6000787")]
	public override string ToString(string format, IFormatProvider formatProvider) { }

	[Address(RVA = "0x1A1E5CC", Offset = "0x1A1E5CC", Length = "0xC")]
	[Token(Token = "0x6000786")]
	public string ToString(string format) { }

	[Address(RVA = "0x1A1E5BC", Offset = "0x1A1E5BC", Length = "0x10")]
	[Token(Token = "0x6000785")]
	public virtual string ToString() { }

}

