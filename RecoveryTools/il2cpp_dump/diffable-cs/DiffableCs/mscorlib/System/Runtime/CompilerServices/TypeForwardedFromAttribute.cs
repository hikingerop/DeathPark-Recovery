namespace System.Runtime.CompilerServices;

[AttributeUsage(5148, Inherited = False, AllowMultiple = False)]
[Token(Token = "0x2000461")]
public sealed class TypeForwardedFromAttribute : Attribute
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40011B6")]
	private readonly string <AssemblyFullName>k__BackingField; //Field offset: 0x10

	[Token(Token = "0x17000400")]
	public string AssemblyFullName
	{
		[Address(RVA = "0x11DAA08", Offset = "0x11DAA08", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600202A")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x11DA988", Offset = "0x11DA988", Length = "0x80")]
	[Token(Token = "0x6002029")]
	public TypeForwardedFromAttribute(string assemblyFullName) { }

	[Address(RVA = "0x11DAA08", Offset = "0x11DAA08", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600202A")]
	public string get_AssemblyFullName() { }

}

