namespace System.Runtime.Remoting.Proxies;

[AttributeUsage(AttributeTargets::Class (4))]
[ComVisible(True)]
[Token(Token = "0x200033D")]
public class ProxyAttribute : Attribute, IContextAttribute
{

	[Address(RVA = "0x119DAF8", Offset = "0x119DAF8", Length = "0xF8")]
	[Token(Token = "0x6001AA7")]
	public override MarshalByRefObject CreateInstance(Type serverType) { }

	[Address(RVA = "0x119DBF0", Offset = "0x119DBF0", Length = "0x5C")]
	[Token(Token = "0x6001AA8")]
	public override RealProxy CreateProxy(ObjRef objRef, Type serverType, object serverObject, Context serverContext) { }

	[Address(RVA = "0x119DC4C", Offset = "0x119DC4C", Length = "0x4")]
	[ComVisible(True)]
	[Token(Token = "0x6001AA9")]
	public override void GetPropertiesForNewContext(IConstructionCallMessage msg) { }

	[Address(RVA = "0x119DC50", Offset = "0x119DC50", Length = "0x8")]
	[ComVisible(True)]
	[Token(Token = "0x6001AAA")]
	public override bool IsContextOK(Context ctx, IConstructionCallMessage msg) { }

}

