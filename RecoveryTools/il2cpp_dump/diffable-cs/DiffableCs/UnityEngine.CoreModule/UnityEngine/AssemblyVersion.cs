namespace UnityEngine;

[NativeHeader("Runtime/Mono/AssemblyFullName.h")]
[RequiredByNativeCode(GenerateProxy = True)]
[Token(Token = "0x2000169")]
internal struct AssemblyVersion
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40005B8")]
	public ushort major; //Field offset: 0x0
	[FieldOffset(Offset = "0x2")]
	[Token(Token = "0x40005B9")]
	public ushort minor; //Field offset: 0x2
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x40005BA")]
	public ushort build; //Field offset: 0x4
	[FieldOffset(Offset = "0x6")]
	[Token(Token = "0x40005BB")]
	public ushort revision; //Field offset: 0x6

	[Address(RVA = "0x1A2E984", Offset = "0x1A2E984", Length = "0xA8")]
	[Token(Token = "0x60009F0")]
	public virtual bool Equals(object other) { }

	[Address(RVA = "0x1A2EA2C", Offset = "0x1A2EA2C", Length = "0xAC")]
	[Token(Token = "0x60009F1")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1A2E7D8", Offset = "0x1A2E7D8", Length = "0xC")]
	[Token(Token = "0x60009EE")]
	public static bool op_Equality(AssemblyVersion lhs, AssemblyVersion rhs) { }

	[Address(RVA = "0x1A2E7E4", Offset = "0x1A2E7E4", Length = "0x1A0")]
	[Token(Token = "0x60009EF")]
	public virtual string ToString() { }

}

