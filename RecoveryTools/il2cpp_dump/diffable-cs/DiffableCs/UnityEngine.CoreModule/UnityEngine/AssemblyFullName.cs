namespace UnityEngine;

[NativeHeader("Runtime/Mono/AssemblyFullName.h")]
[RequiredByNativeCode(GenerateProxy = True)]
[Token(Token = "0x200016A")]
internal struct AssemblyFullName
{
	[FieldOffset(Offset = "0x0")]
	[NativeName("name")]
	[Token(Token = "0x40005BC")]
	public string Name; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[NativeName("version")]
	[Token(Token = "0x40005BD")]
	public AssemblyVersion Version; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[NativeName("publicKeyToken")]
	[Token(Token = "0x40005BE")]
	public string PublicKeyToken; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[NativeName("culture")]
	[Token(Token = "0x40005BF")]
	public string Culture; //Field offset: 0x18

	[Address(RVA = "0x1A2EAD8", Offset = "0x1A2EAD8", Length = "0xC4")]
	[Token(Token = "0x60009F2")]
	public virtual bool Equals(object other) { }

	[Address(RVA = "0x1A2EB9C", Offset = "0x1A2EB9C", Length = "0x98")]
	[Token(Token = "0x60009F3")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1A2EC34", Offset = "0x1A2EC34", Length = "0x1A0")]
	[Token(Token = "0x60009F4")]
	public virtual string ToString() { }

}

