namespace Unity.Services.Core.Scheduler.Internal;

[Token(Token = "0x2000008")]
internal interface ITimeProvider
{

	[Token(Token = "0x17000003")]
	public DateTime Now
	{
		[Token(Token = "0x600001B")]
		 get { } //Length: 0
	}

	[Token(Token = "0x600001B")]
	public DateTime get_Now() { }

}

