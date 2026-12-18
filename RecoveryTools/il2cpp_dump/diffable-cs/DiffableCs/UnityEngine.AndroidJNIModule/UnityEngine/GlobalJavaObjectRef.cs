namespace UnityEngine;

[Token(Token = "0x200000A")]
internal class GlobalJavaObjectRef
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000012")]
	private bool m_disposed; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000013")]
	protected IntPtr m_jobject; //Field offset: 0x18

	[Address(RVA = "0x19DC0B4", Offset = "0x19DC0B4", Length = "0x60")]
	[Token(Token = "0x60001A4")]
	public GlobalJavaObjectRef(IntPtr jobject) { }

	[Address(RVA = "0x19DC198", Offset = "0x19DC198", Length = "0x5C")]
	[Token(Token = "0x60001A7")]
	public void Dispose() { }

	[Address(RVA = "0x19DC114", Offset = "0x19DC114", Length = "0x84")]
	[Token(Token = "0x60001A5")]
	protected virtual void Finalize() { }

	[Address(RVA = "0x19DC1F4", Offset = "0x19DC1F4", Length = "0x14")]
	[Token(Token = "0x60001A6")]
	public static IntPtr op_Implicit(GlobalJavaObjectRef obj) { }

}

