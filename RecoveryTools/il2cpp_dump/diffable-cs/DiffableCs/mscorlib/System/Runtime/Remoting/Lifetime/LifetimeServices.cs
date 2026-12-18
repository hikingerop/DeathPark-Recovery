namespace System.Runtime.Remoting.Lifetime;

[ComVisible(True)]
[Token(Token = "0x2000348")]
public sealed class LifetimeServices
{
	[Token(Token = "0x4000DAB")]
	private static TimeSpan _leaseManagerPollTime; //Field offset: 0x0
	[Token(Token = "0x4000DAC")]
	private static TimeSpan _leaseTime; //Field offset: 0x8
	[Token(Token = "0x4000DAD")]
	private static TimeSpan _renewOnCallTime; //Field offset: 0x10
	[Token(Token = "0x4000DAE")]
	private static TimeSpan _sponsorshipTimeout; //Field offset: 0x18
	[Token(Token = "0x4000DAF")]
	private static LeaseManager _leaseManager; //Field offset: 0x20

	[Token(Token = "0x170002EB")]
	public static TimeSpan LeaseManagerPollTime
	{
		[Address(RVA = "0x11A280C", Offset = "0x11A280C", Length = "0x58")]
		[Token(Token = "0x6001AEA")]
		 get { } //Length: 88
		[Address(RVA = "0x1195984", Offset = "0x1195984", Length = "0x74")]
		[Token(Token = "0x6001AEB")]
		 set { } //Length: 116
	}

	[Token(Token = "0x170002EC")]
	public static TimeSpan LeaseTime
	{
		[Address(RVA = "0x11A2864", Offset = "0x11A2864", Length = "0x58")]
		[Token(Token = "0x6001AEC")]
		 get { } //Length: 88
		[Address(RVA = "0x11A28BC", Offset = "0x11A28BC", Length = "0x5C")]
		[Token(Token = "0x6001AED")]
		 set { } //Length: 92
	}

	[Token(Token = "0x170002ED")]
	public static TimeSpan RenewOnCallTime
	{
		[Address(RVA = "0x11A2918", Offset = "0x11A2918", Length = "0x58")]
		[Token(Token = "0x6001AEE")]
		 get { } //Length: 88
		[Address(RVA = "0x11A2970", Offset = "0x11A2970", Length = "0x5C")]
		[Token(Token = "0x6001AEF")]
		 set { } //Length: 92
	}

	[Token(Token = "0x170002EE")]
	public static TimeSpan SponsorshipTimeout
	{
		[Address(RVA = "0x11A29CC", Offset = "0x11A29CC", Length = "0x58")]
		[Token(Token = "0x6001AF0")]
		 get { } //Length: 88
		[Address(RVA = "0x11A2A24", Offset = "0x11A2A24", Length = "0x5C")]
		[Token(Token = "0x6001AF1")]
		 set { } //Length: 92
	}

	[Address(RVA = "0x11A2714", Offset = "0x11A2714", Length = "0xF8")]
	[Token(Token = "0x6001AE9")]
	private static LifetimeServices() { }

	[Address(RVA = "0x11A280C", Offset = "0x11A280C", Length = "0x58")]
	[Token(Token = "0x6001AEA")]
	public static TimeSpan get_LeaseManagerPollTime() { }

	[Address(RVA = "0x11A2864", Offset = "0x11A2864", Length = "0x58")]
	[Token(Token = "0x6001AEC")]
	public static TimeSpan get_LeaseTime() { }

	[Address(RVA = "0x11A2918", Offset = "0x11A2918", Length = "0x58")]
	[Token(Token = "0x6001AEE")]
	public static TimeSpan get_RenewOnCallTime() { }

	[Address(RVA = "0x11A29CC", Offset = "0x11A29CC", Length = "0x58")]
	[Token(Token = "0x6001AF0")]
	public static TimeSpan get_SponsorshipTimeout() { }

	[Address(RVA = "0x1195984", Offset = "0x1195984", Length = "0x74")]
	[Token(Token = "0x6001AEB")]
	public static void set_LeaseManagerPollTime(TimeSpan value) { }

	[Address(RVA = "0x11A28BC", Offset = "0x11A28BC", Length = "0x5C")]
	[Token(Token = "0x6001AED")]
	public static void set_LeaseTime(TimeSpan value) { }

	[Address(RVA = "0x11A2970", Offset = "0x11A2970", Length = "0x5C")]
	[Token(Token = "0x6001AEF")]
	public static void set_RenewOnCallTime(TimeSpan value) { }

	[Address(RVA = "0x11A2A24", Offset = "0x11A2A24", Length = "0x5C")]
	[Token(Token = "0x6001AF1")]
	public static void set_SponsorshipTimeout(TimeSpan value) { }

	[Address(RVA = "0x119B9EC", Offset = "0x119B9EC", Length = "0x68")]
	[Token(Token = "0x6001AF2")]
	internal static void TrackLifetime(ServerIdentity identity) { }

}

