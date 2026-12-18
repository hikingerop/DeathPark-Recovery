namespace System.Runtime.Remoting;

[Token(Token = "0x2000324")]
internal class ClientIdentity : Identity
{
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000D37")]
	private WeakReference _proxyReference; //Field offset: 0x48

	[Token(Token = "0x170002C5")]
	public MarshalByRefObject ClientProxy
	{
		[Address(RVA = "0x118CCB0", Offset = "0x118CCB0", Length = "0x88")]
		[Token(Token = "0x60019E6")]
		 get { } //Length: 136
		[Address(RVA = "0x118CD38", Offset = "0x118CD38", Length = "0x68")]
		[Token(Token = "0x60019E7")]
		 set { } //Length: 104
	}

	[Token(Token = "0x170002C6")]
	public string TargetUri
	{
		[Address(RVA = "0x118CDA8", Offset = "0x118CDA8", Length = "0x1C")]
		[Token(Token = "0x60019E9")]
		 get { } //Length: 28
	}

	[Address(RVA = "0x118CBAC", Offset = "0x118CBAC", Length = "0x104")]
	[Token(Token = "0x60019E5")]
	public ClientIdentity(string objectUri, ObjRef objRef) { }

	[Address(RVA = "0x118CDA0", Offset = "0x118CDA0", Length = "0x8")]
	[Token(Token = "0x60019E8")]
	public virtual ObjRef CreateObjRef(Type requestedType) { }

	[Address(RVA = "0x118CCB0", Offset = "0x118CCB0", Length = "0x88")]
	[Token(Token = "0x60019E6")]
	public MarshalByRefObject get_ClientProxy() { }

	[Address(RVA = "0x118CDA8", Offset = "0x118CDA8", Length = "0x1C")]
	[Token(Token = "0x60019E9")]
	public string get_TargetUri() { }

	[Address(RVA = "0x118CD38", Offset = "0x118CD38", Length = "0x68")]
	[Token(Token = "0x60019E7")]
	public void set_ClientProxy(MarshalByRefObject value) { }

}

