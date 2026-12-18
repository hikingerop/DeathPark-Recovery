namespace System.Runtime.Remoting.Activation;

[Token(Token = "0x200036F")]
internal class RemoteActivationAttribute : Attribute, IContextAttribute
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000DDC")]
	private IList _contextProperties; //Field offset: 0x10

	[Address(RVA = "0x11A8B60", Offset = "0x11A8B60", Length = "0x28")]
	[Token(Token = "0x6001B80")]
	public RemoteActivationAttribute(IList contextProperties) { }

	[Address(RVA = "0x11A8B90", Offset = "0x11A8B90", Length = "0x3B0")]
	[Token(Token = "0x6001B82")]
	public override void GetPropertiesForNewContext(IConstructionCallMessage ctor) { }

	[Address(RVA = "0x11A8B88", Offset = "0x11A8B88", Length = "0x8")]
	[Token(Token = "0x6001B81")]
	public override bool IsContextOK(Context ctx, IConstructionCallMessage ctor) { }

}

