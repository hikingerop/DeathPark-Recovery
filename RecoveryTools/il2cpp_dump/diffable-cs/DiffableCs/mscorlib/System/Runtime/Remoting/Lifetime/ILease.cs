namespace System.Runtime.Remoting.Lifetime;

[ComVisible(True)]
[Token(Token = "0x2000341")]
public interface ILease
{

	[Token(Token = "0x170002E5")]
	public TimeSpan CurrentLeaseTime
	{
		[Token(Token = "0x6001ACC")]
		 get { } //Length: 0
	}

	[Token(Token = "0x170002E6")]
	public LeaseState CurrentState
	{
		[Token(Token = "0x6001ACD")]
		 get { } //Length: 0
	}

	[Token(Token = "0x170002E7")]
	public TimeSpan RenewOnCallTime
	{
		[Token(Token = "0x6001ACE")]
		 get { } //Length: 0
	}

	[Token(Token = "0x6001ACC")]
	public TimeSpan get_CurrentLeaseTime() { }

	[Token(Token = "0x6001ACD")]
	public LeaseState get_CurrentState() { }

	[Token(Token = "0x6001ACE")]
	public TimeSpan get_RenewOnCallTime() { }

	[Token(Token = "0x6001ACF")]
	public TimeSpan Renew(TimeSpan renewalTime) { }

}

