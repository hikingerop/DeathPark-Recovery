namespace System.Runtime.Remoting.Lifetime;

[Token(Token = "0x2000345")]
internal class LeaseManager
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000DA2")]
	private ArrayList _objects; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000DA3")]
	private Timer _timer; //Field offset: 0x18

	[Address(RVA = "0x11A228C", Offset = "0x11A228C", Length = "0x60")]
	[Token(Token = "0x6001AE4")]
	public LeaseManager() { }

	[Address(RVA = "0x11A202C", Offset = "0x11A202C", Length = "0x260")]
	[Token(Token = "0x6001AE3")]
	public void ManageLeases(object state) { }

	[Address(RVA = "0x11A1C98", Offset = "0x11A1C98", Length = "0xF0")]
	[Token(Token = "0x6001ADF")]
	public void SetPollTime(TimeSpan timeSpan) { }

	[Address(RVA = "0x11A1EBC", Offset = "0x11A1EBC", Length = "0x154")]
	[Token(Token = "0x6001AE1")]
	public void StartManager() { }

	[Address(RVA = "0x11A2010", Offset = "0x11A2010", Length = "0x1C")]
	[Token(Token = "0x6001AE2")]
	public void StopManager() { }

	[Address(RVA = "0x11A1D88", Offset = "0x11A1D88", Length = "0x134")]
	[Token(Token = "0x6001AE0")]
	public void TrackLifetime(ServerIdentity identity) { }

}

