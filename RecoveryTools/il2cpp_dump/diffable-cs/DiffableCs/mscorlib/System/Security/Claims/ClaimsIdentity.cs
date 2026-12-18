namespace System.Security.Claims;

[ComVisible(True)]
[Token(Token = "0x2000317")]
public class ClaimsIdentity : IIdentity
{
	[CompilerGenerated]
	[Token(Token = "0x2000318")]
	private sealed class <get_Claims>d__51 : IEnumerable<Claim>, IEnumerable, IEnumerator<Claim>, IDisposable, IEnumerator
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000D21")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000D22")]
		private Claim <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000D23")]
		private int <>l__initialThreadId; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000D24")]
		public ClaimsIdentity <>4__this; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000D25")]
		private int <i>5__2; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000D26")]
		private IEnumerator<Claim> <>7__wrap2; //Field offset: 0x38

		[Token(Token = "0x170002B3")]
		private override Claim System.Collections.Generic.IEnumerator<System.Security.Claims.Claim>.Current
		{
			[Address(RVA = "0x118B890", Offset = "0x118B890", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x60019BA")]
			private get { } //Length: 8
		}

		[Token(Token = "0x170002B4")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0x118B8D0", Offset = "0x118B8D0", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x60019BC")]
			private get { } //Length: 8
		}

		[Address(RVA = "0x118A284", Offset = "0x118A284", Length = "0x34")]
		[DebuggerHidden]
		[Token(Token = "0x60019B6")]
		public <get_Claims>d__51(int <>1__state) { }

		[Address(RVA = "0x118B7E0", Offset = "0x118B7E0", Length = "0xB0")]
		[Token(Token = "0x60019B9")]
		private void <>m__Finally1() { }

		[Address(RVA = "0x118B3E8", Offset = "0x118B3E8", Length = "0x3F8")]
		[Token(Token = "0x60019B8")]
		private override bool MoveNext() { }

		[Address(RVA = "0x118B8D8", Offset = "0x118B8D8", Length = "0x9C")]
		[DebuggerHidden]
		[Token(Token = "0x60019BD")]
		private override IEnumerator<Claim> System.Collections.Generic.IEnumerable<System.Security.Claims.Claim>.GetEnumerator() { }

		[Address(RVA = "0x118B890", Offset = "0x118B890", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x60019BA")]
		private override Claim System.Collections.Generic.IEnumerator<System.Security.Claims.Claim>.get_Current() { }

		[Address(RVA = "0x118B974", Offset = "0x118B974", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x60019BE")]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[Address(RVA = "0x118B8D0", Offset = "0x118B8D0", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x60019BC")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0x118B898", Offset = "0x118B898", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x60019BB")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0x118B3CC", Offset = "0x118B3CC", Length = "0x1C")]
		[DebuggerHidden]
		[Token(Token = "0x60019B7")]
		private override void System.IDisposable.Dispose() { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000D14")]
	private Byte[] m_userSerializationData; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000D15")]
	private List<Claim> m_instanceClaims; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000D16")]
	private Collection<IEnumerable`1<Claim>> m_externalClaims; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000D17")]
	private string m_nameType; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000D18")]
	private string m_roleType; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[OptionalField(VersionAdded = 2)]
	[Token(Token = "0x4000D19")]
	private string m_version; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[OptionalField(VersionAdded = 2)]
	[Token(Token = "0x4000D1A")]
	private ClaimsIdentity m_actor; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[OptionalField(VersionAdded = 2)]
	[Token(Token = "0x4000D1B")]
	private string m_authenticationType; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[OptionalField(VersionAdded = 2)]
	[Token(Token = "0x4000D1C")]
	private object m_bootstrapContext; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[OptionalField(VersionAdded = 2)]
	[Token(Token = "0x4000D1D")]
	private string m_label; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[OptionalField(VersionAdded = 2)]
	[Token(Token = "0x4000D1E")]
	private string m_serializedNameType; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[OptionalField(VersionAdded = 2)]
	[Token(Token = "0x4000D1F")]
	private string m_serializedRoleType; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[OptionalField(VersionAdded = 2)]
	[Token(Token = "0x4000D20")]
	private string m_serializedClaims; //Field offset: 0x70

	[Token(Token = "0x170002B0")]
	public ClaimsIdentity Actor
	{
		[Address(RVA = "0x118A180", Offset = "0x118A180", Length = "0x8")]
		[Token(Token = "0x60019A6")]
		 get { } //Length: 8
		[Address(RVA = "0x118A188", Offset = "0x118A188", Length = "0x88")]
		[Token(Token = "0x60019A7")]
		 set { } //Length: 136
	}

	[Token(Token = "0x170002AF")]
	public override string AuthenticationType
	{
		[Address(RVA = "0x118A178", Offset = "0x118A178", Length = "0x8")]
		[Token(Token = "0x60019A5")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170002B1")]
	public override IEnumerable<Claim> Claims
	{
		[Address(RVA = "0x118A210", Offset = "0x118A210", Length = "0x74")]
		[IteratorStateMachine(typeof(<get_Claims>d__51))]
		[Token(Token = "0x60019A8")]
		 get { } //Length: 116
	}

	[Token(Token = "0x170002B2")]
	public override string Name
	{
		[Address(RVA = "0x118A2B8", Offset = "0x118A2B8", Length = "0x24")]
		[Token(Token = "0x60019A9")]
		 get { } //Length: 36
	}

	[Address(RVA = "0x1188E08", Offset = "0x1188E08", Length = "0x1C")]
	[Token(Token = "0x60019A0")]
	public ClaimsIdentity() { }

	[Address(RVA = "0x1188E24", Offset = "0x1188E24", Length = "0x1C")]
	[Token(Token = "0x60019A1")]
	public ClaimsIdentity(IEnumerable<Claim> claims) { }

	[Address(RVA = "0x1188E40", Offset = "0x1188E40", Length = "0x8")]
	[Token(Token = "0x60019A2")]
	public ClaimsIdentity(IIdentity identity, IEnumerable<Claim> claims, string authenticationType, string nameType, string roleType) { }

	[Address(RVA = "0x1188E48", Offset = "0x1188E48", Length = "0x648")]
	[Token(Token = "0x60019A3")]
	internal ClaimsIdentity(IIdentity identity, IEnumerable<Claim> claims, string authenticationType, string nameType, string roleType, bool checkAuthType) { }

	[Address(RVA = "0x1189888", Offset = "0x1189888", Length = "0x194")]
	[Token(Token = "0x60019A4")]
	protected ClaimsIdentity(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x118A2DC", Offset = "0x118A2DC", Length = "0x148")]
	[Token(Token = "0x60019AA")]
	public override ClaimsIdentity Clone() { }

	[Address(RVA = "0x1189A1C", Offset = "0x1189A1C", Length = "0x75C")]
	[Token(Token = "0x60019B5")]
	private void Deserialize(SerializationInfo info, StreamingContext context, bool useContext) { }

	[Address(RVA = "0x118AAA8", Offset = "0x118AAA8", Length = "0x2E8")]
	[Token(Token = "0x60019B2")]
	private void DeserializeClaims(string serializedClaims) { }

	[Address(RVA = "0x118A424", Offset = "0x118A424", Length = "0x32C")]
	[Token(Token = "0x60019AD")]
	public override Claim FindFirst(string type) { }

	[Address(RVA = "0x118A180", Offset = "0x118A180", Length = "0x8")]
	[Token(Token = "0x60019A6")]
	public ClaimsIdentity get_Actor() { }

	[Address(RVA = "0x118A178", Offset = "0x118A178", Length = "0x8")]
	[Token(Token = "0x60019A5")]
	public override string get_AuthenticationType() { }

	[Address(RVA = "0x118A210", Offset = "0x118A210", Length = "0x74")]
	[IteratorStateMachine(typeof(<get_Claims>d__51))]
	[Token(Token = "0x60019A8")]
	public override IEnumerable<Claim> get_Claims() { }

	[Address(RVA = "0x118A2B8", Offset = "0x118A2B8", Length = "0x24")]
	[Token(Token = "0x60019A9")]
	public override string get_Name() { }

	[Address(RVA = "0x118AE60", Offset = "0x118AE60", Length = "0x56C")]
	[Token(Token = "0x60019B1")]
	protected override void GetObjectData(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x1189490", Offset = "0x1189490", Length = "0x40")]
	[Token(Token = "0x60019B4")]
	private bool IsCircular(ClaimsIdentity subject) { }

	[Address(RVA = "0x118A9D4", Offset = "0x118A9D4", Length = "0xD4")]
	[OnDeserialized]
	[Token(Token = "0x60019AF")]
	private void OnDeserializedMethod(StreamingContext context) { }

	[Address(RVA = "0x118AD90", Offset = "0x118AD90", Length = "0xD0")]
	[OnDeserializing]
	[Token(Token = "0x60019B0")]
	private void OnDeserializingMethod(StreamingContext context) { }

	[Address(RVA = "0x118A750", Offset = "0x118A750", Length = "0x64")]
	[OnSerializing]
	[Token(Token = "0x60019AE")]
	private void OnSerializingMethod(StreamingContext context) { }

	[Address(RVA = "0x11897EC", Offset = "0x11897EC", Length = "0x9C")]
	[Token(Token = "0x60019AC")]
	private void SafeAddClaim(Claim claim) { }

	[Address(RVA = "0x11894D0", Offset = "0x11894D0", Length = "0x31C")]
	[Token(Token = "0x60019AB")]
	private void SafeAddClaims(IEnumerable<Claim> claims) { }

	[Address(RVA = "0x118A7B4", Offset = "0x118A7B4", Length = "0x220")]
	[Token(Token = "0x60019B3")]
	private string SerializeClaims() { }

	[Address(RVA = "0x118A188", Offset = "0x118A188", Length = "0x88")]
	[Token(Token = "0x60019A7")]
	public void set_Actor(ClaimsIdentity value) { }

}

