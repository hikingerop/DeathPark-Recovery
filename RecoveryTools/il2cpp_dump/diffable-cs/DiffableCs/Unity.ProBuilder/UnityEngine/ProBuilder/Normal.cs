namespace UnityEngine.ProBuilder;

[Token(Token = "0x2000039")]
public struct Normal : IEquatable<Normal>
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40000BD")]
	private Vector3 <normal>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x40000BE")]
	private Vector4 <tangent>k__BackingField; //Field offset: 0xC
	[CompilerGenerated]
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x40000BF")]
	private Vector3 <bitangent>k__BackingField; //Field offset: 0x1C

	[Token(Token = "0x17000044")]
	public Vector3 bitangent
	{
		[Address(RVA = "0x180BCD4", Offset = "0x180BCD4", Length = "0xC")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x60001EA")]
		 get { } //Length: 12
		[Address(RVA = "0x180BCE0", Offset = "0x180BCE0", Length = "0xC")]
		[CompilerGenerated]
		[Token(Token = "0x60001EB")]
		 set { } //Length: 12
	}

	[Token(Token = "0x17000042")]
	public Vector3 normal
	{
		[Address(RVA = "0x180BCA4", Offset = "0x180BCA4", Length = "0xC")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x60001E6")]
		 get { } //Length: 12
		[Address(RVA = "0x180BCB0", Offset = "0x180BCB0", Length = "0xC")]
		[CompilerGenerated]
		[Token(Token = "0x60001E7")]
		 set { } //Length: 12
	}

	[Token(Token = "0x17000043")]
	public Vector4 tangent
	{
		[Address(RVA = "0x180BCBC", Offset = "0x180BCBC", Length = "0xC")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x60001E8")]
		 get { } //Length: 12
		[Address(RVA = "0x180BCC8", Offset = "0x180BCC8", Length = "0xC")]
		[CompilerGenerated]
		[Token(Token = "0x60001E9")]
		 set { } //Length: 12
	}

	[Address(RVA = "0x180BCEC", Offset = "0x180BCEC", Length = "0x90")]
	[Token(Token = "0x60001EC")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x180BD7C", Offset = "0x180BD7C", Length = "0x98")]
	[Token(Token = "0x60001EE")]
	public override bool Equals(Normal other) { }

	[Address(RVA = "0x180BCD4", Offset = "0x180BCD4", Length = "0xC")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x60001EA")]
	public Vector3 get_bitangent() { }

	[Address(RVA = "0x180BCA4", Offset = "0x180BCA4", Length = "0xC")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x60001E6")]
	public Vector3 get_normal() { }

	[Address(RVA = "0x180BCBC", Offset = "0x180BCBC", Length = "0xC")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x60001E8")]
	public Vector4 get_tangent() { }

	[Address(RVA = "0x180BE14", Offset = "0x180BE14", Length = "0x64")]
	[Token(Token = "0x60001ED")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x180BE78", Offset = "0x180BE78", Length = "0x30")]
	[Token(Token = "0x60001EF")]
	public static bool op_Equality(Normal a, Normal b) { }

	[Address(RVA = "0x180BEA8", Offset = "0x180BEA8", Length = "0x48")]
	[Token(Token = "0x60001F0")]
	public static bool op_Inequality(Normal a, Normal b) { }

	[Address(RVA = "0x180BCE0", Offset = "0x180BCE0", Length = "0xC")]
	[CompilerGenerated]
	[Token(Token = "0x60001EB")]
	public void set_bitangent(Vector3 value) { }

	[Address(RVA = "0x180BCB0", Offset = "0x180BCB0", Length = "0xC")]
	[CompilerGenerated]
	[Token(Token = "0x60001E7")]
	public void set_normal(Vector3 value) { }

	[Address(RVA = "0x180BCC8", Offset = "0x180BCC8", Length = "0xC")]
	[CompilerGenerated]
	[Token(Token = "0x60001E9")]
	public void set_tangent(Vector4 value) { }

}

