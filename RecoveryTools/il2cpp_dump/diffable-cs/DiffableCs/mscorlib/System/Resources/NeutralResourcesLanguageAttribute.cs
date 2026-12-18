namespace System.Resources;

[AttributeUsage(AttributeTargets::Assembly (1), AllowMultiple = False)]
[Token(Token = "0x200048A")]
public sealed class NeutralResourcesLanguageAttribute : Attribute
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40011F4")]
	private readonly string <CultureName>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40011F5")]
	private readonly UltimateResourceFallbackLocation <Location>k__BackingField; //Field offset: 0x18

	[Token(Token = "0x17000410")]
	public string CultureName
	{
		[Address(RVA = "0x11DD240", Offset = "0x11DD240", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60020CB")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000411")]
	public UltimateResourceFallbackLocation Location
	{
		[Address(RVA = "0x11DD248", Offset = "0x11DD248", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60020CC")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x11DD1C8", Offset = "0x11DD1C8", Length = "0x78")]
	[Token(Token = "0x60020CA")]
	public NeutralResourcesLanguageAttribute(string cultureName) { }

	[Address(RVA = "0x11DD240", Offset = "0x11DD240", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60020CB")]
	public string get_CultureName() { }

	[Address(RVA = "0x11DD248", Offset = "0x11DD248", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60020CC")]
	public UltimateResourceFallbackLocation get_Location() { }

}

