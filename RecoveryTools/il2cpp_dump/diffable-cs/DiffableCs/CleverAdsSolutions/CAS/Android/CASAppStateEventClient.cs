namespace CAS.Android;

[Token(Token = "0x2000018")]
internal class CASAppStateEventClient : AndroidJavaProxy, IAppStateEventClient
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400008A")]
	private Action OnApplicationBackground; //Field offset: 0x20
	[CompilerGenerated]
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400008B")]
	private Action OnApplicationForeground; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400008C")]
	private readonly AndroidJavaObject _bridge; //Field offset: 0x30

	[Token(Token = "0x14000028")]
	public override event Action OnApplicationBackground
	{
		[Address(RVA = "0xEC87B8", Offset = "0xEC87B8", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x6000115")]
		 add { } //Length: 156
		[Address(RVA = "0xEC8854", Offset = "0xEC8854", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x6000116")]
		 remove { } //Length: 156
	}

	[Token(Token = "0x14000029")]
	public override event Action OnApplicationForeground
	{
		[Address(RVA = "0xEC88F0", Offset = "0xEC88F0", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x6000117")]
		 add { } //Length: 156
		[Address(RVA = "0xEC898C", Offset = "0xEC898C", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x6000118")]
		 remove { } //Length: 156
	}

	[Address(RVA = "0xEC5998", Offset = "0xEC5998", Length = "0x11C")]
	[Token(Token = "0x6000119")]
	internal CASAppStateEventClient() { }

	[Address(RVA = "0xEC87B8", Offset = "0xEC87B8", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x6000115")]
	public override void add_OnApplicationBackground(Action value) { }

	[Address(RVA = "0xEC88F0", Offset = "0xEC88F0", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x6000117")]
	public override void add_OnApplicationForeground(Action value) { }

	[Address(RVA = "0xEC8A28", Offset = "0xEC8A28", Length = "0x124")]
	[Token(Token = "0x600011A")]
	public virtual AndroidJavaObject Invoke(string methodName, Object[] args) { }

	[Address(RVA = "0xEC8854", Offset = "0xEC8854", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x6000116")]
	public override void remove_OnApplicationBackground(Action value) { }

	[Address(RVA = "0xEC898C", Offset = "0xEC898C", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x6000118")]
	public override void remove_OnApplicationForeground(Action value) { }

}

