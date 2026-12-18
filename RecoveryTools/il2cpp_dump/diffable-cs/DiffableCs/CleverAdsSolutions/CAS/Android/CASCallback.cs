namespace CAS.Android;

[Token(Token = "0x2000014")]
internal class CASCallback : AndroidJavaProxy
{
	[CompilerGenerated]
	[Token(Token = "0x2000016")]
	private sealed class <>c__DisplayClass3_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400007E")]
		public CASCallback <>4__this; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400007F")]
		public int action; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000080")]
		public string initError; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000081")]
		public string countryCode; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000082")]
		public bool isConsentRequired; //Field offset: 0x30
		[FieldOffset(Offset = "0x31")]
		[Token(Token = "0x4000083")]
		public bool isTestMode; //Field offset: 0x31
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000084")]
		public int consentFlowStatus; //Field offset: 0x34

		[Address(RVA = "0xEC8640", Offset = "0xEC8640", Length = "0x8")]
		[Token(Token = "0x6000111")]
		public <>c__DisplayClass3_0() { }

		[Address(RVA = "0xEC8650", Offset = "0xEC8650", Length = "0x88")]
		[Token(Token = "0x6000112")]
		internal void <Invoke>b__0() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000017")]
	private sealed class <>c__DisplayClass3_1
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000085")]
		public int type; //Field offset: 0x10
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000086")]
		public int error; //Field offset: 0x14
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000087")]
		public string errorMessage; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000088")]
		public AndroidJavaObject impression; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000089")]
		public <>c__DisplayClass3_0 CS$<>8__locals1; //Field offset: 0x28

		[Address(RVA = "0xEC8648", Offset = "0xEC8648", Length = "0x8")]
		[Token(Token = "0x6000113")]
		public <>c__DisplayClass3_1() { }

		[Address(RVA = "0xEC86D8", Offset = "0xEC86D8", Length = "0xE0")]
		[Token(Token = "0x6000114")]
		internal void <Invoke>b__1() { }

	}

	[Token(Token = "0x2000015")]
	public interface Handler
	{

		[Token(Token = "0x6000110")]
		public void HandleCallback(int action, int type, int error, string errorMessage, object impression) { }

	}

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400007D")]
	private readonly Handler _client; //Field offset: 0x20

	[Address(RVA = "0xEC7E24", Offset = "0xEC7E24", Length = "0x84")]
	[Token(Token = "0x600010E")]
	internal CASCallback(Handler client) { }

	[Address(RVA = "0xEC7EA8", Offset = "0xEC7EA8", Length = "0x798")]
	[Token(Token = "0x600010F")]
	public virtual AndroidJavaObject Invoke(string methodName, Object[] args) { }

}

