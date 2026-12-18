namespace System;

[AttributeUsage(AttributeTargets::Class (4), Inherited = True)]
[Token(Token = "0x2000094")]
public sealed class AttributeUsageAttribute : Attribute
{
	[Token(Token = "0x40001FA")]
	internal static AttributeUsageAttribute Default; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40001F7")]
	private AttributeTargets _attributeTarget; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x40001F8")]
	private bool _allowMultiple; //Field offset: 0x14
	[FieldOffset(Offset = "0x15")]
	[Token(Token = "0x40001F9")]
	private bool _inherited; //Field offset: 0x15

	[Token(Token = "0x1700005A")]
	public bool AllowMultiple
	{
		[Address(RVA = "0x1226740", Offset = "0x1226740", Length = "0x8")]
		[Token(Token = "0x60003E0")]
		 get { } //Length: 8
		[Address(RVA = "0x1226748", Offset = "0x1226748", Length = "0x8")]
		[Token(Token = "0x60003E1")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700005B")]
	public bool Inherited
	{
		[Address(RVA = "0x1226750", Offset = "0x1226750", Length = "0x8")]
		[Token(Token = "0x60003E2")]
		 get { } //Length: 8
		[Address(RVA = "0x1226758", Offset = "0x1226758", Length = "0x8")]
		[Token(Token = "0x60003E3")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1226760", Offset = "0x1226760", Length = "0x70")]
	[Token(Token = "0x60003E4")]
	private static AttributeUsageAttribute() { }

	[Address(RVA = "0x1226708", Offset = "0x1226708", Length = "0x38")]
	[Token(Token = "0x60003DF")]
	public AttributeUsageAttribute(AttributeTargets validOn) { }

	[Address(RVA = "0x1226740", Offset = "0x1226740", Length = "0x8")]
	[Token(Token = "0x60003E0")]
	public bool get_AllowMultiple() { }

	[Address(RVA = "0x1226750", Offset = "0x1226750", Length = "0x8")]
	[Token(Token = "0x60003E2")]
	public bool get_Inherited() { }

	[Address(RVA = "0x1226748", Offset = "0x1226748", Length = "0x8")]
	[Token(Token = "0x60003E1")]
	public void set_AllowMultiple(bool value) { }

	[Address(RVA = "0x1226758", Offset = "0x1226758", Length = "0x8")]
	[Token(Token = "0x60003E3")]
	public void set_Inherited(bool value) { }

}

