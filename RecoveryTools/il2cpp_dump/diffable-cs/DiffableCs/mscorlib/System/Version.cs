namespace System;

[Token(Token = "0x200012E")]
public sealed class Version : ICloneable, IComparable, IComparable<Version>, IEquatable<Version>, ISpanFormattable
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40003F6")]
	private readonly int _Major; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x40003F7")]
	private readonly int _Minor; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40003F8")]
	private readonly int _Build; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x40003F9")]
	private readonly int _Revision; //Field offset: 0x1C

	[Token(Token = "0x170000FB")]
	public int Build
	{
		[Address(RVA = "0x12B6860", Offset = "0x12B6860", Length = "0x8")]
		[Token(Token = "0x6000BA8")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170000FD")]
	private int DefaultFormatFieldCount
	{
		[Address(RVA = "0x12B6AD0", Offset = "0x12B6AD0", Length = "0x28")]
		[Token(Token = "0x6000BB4")]
		private get { } //Length: 40
	}

	[Token(Token = "0x170000F9")]
	public int Major
	{
		[Address(RVA = "0x12B6850", Offset = "0x12B6850", Length = "0x8")]
		[Token(Token = "0x6000BA6")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170000FA")]
	public int Minor
	{
		[Address(RVA = "0x12B6858", Offset = "0x12B6858", Length = "0x8")]
		[Token(Token = "0x6000BA7")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170000FC")]
	public int Revision
	{
		[Address(RVA = "0x12B6868", Offset = "0x12B6868", Length = "0x8")]
		[Token(Token = "0x6000BA9")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x12B6404", Offset = "0x12B6404", Length = "0x114")]
	[Token(Token = "0x6000B9F")]
	public Version(int major, int minor, int build, int revision) { }

	[Address(RVA = "0x12B6518", Offset = "0x12B6518", Length = "0xEC")]
	[Token(Token = "0x6000BA0")]
	public Version(int major, int minor, int build) { }

	[Address(RVA = "0x12B6604", Offset = "0x12B6604", Length = "0xB8")]
	[Token(Token = "0x6000BA1")]
	public Version(int major, int minor) { }

	[Address(RVA = "0x12B66BC", Offset = "0x12B66BC", Length = "0x44")]
	[Token(Token = "0x6000BA2")]
	public Version(string version) { }

	[Address(RVA = "0x12B6798", Offset = "0x12B6798", Length = "0x24")]
	[Token(Token = "0x6000BA3")]
	public Version() { }

	[Address(RVA = "0x12B67BC", Offset = "0x12B67BC", Length = "0x3C")]
	[Token(Token = "0x6000BA4")]
	private Version(Version version) { }

	[Address(RVA = "0x12B67F8", Offset = "0x12B67F8", Length = "0x58")]
	[Token(Token = "0x6000BA5")]
	public override object Clone() { }

	[Address(RVA = "0x12B693C", Offset = "0x12B693C", Length = "0x68")]
	[Token(Token = "0x6000BAB")]
	public override int CompareTo(Version value) { }

	[Address(RVA = "0x12B6870", Offset = "0x12B6870", Length = "0xB8")]
	[Token(Token = "0x6000BAA")]
	public override int CompareTo(object version) { }

	[Address(RVA = "0x12B69A4", Offset = "0x12B69A4", Length = "0x64")]
	[Token(Token = "0x6000BAC")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x12B6A08", Offset = "0x12B6A08", Length = "0x60")]
	[Token(Token = "0x6000BAD")]
	public override bool Equals(Version obj) { }

	[Address(RVA = "0x12B6860", Offset = "0x12B6860", Length = "0x8")]
	[Token(Token = "0x6000BA8")]
	public int get_Build() { }

	[Address(RVA = "0x12B6AD0", Offset = "0x12B6AD0", Length = "0x28")]
	[Token(Token = "0x6000BB4")]
	private int get_DefaultFormatFieldCount() { }

	[Address(RVA = "0x12B6850", Offset = "0x12B6850", Length = "0x8")]
	[Token(Token = "0x6000BA6")]
	public int get_Major() { }

	[Address(RVA = "0x12B6858", Offset = "0x12B6858", Length = "0x8")]
	[Token(Token = "0x6000BA7")]
	public int get_Minor() { }

	[Address(RVA = "0x12B6868", Offset = "0x12B6868", Length = "0x8")]
	[Token(Token = "0x6000BA9")]
	public int get_Revision() { }

	[Address(RVA = "0x12B6A68", Offset = "0x12B6A68", Length = "0x40")]
	[Token(Token = "0x6000BAE")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x12B6928", Offset = "0x12B6928", Length = "0x14")]
	[Token(Token = "0x6000BBA")]
	public static bool op_Equality(Version v1, Version v2) { }

	[Address(RVA = "0x12B75A4", Offset = "0x12B75A4", Length = "0x28")]
	[Token(Token = "0x6000BBB")]
	public static bool op_Inequality(Version v1, Version v2) { }

	[Address(RVA = "0x12B7700", Offset = "0x12B7700", Length = "0x60")]
	[Token(Token = "0x6000BBC")]
	public static bool op_LessThan(Version v1, Version v2) { }

	[Address(RVA = "0x12B6700", Offset = "0x12B6700", Length = "0x98")]
	[Token(Token = "0x6000BB6")]
	public static Version Parse(string input) { }

	[Address(RVA = "0x12B6F0C", Offset = "0x12B6F0C", Length = "0x62C")]
	[Token(Token = "0x6000BB8")]
	private static Version ParseVersion(ReadOnlySpan<Char> input, bool throwOnFailure) { }

	[Address(RVA = "0x12B6EE0", Offset = "0x12B6EE0", Length = "0x2C")]
	[Token(Token = "0x6000BB3")]
	private override bool System.ISpanFormattable.TryFormat(Span<Char> destination, out int charsWritten, ReadOnlySpan<Char> format, IFormatProvider provider) { }

	[Address(RVA = "0x12B6B3C", Offset = "0x12B6B3C", Length = "0x248")]
	[Token(Token = "0x6000BB5")]
	private StringBuilder ToCachedStringBuilder(int fieldCount) { }

	[Address(RVA = "0x12B6AF8", Offset = "0x12B6AF8", Length = "0x44")]
	[Token(Token = "0x6000BB0")]
	public string ToString(int fieldCount) { }

	[Address(RVA = "0x12B6AA8", Offset = "0x12B6AA8", Length = "0x28")]
	[Token(Token = "0x6000BAF")]
	public virtual string ToString() { }

	[Address(RVA = "0x12B6D84", Offset = "0x12B6D84", Length = "0x2C")]
	[Token(Token = "0x6000BB1")]
	public bool TryFormat(Span<Char> destination, out int charsWritten) { }

	[Address(RVA = "0x12B6DB0", Offset = "0x12B6DB0", Length = "0x130")]
	[Token(Token = "0x6000BB2")]
	public bool TryFormat(Span<Char> destination, int fieldCount, out int charsWritten) { }

	[Address(RVA = "0x12B7538", Offset = "0x12B7538", Length = "0x6C")]
	[Token(Token = "0x6000BB7")]
	public static bool TryParse(string input, out Version result) { }

	[Address(RVA = "0x12B75CC", Offset = "0x12B75CC", Length = "0x134")]
	[Token(Token = "0x6000BB9")]
	private static bool TryParseComponent(ReadOnlySpan<Char> component, string componentName, bool throwOnFailure, out int parsedComponent) { }

}

