namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000091")]
internal class RetryService : IRetryService
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40000F0")]
	private readonly IUtil m_Util; //Field offset: 0x10

	[Address(RVA = "0x188F754", Offset = "0x188F754", Length = "0x28")]
	[Token(Token = "0x60001C2")]
	internal RetryService(IUtil util) { }

	[Address(RVA = "0x188F77C", Offset = "0x188F77C", Length = "0x74")]
	[Token(Token = "0x60001C3")]
	public override IRetryRequest CreateRequest(Action request, IRetryPolicy retryPolicy) { }

}

