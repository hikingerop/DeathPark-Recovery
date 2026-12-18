namespace System.Runtime.Remoting.Lifetime;

[Token(Token = "0x2000343")]
internal class Lease : MarshalByRefObject, ILease
{
	[Token(Token = "0x2000344")]
	private sealed class RenewalDelegate : MulticastDelegate
	{

		[Address(RVA = "0x11A1958", Offset = "0x11A1958", Length = "0x100")]
		[Token(Token = "0x6001ADB")]
		public RenewalDelegate(object object, IntPtr method) { }

		[Address(RVA = "0x11A1A58", Offset = "0x11A1A58", Length = "0x20")]
		[Token(Token = "0x6001ADD")]
		public override IAsyncResult BeginInvoke(ILease lease, AsyncCallback callback, object object) { }

		[Address(RVA = "0x11A1C5C", Offset = "0x11A1C5C", Length = "0x28")]
		[Token(Token = "0x6001ADE")]
		public override TimeSpan EndInvoke(IAsyncResult result) { }

		[Address(RVA = "0x11A1C84", Offset = "0x11A1C84", Length = "0x14")]
		[Token(Token = "0x6001ADC")]
		public override TimeSpan Invoke(ILease lease) { }

	}

	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000D9A")]
	private DateTime _leaseExpireTime; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000D9B")]
	private LeaseState _currentState; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000D9C")]
	private TimeSpan _initialLeaseTime; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000D9D")]
	private TimeSpan _renewOnCallTime; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000D9E")]
	private TimeSpan _sponsorshipTimeout; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000D9F")]
	private ArrayList _sponsors; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000DA0")]
	private Queue _renewingSponsors; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000DA1")]
	private RenewalDelegate _renewalDelegate; //Field offset: 0x50

	[Token(Token = "0x170002E8")]
	public override TimeSpan CurrentLeaseTime
	{
		[Address(RVA = "0x11A1324", Offset = "0x11A1324", Length = "0x68")]
		[Token(Token = "0x6001AD2")]
		 get { } //Length: 104
	}

	[Token(Token = "0x170002E9")]
	public override LeaseState CurrentState
	{
		[Address(RVA = "0x11A138C", Offset = "0x11A138C", Length = "0x8")]
		[Token(Token = "0x6001AD3")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170002EA")]
	public override TimeSpan RenewOnCallTime
	{
		[Address(RVA = "0x11A13A0", Offset = "0x11A13A0", Length = "0x8")]
		[Token(Token = "0x6001AD5")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x119B894", Offset = "0x119B894", Length = "0x158")]
	[Token(Token = "0x6001AD1")]
	public Lease() { }

	[Address(RVA = "0x11A1394", Offset = "0x11A1394", Length = "0xC")]
	[Token(Token = "0x6001AD4")]
	public void Activate() { }

	[Address(RVA = "0x11A1718", Offset = "0x11A1718", Length = "0x240")]
	[Token(Token = "0x6001AD9")]
	private void CheckNextSponsor() { }

	[Address(RVA = "0x11A1324", Offset = "0x11A1324", Length = "0x68")]
	[Token(Token = "0x6001AD2")]
	public override TimeSpan get_CurrentLeaseTime() { }

	[Address(RVA = "0x11A138C", Offset = "0x11A138C", Length = "0x8")]
	[Token(Token = "0x6001AD3")]
	public override LeaseState get_CurrentState() { }

	[Address(RVA = "0x11A13A0", Offset = "0x11A13A0", Length = "0x8")]
	[Token(Token = "0x6001AD5")]
	public override TimeSpan get_RenewOnCallTime() { }

	[Address(RVA = "0x11A1A78", Offset = "0x11A1A78", Length = "0x1E4")]
	[Token(Token = "0x6001ADA")]
	private void ProcessSponsorResponse(object state, bool timedOut) { }

	[Address(RVA = "0x11A13A8", Offset = "0x11A13A8", Length = "0x8C")]
	[Token(Token = "0x6001AD6")]
	public override TimeSpan Renew(TimeSpan renewalTime) { }

	[Address(RVA = "0x11A1434", Offset = "0x11A1434", Length = "0x148")]
	[Token(Token = "0x6001AD7")]
	public override void Unregister(ISponsor obj) { }

	[Address(RVA = "0x11A157C", Offset = "0x11A157C", Length = "0x19C")]
	[Token(Token = "0x6001AD8")]
	internal void UpdateState() { }

}

