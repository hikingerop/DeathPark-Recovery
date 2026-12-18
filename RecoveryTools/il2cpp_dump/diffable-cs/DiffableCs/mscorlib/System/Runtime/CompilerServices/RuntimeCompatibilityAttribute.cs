namespace System.Runtime.CompilerServices;

[AttributeUsage(AttributeTargets::Assembly (1), Inherited = False, AllowMultiple = False)]
[Token(Token = "0x200045B")]
public sealed class RuntimeCompatibilityAttribute : Attribute
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40011B2")]
	private bool <WrapNonExceptionThrows>k__BackingField; //Field offset: 0x10

	[Token(Token = "0x170003FC")]
	public bool WrapNonExceptionThrows
	{
		[Address(RVA = "0x11DA690", Offset = "0x11DA690", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600201E")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x11DA688", Offset = "0x11DA688", Length = "0x8")]
	[Token(Token = "0x600201D")]
	public RuntimeCompatibilityAttribute() { }

	[Address(RVA = "0x11DA690", Offset = "0x11DA690", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600201E")]
	public void set_WrapNonExceptionThrows(bool value) { }

}

