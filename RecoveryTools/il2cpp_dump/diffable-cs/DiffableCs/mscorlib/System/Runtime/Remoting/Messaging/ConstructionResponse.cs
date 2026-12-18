namespace System.Runtime.Remoting.Messaging;

[CLSCompliant(False)]
[ComVisible(True)]
[Token(Token = "0x2000389")]
public class ConstructionResponse : MethodResponse, IConstructionReturnMessage, IMethodReturnMessage, IMethodMessage, IMessage
{

	[Token(Token = "0x1700033F")]
	public virtual IDictionary Properties
	{
		[Address(RVA = "0x11B0F78", Offset = "0x11B0F78", Length = "0x4")]
		[Token(Token = "0x6001C0B")]
		 get { } //Length: 4
	}

	[Address(RVA = "0x11A93B4", Offset = "0x11A93B4", Length = "0xC")]
	[Token(Token = "0x6001C08")]
	internal ConstructionResponse(object resultObject, LogicalCallContext callCtx, IMethodCallMessage msg) { }

	[Address(RVA = "0x11B0DE4", Offset = "0x11B0DE4", Length = "0x4")]
	[Token(Token = "0x6001C09")]
	internal ConstructionResponse(Exception e, IMethodCallMessage msg) { }

	[Address(RVA = "0x11B0EEC", Offset = "0x11B0EEC", Length = "0x4")]
	[Token(Token = "0x6001C0A")]
	internal ConstructionResponse(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x11B0F78", Offset = "0x11B0F78", Length = "0x4")]
	[Token(Token = "0x6001C0B")]
	public virtual IDictionary get_Properties() { }

}

