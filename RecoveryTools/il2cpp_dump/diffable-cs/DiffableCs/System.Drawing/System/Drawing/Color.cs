namespace System.Drawing;

[DebuggerDisplay("{NameAndARGBValue}")]
[IsReadOnly]
[Token(Token = "0x2000005")]
public struct Color : IEquatable<Color>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40000B3")]
	private readonly string name; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x40000B4")]
	private readonly long value; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40000B5")]
	private readonly short knownColor; //Field offset: 0x10
	[FieldOffset(Offset = "0x12")]
	[Token(Token = "0x40000B6")]
	private readonly short state; //Field offset: 0x12

	[Token(Token = "0x17000004")]
	public byte A
	{
		[Address(RVA = "0x15259F0", Offset = "0x15259F0", Length = "0x14")]
		[Token(Token = "0x600000D")]
		 get { } //Length: 20
	}

	[Token(Token = "0x17000003")]
	public byte B
	{
		[Address(RVA = "0x15259E0", Offset = "0x15259E0", Length = "0x10")]
		[Token(Token = "0x600000C")]
		 get { } //Length: 16
	}

	[Token(Token = "0x17000002")]
	public byte G
	{
		[Address(RVA = "0x15259CC", Offset = "0x15259CC", Length = "0x14")]
		[Token(Token = "0x600000B")]
		 get { } //Length: 20
	}

	[Token(Token = "0x17000005")]
	public bool IsKnownColor
	{
		[Address(RVA = "0x1525A04", Offset = "0x1525A04", Length = "0xC")]
		[Token(Token = "0x600000E")]
		 get { } //Length: 12
	}

	[Token(Token = "0x17000006")]
	public string Name
	{
		[Address(RVA = "0x1525A10", Offset = "0x1525A10", Length = "0x8C")]
		[Token(Token = "0x600000F")]
		 get { } //Length: 140
	}

	[Token(Token = "0x17000001")]
	public byte R
	{
		[Address(RVA = "0x1525984", Offset = "0x1525984", Length = "0x14")]
		[Token(Token = "0x600000A")]
		 get { } //Length: 20
	}

	[Token(Token = "0x17000007")]
	private long Value
	{
		[Address(RVA = "0x1525998", Offset = "0x1525998", Length = "0x34")]
		[Token(Token = "0x6000010")]
		private get { } //Length: 52
	}

	[Address(RVA = "0x1525D28", Offset = "0x1525D28", Length = "0x90")]
	[Token(Token = "0x6000013")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1525DB8", Offset = "0x1525DB8", Length = "0x48")]
	[Token(Token = "0x6000014")]
	public override bool Equals(Color other) { }

	[Address(RVA = "0x15259F0", Offset = "0x15259F0", Length = "0x14")]
	[Token(Token = "0x600000D")]
	public byte get_A() { }

	[Address(RVA = "0x15259E0", Offset = "0x15259E0", Length = "0x10")]
	[Token(Token = "0x600000C")]
	public byte get_B() { }

	[Address(RVA = "0x15259CC", Offset = "0x15259CC", Length = "0x14")]
	[Token(Token = "0x600000B")]
	public byte get_G() { }

	[Address(RVA = "0x1525A04", Offset = "0x1525A04", Length = "0xC")]
	[Token(Token = "0x600000E")]
	public bool get_IsKnownColor() { }

	[Address(RVA = "0x1525A10", Offset = "0x1525A10", Length = "0x8C")]
	[Token(Token = "0x600000F")]
	public string get_Name() { }

	[Address(RVA = "0x1525984", Offset = "0x1525984", Length = "0x14")]
	[Token(Token = "0x600000A")]
	public byte get_R() { }

	[Address(RVA = "0x1525998", Offset = "0x1525998", Length = "0x34")]
	[Token(Token = "0x6000010")]
	private long get_Value() { }

	[Address(RVA = "0x1525E00", Offset = "0x1525E00", Length = "0xCC")]
	[Token(Token = "0x6000015")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1525CE0", Offset = "0x1525CE0", Length = "0x48")]
	[Token(Token = "0x6000012")]
	public static bool op_Equality(Color left, Color right) { }

	[Address(RVA = "0x1525A9C", Offset = "0x1525A9C", Length = "0x244")]
	[Token(Token = "0x6000011")]
	public virtual string ToString() { }

}

