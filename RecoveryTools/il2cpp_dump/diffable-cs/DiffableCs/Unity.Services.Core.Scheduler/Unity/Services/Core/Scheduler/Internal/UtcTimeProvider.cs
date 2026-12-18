namespace Unity.Services.Core.Scheduler.Internal;

[Token(Token = "0x2000009")]
internal class UtcTimeProvider : ITimeProvider
{

	[Token(Token = "0x17000004")]
	public override DateTime Now
	{
		[Address(RVA = "0x19A44E4", Offset = "0x19A44E4", Length = "0x50")]
		[Token(Token = "0x600001C")]
		 get { } //Length: 80
	}

	[Address(RVA = "0x19A3984", Offset = "0x19A3984", Length = "0x8")]
	[Token(Token = "0x600001D")]
	public UtcTimeProvider() { }

	[Address(RVA = "0x19A44E4", Offset = "0x19A44E4", Length = "0x50")]
	[Token(Token = "0x600001C")]
	public override DateTime get_Now() { }

}

