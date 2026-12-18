namespace CAS.Android;

[Token(Token = "0x2000019")]
internal class CASConsentFlowCallback : AndroidJavaProxy
{
	[CompilerGenerated]
	[Token(Token = "0x200001A")]
	private sealed class <>c__DisplayClass2_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400008E")]
		public Status status; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400008F")]
		public Action<Status> callback; //Field offset: 0x18

		[Address(RVA = "0xEC8E5C", Offset = "0xEC8E5C", Length = "0x8")]
		[Token(Token = "0x600011D")]
		public <>c__DisplayClass2_0() { }

		[Address(RVA = "0xEC8E64", Offset = "0xEC8E64", Length = "0x34")]
		[Token(Token = "0x600011E")]
		internal void <Invoke>b__0() { }

	}

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400008D")]
	private Action<Status> OnResult; //Field offset: 0x20

	[Address(RVA = "0xEC8B4C", Offset = "0xEC8B4C", Length = "0x84")]
	[Token(Token = "0x600011B")]
	internal CASConsentFlowCallback(Action<Status> OnResult) { }

	[Address(RVA = "0xEC8BD0", Offset = "0xEC8BD0", Length = "0x28C")]
	[Token(Token = "0x600011C")]
	public virtual AndroidJavaObject Invoke(string methodName, Object[] args) { }

}

