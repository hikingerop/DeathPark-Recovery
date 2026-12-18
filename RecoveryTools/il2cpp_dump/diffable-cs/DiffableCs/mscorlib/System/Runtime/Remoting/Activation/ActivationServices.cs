namespace System.Runtime.Remoting.Activation;

[Token(Token = "0x2000368")]
internal class ActivationServices
{
	[Token(Token = "0x4000DD8")]
	private static IActivator _constructionActivator; //Field offset: 0x0

	[Token(Token = "0x1700030A")]
	private static IActivator ConstructionActivator
	{
		[Address(RVA = "0x11A7D00", Offset = "0x11A7D00", Length = "0x8C")]
		[Token(Token = "0x6001B67")]
		private get { } //Length: 140
	}

	[Address(RVA = "0x11A0BD4", Offset = "0x11A0BD4", Length = "0x224")]
	[Token(Token = "0x6001B68")]
	public static IMessage Activate(RemotingProxy proxy, ConstructionCall ctorCall) { }

	[Address(RVA = "0x11A8164", Offset = "0x11A8164", Length = "0x4")]
	[Token(Token = "0x6001B6D")]
	public static object AllocateUninitializedClassInstance(Type type) { }

	[Address(RVA = "0x119F7A4", Offset = "0x119F7A4", Length = "0x914")]
	[Token(Token = "0x6001B6A")]
	public static ConstructionCall CreateConstructionCall(Type type, string activationUrl, Object[] activationAttributes) { }

	[Address(RVA = "0x11A7FB8", Offset = "0x11A7FB8", Length = "0x1AC")]
	[Token(Token = "0x6001B6B")]
	public static IMessage CreateInstanceFromMessage(IConstructionCallMessage ctorCall) { }

	[Address(RVA = "0x11A8168", Offset = "0x11A8168", Length = "0x12C")]
	[Token(Token = "0x6001B6C")]
	public static object CreateProxyForType(Type type) { }

	[Address(RVA = "0x118F208", Offset = "0x118F208", Length = "0x4")]
	[Token(Token = "0x6001B6E")]
	public static void EnableProxyActivation(Type type, bool enable) { }

	[Address(RVA = "0x11A7D00", Offset = "0x11A7D00", Length = "0x8C")]
	[Token(Token = "0x6001B67")]
	private static IActivator get_ConstructionActivator() { }

	[Address(RVA = "0x11A7D94", Offset = "0x11A7D94", Length = "0x1D0")]
	[Token(Token = "0x6001B69")]
	public static IMessage RemoteActivate(IConstructionCallMessage ctorCall) { }

}

