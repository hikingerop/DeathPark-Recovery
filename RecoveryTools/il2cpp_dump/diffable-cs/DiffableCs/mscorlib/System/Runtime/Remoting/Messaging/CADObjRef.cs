namespace System.Runtime.Remoting.Messaging;

[Token(Token = "0x2000380")]
internal class CADObjRef
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000E11")]
	internal ObjRef objref; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000E12")]
	internal int SourceDomain; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000E13")]
	internal Byte[] TypeInfo; //Field offset: 0x20

	[Address(RVA = "0x11AB8F8", Offset = "0x11AB8F8", Length = "0x48")]
	[Token(Token = "0x6001BD0")]
	public CADObjRef(ObjRef o, int sourceDomain) { }

}

