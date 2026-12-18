namespace UnityEngine;

[AttributeUsage(AttributeTargets::Class (4), AllowMultiple = True)]
[RequiredByNativeCode]
[Token(Token = "0x2000152")]
public sealed class RequireComponent : Attribute
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400058A")]
	public Type m_Type0; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400058B")]
	public Type m_Type1; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400058C")]
	public Type m_Type2; //Field offset: 0x20

	[Address(RVA = "0x1A2C758", Offset = "0x1A2C758", Length = "0x28")]
	[Token(Token = "0x60009AF")]
	public RequireComponent(Type requiredComponent) { }

	[Address(RVA = "0x1A2C780", Offset = "0x1A2C780", Length = "0x2C")]
	[Token(Token = "0x60009B0")]
	public RequireComponent(Type requiredComponent, Type requiredComponent2) { }

}

