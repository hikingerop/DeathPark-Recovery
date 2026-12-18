namespace System.Runtime.CompilerServices;

[AttributeUsage(AttributeTargets::Assembly (1), AllowMultiple = True, Inherited = False)]
[Token(Token = "0x200047E")]
public sealed class InternalsVisibleToAttribute : Attribute
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40011E9")]
	private string _assemblyName; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40011EA")]
	private bool _allInternalsVisible; //Field offset: 0x18

	[Token(Token = "0x1700040C")]
	public bool AllInternalsVisible
	{
		[Address(RVA = "0x11DD030", Offset = "0x11DD030", Length = "0x8")]
		[Token(Token = "0x6002091")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x11DD000", Offset = "0x11DD000", Length = "0x30")]
	[Token(Token = "0x6002090")]
	public InternalsVisibleToAttribute(string assemblyName) { }

	[Address(RVA = "0x11DD030", Offset = "0x11DD030", Length = "0x8")]
	[Token(Token = "0x6002091")]
	public void set_AllInternalsVisible(bool value) { }

}

