namespace System.Runtime.Remoting;

[Token(Token = "0x2000337")]
internal class TypeInfo : IRemotingTypeInfo
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000D7D")]
	private string serverType; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000D7E")]
	private String[] serverHierarchy; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000D7F")]
	private String[] interfacesImplemented; //Field offset: 0x20

	[Token(Token = "0x170002DA")]
	public override string TypeName
	{
		[Address(RVA = "0x119D704", Offset = "0x119D704", Length = "0x8")]
		[Token(Token = "0x6001A94")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x118D87C", Offset = "0x118D87C", Length = "0x398")]
	[Token(Token = "0x6001A93")]
	public TypeInfo(Type type) { }

	[Address(RVA = "0x119D70C", Offset = "0x119D70C", Length = "0x254")]
	[Token(Token = "0x6001A95")]
	public override bool CanCastTo(Type fromType, object o) { }

	[Address(RVA = "0x119D704", Offset = "0x119D704", Length = "0x8")]
	[Token(Token = "0x6001A94")]
	public override string get_TypeName() { }

}

