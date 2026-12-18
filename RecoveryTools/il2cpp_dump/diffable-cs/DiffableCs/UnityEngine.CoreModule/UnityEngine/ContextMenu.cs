namespace UnityEngine;

[AttributeUsage(AttributeTargets::Method (64), AllowMultiple = True)]
[RequiredByNativeCode]
[Token(Token = "0x2000155")]
public sealed class ContextMenu : Attribute
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000591")]
	public readonly string menuItem; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000592")]
	public readonly bool validate; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000593")]
	public readonly int priority; //Field offset: 0x1C

	[Address(RVA = "0x1A2C820", Offset = "0x1A2C820", Length = "0x38")]
	[Token(Token = "0x60009B6")]
	public ContextMenu(string itemName) { }

	[Address(RVA = "0x1A2C858", Offset = "0x1A2C858", Length = "0x3C")]
	[Token(Token = "0x60009B7")]
	public ContextMenu(string itemName, bool isValidateFunction) { }

	[Address(RVA = "0x1A2C894", Offset = "0x1A2C894", Length = "0x40")]
	[Token(Token = "0x60009B8")]
	public ContextMenu(string itemName, bool isValidateFunction, int priority) { }

}

