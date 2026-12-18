namespace Unity.Mathematics;

[DebuggerTypeProxy(typeof(DebuggerProxy))]
[DefaultMember("Item")]
[Il2CppEagerStaticClassConstruction]
[Token(Token = "0x2000005")]
public struct float3 : IEquatable<float3>, IFormattable
{
	[Token(Token = "0x2000006")]
	public sealed class DebuggerProxy
	{

	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000003")]
	public float x; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x4000004")]
	public float y; //Field offset: 0x4
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000005")]
	public float z; //Field offset: 0x8

	[Address(RVA = "0x17AAB40", Offset = "0x17AAB40", Length = "0xC")]
	[Token(Token = "0x6000016")]
	public float3(float x, float y, float z) { }

	[Address(RVA = "0x17AAB4C", Offset = "0x17AAB4C", Length = "0x30")]
	[Token(Token = "0x6000017")]
	public override bool Equals(float3 rhs) { }

	[Address(RVA = "0x17AAB7C", Offset = "0x17AAB7C", Length = "0x98")]
	[Token(Token = "0x6000018")]
	public virtual bool Equals(object o) { }

	[Address(RVA = "0x17AAC14", Offset = "0x17AAC14", Length = "0x44")]
	[Token(Token = "0x6000019")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x17AAC58", Offset = "0x17AAC58", Length = "0xB8")]
	[Token(Token = "0x600001A")]
	public virtual string ToString() { }

	[Address(RVA = "0x17AAD10", Offset = "0x17AAD10", Length = "0xB4")]
	[Token(Token = "0x600001B")]
	public override string ToString(string format, IFormatProvider formatProvider) { }

}

