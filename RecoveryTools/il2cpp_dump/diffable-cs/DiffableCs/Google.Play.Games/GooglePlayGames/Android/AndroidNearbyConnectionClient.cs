namespace GooglePlayGames.Android;

[Token(Token = "0x2000049")]
public class AndroidNearbyConnectionClient : INearbyConnectionClient
{
	[CompilerGenerated]
	[Token(Token = "0x2000054")]
	private sealed class <>c__DisplayClass11_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40000D2")]
		public Nullable<TimeSpan> advertisingDuration; //Field offset: 0x10

		[Address(RVA = "0x10E5CD4", Offset = "0x10E5CD4", Length = "0x8")]
		[Token(Token = "0x60001A5")]
		public <>c__DisplayClass11_0() { }

		[Address(RVA = "0x10EA09C", Offset = "0x10EA09C", Length = "0xC")]
		[Token(Token = "0x60001A6")]
		internal void <StartAdvertising>b__0(AndroidJavaObject v) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000055")]
	private sealed class <>c__DisplayClass18_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40000D3")]
		public Nullable<TimeSpan> advertisingDuration; //Field offset: 0x10

		[Address(RVA = "0x10E7394", Offset = "0x10E7394", Length = "0x8")]
		[Token(Token = "0x60001A7")]
		public <>c__DisplayClass18_0() { }

		[Address(RVA = "0x10EA10C", Offset = "0x10EA10C", Length = "0xC")]
		[Token(Token = "0x60001A8")]
		internal void <StartDiscovery>b__0(AndroidJavaObject v) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000056")]
	private sealed class <>c__DisplayClass31_0
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000D4")]
		public Action<T> toConvert; //Field offset: 0x0

		[Address(RVA = "0xF6E1C8", Offset = "0xF6E1C8", Length = "0x8")]
		[Token(Token = "0x60001A9")]
		public <>c__DisplayClass31_0`1() { }

		[Address(RVA = "0xF6E1D0", Offset = "0xF6E1D0", Length = "0x1B8")]
		[Token(Token = "0x60001AA")]
		internal void <ToOnGameThread>b__0(T val) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000057")]
	private sealed class <>c__DisplayClass31_1
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000D5")]
		public T val; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000D6")]
		public <>c__DisplayClass31_0<T> CS$<>8__locals1; //Field offset: 0x0

		[Address(RVA = "0xF6E388", Offset = "0xF6E388", Length = "0x8")]
		[Token(Token = "0x60001AB")]
		public <>c__DisplayClass31_1`1() { }

		[Address(RVA = "0xF6E390", Offset = "0xF6E390", Length = "0x104")]
		[Token(Token = "0x60001AC")]
		internal void <ToOnGameThread>b__1() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000058")]
	private sealed class <>c__DisplayClass32_0
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000D7")]
		public Action<T1, T2> toConvert; //Field offset: 0x0

		[Address(RVA = "0xF6E494", Offset = "0xF6E494", Length = "0x8")]
		[Token(Token = "0x60001AD")]
		public <>c__DisplayClass32_0`2() { }

		[Address(RVA = "0xF6E49C", Offset = "0xF6E49C", Length = "0x224")]
		[Token(Token = "0x60001AE")]
		internal void <ToOnGameThread>b__0(T1 val1, T2 val2) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000059")]
	private sealed class <>c__DisplayClass32_1
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000D8")]
		public T1 val1; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000D9")]
		public T2 val2; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000DA")]
		public <>c__DisplayClass32_0<T1, T2> CS$<>8__locals1; //Field offset: 0x0

		[Address(RVA = "0xF6E6C0", Offset = "0xF6E6C0", Length = "0x8")]
		[Token(Token = "0x60001AF")]
		public <>c__DisplayClass32_1`2() { }

		[Address(RVA = "0xF6E6C8", Offset = "0xF6E6C8", Length = "0x164")]
		[Token(Token = "0x60001B0")]
		internal void <ToOnGameThread>b__1() { }

	}

	[Token(Token = "0x200004A")]
	private class AdvertisingConnectionLifecycleCallbackProxy : AndroidJavaProxy
	{
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40000BD")]
		private Action<AdvertisingResult> mResultCallback; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40000BE")]
		private Action<ConnectionRequest> mConnectionRequestCallback; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40000BF")]
		private AndroidNearbyConnectionClient mClient; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40000C0")]
		private string mLocalEndpointName; //Field offset: 0x38

		[Address(RVA = "0x10E5CDC", Offset = "0x10E5CDC", Length = "0x98")]
		[Token(Token = "0x6000189")]
		public AdvertisingConnectionLifecycleCallbackProxy(Action<AdvertisingResult> resultCallback, Action<ConnectionRequest> connectionRequestCallback, AndroidNearbyConnectionClient client) { }

		[Address(RVA = "0x10E8760", Offset = "0x10E8760", Length = "0x1B0")]
		[Token(Token = "0x600018A")]
		public void onConnectionInitiated(string endpointId, AndroidJavaObject connectionInfo) { }

		[Address(RVA = "0x10E8910", Offset = "0x10E8910", Length = "0x2E0")]
		[Token(Token = "0x600018B")]
		public void onConnectionResult(string endpointId, AndroidJavaObject connectionResolution) { }

		[Address(RVA = "0x10E8BF0", Offset = "0x10E8BF0", Length = "0xC0")]
		[Token(Token = "0x600018C")]
		public void onDisconnected(string endpointId) { }

	}

	[Token(Token = "0x200004C")]
	private class DiscoveringConnectionLifecycleCallback : AndroidJavaProxy
	{
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40000C2")]
		private Action<ConnectionResponse> mResponseCallback; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40000C3")]
		private IMessageListener mListener; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40000C4")]
		private AndroidJavaObject mClient; //Field offset: 0x30

		[Address(RVA = "0x10E67EC", Offset = "0x10E67EC", Length = "0x98")]
		[Token(Token = "0x600018F")]
		public DiscoveringConnectionLifecycleCallback(Action<ConnectionResponse> responseCallback, IMessageListener listener, AndroidJavaObject client) { }

		[Address(RVA = "0x10E8EC8", Offset = "0x10E8EC8", Length = "0x338")]
		[Token(Token = "0x6000190")]
		public void onConnectionInitiated(string endpointId, AndroidJavaObject connectionInfo) { }

		[Address(RVA = "0x10E9200", Offset = "0x10E9200", Length = "0x400")]
		[Token(Token = "0x6000191")]
		public void onConnectionResult(string endpointId, AndroidJavaObject connectionResolution) { }

		[Address(RVA = "0x10E9600", Offset = "0x10E9600", Length = "0xAC")]
		[Token(Token = "0x6000192")]
		public void onDisconnected(string endpointId) { }

	}

	[Token(Token = "0x200004D")]
	private class EndpointDiscoveryCallback : AndroidJavaProxy
	{
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40000C5")]
		private IDiscoveryListener mListener; //Field offset: 0x20

		[Address(RVA = "0x10E73C4", Offset = "0x10E73C4", Length = "0x84")]
		[Token(Token = "0x6000193")]
		public EndpointDiscoveryCallback(IDiscoveryListener listener) { }

		[Address(RVA = "0x10E97A0", Offset = "0x10E97A0", Length = "0x198")]
		[Token(Token = "0x6000196")]
		private EndpointDetails CreateEndPointDetails(string endpointId, AndroidJavaObject endpointInfo) { }

		[Address(RVA = "0x10E96AC", Offset = "0x10E96AC", Length = "0xF4")]
		[Token(Token = "0x6000194")]
		public void onEndpointFound(string endpointId, AndroidJavaObject endpointInfo) { }

		[Address(RVA = "0x10E9938", Offset = "0x10E9938", Length = "0xAC")]
		[Token(Token = "0x6000195")]
		public void onEndpointLost(string endpointId) { }

	}

	[Token(Token = "0x2000051")]
	private class OnGameThreadDiscoveryListener : IDiscoveryListener
	{
		[CompilerGenerated]
		[Token(Token = "0x2000052")]
		private sealed class <>c__DisplayClass2_0
		{
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x40000CE")]
			public OnGameThreadDiscoveryListener <>4__this; //Field offset: 0x10
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x40000CF")]
			public EndpointDetails discoveredEndpoint; //Field offset: 0x18

			[Address(RVA = "0x10E9E24", Offset = "0x10E9E24", Length = "0x8")]
			[Token(Token = "0x60001A1")]
			public <>c__DisplayClass2_0() { }

			[Address(RVA = "0x10E9F0C", Offset = "0x10E9F0C", Length = "0xDC")]
			[Token(Token = "0x60001A2")]
			internal void <OnEndpointFound>b__0() { }

		}

		[CompilerGenerated]
		[Token(Token = "0x2000053")]
		private sealed class <>c__DisplayClass3_0
		{
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x40000D0")]
			public OnGameThreadDiscoveryListener <>4__this; //Field offset: 0x10
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x40000D1")]
			public string lostEndpointId; //Field offset: 0x18

			[Address(RVA = "0x10E9F04", Offset = "0x10E9F04", Length = "0x8")]
			[Token(Token = "0x60001A3")]
			public <>c__DisplayClass3_0() { }

			[Address(RVA = "0x10E9FE8", Offset = "0x10E9FE8", Length = "0xB4")]
			[Token(Token = "0x60001A4")]
			internal void <OnEndpointLost>b__0() { }

		}

		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40000CD")]
		private readonly IDiscoveryListener mListener; //Field offset: 0x10

		[Address(RVA = "0x10E739C", Offset = "0x10E739C", Length = "0x28")]
		[Token(Token = "0x600019E")]
		public OnGameThreadDiscoveryListener(IDiscoveryListener listener) { }

		[Address(RVA = "0x10E9D3C", Offset = "0x10E9D3C", Length = "0xE8")]
		[Token(Token = "0x600019F")]
		public override void OnEndpointFound(EndpointDetails discoveredEndpoint) { }

		[Address(RVA = "0x10E9E2C", Offset = "0x10E9E2C", Length = "0xD8")]
		[Token(Token = "0x60001A0")]
		public override void OnEndpointLost(string lostEndpointId) { }

	}

	[Token(Token = "0x200004E")]
	private class OnGameThreadMessageListener : IMessageListener
	{
		[CompilerGenerated]
		[Token(Token = "0x200004F")]
		private sealed class <>c__DisplayClass2_0
		{
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x40000C7")]
			public OnGameThreadMessageListener <>4__this; //Field offset: 0x10
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x40000C8")]
			public string remoteEndpointId; //Field offset: 0x18
			[FieldOffset(Offset = "0x20")]
			[Token(Token = "0x40000C9")]
			public Byte[] data; //Field offset: 0x20
			[FieldOffset(Offset = "0x28")]
			[Token(Token = "0x40000CA")]
			public bool isReliableMessage; //Field offset: 0x28

			[Address(RVA = "0x10E9AD8", Offset = "0x10E9AD8", Length = "0x8")]
			[Token(Token = "0x600019A")]
			public <>c__DisplayClass2_0() { }

			[Address(RVA = "0x10E9BC0", Offset = "0x10E9BC0", Length = "0xC8")]
			[Token(Token = "0x600019B")]
			internal void <OnMessageReceived>b__0() { }

		}

		[CompilerGenerated]
		[Token(Token = "0x2000050")]
		private sealed class <>c__DisplayClass3_0
		{
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x40000CB")]
			public OnGameThreadMessageListener <>4__this; //Field offset: 0x10
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x40000CC")]
			public string remoteEndpointId; //Field offset: 0x18

			[Address(RVA = "0x10E9BB8", Offset = "0x10E9BB8", Length = "0x8")]
			[Token(Token = "0x600019C")]
			public <>c__DisplayClass3_0() { }

			[Address(RVA = "0x10E9C88", Offset = "0x10E9C88", Length = "0xB4")]
			[Token(Token = "0x600019D")]
			internal void <OnRemoteEndpointDisconnected>b__0() { }

		}

		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40000C6")]
		private readonly IMessageListener mListener; //Field offset: 0x10

		[Address(RVA = "0x10E677C", Offset = "0x10E677C", Length = "0x70")]
		[Token(Token = "0x6000197")]
		public OnGameThreadMessageListener(IMessageListener listener) { }

		[Address(RVA = "0x10E99E4", Offset = "0x10E99E4", Length = "0xF4")]
		[Token(Token = "0x6000198")]
		public override void OnMessageReceived(string remoteEndpointId, Byte[] data, bool isReliableMessage) { }

		[Address(RVA = "0x10E9AE0", Offset = "0x10E9AE0", Length = "0xD8")]
		[Token(Token = "0x6000199")]
		public override void OnRemoteEndpointDisconnected(string remoteEndpointId) { }

	}

	[Token(Token = "0x200004B")]
	private class PayloadCallback : AndroidJavaProxy
	{
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40000C1")]
		private IMessageListener mListener; //Field offset: 0x20

		[Address(RVA = "0x10E6C34", Offset = "0x10E6C34", Length = "0x84")]
		[Token(Token = "0x600018D")]
		public PayloadCallback(IMessageListener listener) { }

		[Address(RVA = "0x10E8CB0", Offset = "0x10E8CB0", Length = "0x218")]
		[Token(Token = "0x600018E")]
		public void onPayloadReceived(string endpointId, AndroidJavaObject payload) { }

	}

	[Token(Token = "0x40000B9")]
	private static readonly long NearbyClientId; //Field offset: 0x0
	[Token(Token = "0x40000BA")]
	private static readonly int ApplicationInfoFlags; //Field offset: 0x8
	[Token(Token = "0x40000BB")]
	private static readonly string ServiceId; //Field offset: 0x10
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40000B8")]
	private AndroidJavaObject mClient; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40000BC")]
	protected IMessageListener mAdvertisingMessageListener; //Field offset: 0x18

	[Address(RVA = "0x10E8700", Offset = "0x10E8700", Length = "0x60")]
	[Token(Token = "0x6000188")]
	private static AndroidNearbyConnectionClient() { }

	[Address(RVA = "0x10D2F18", Offset = "0x10D2F18", Length = "0x250")]
	[Token(Token = "0x6000172")]
	public AndroidNearbyConnectionClient() { }

	[Address(RVA = "0x10E6884", Offset = "0x10E6884", Length = "0x3B0")]
	[Token(Token = "0x600017C")]
	public override void AcceptConnectionRequest(string remoteEndpointId, Byte[] payload, IMessageListener listener) { }

	[Address(RVA = "0x10E5D74", Offset = "0x10E5D74", Length = "0x534")]
	[Token(Token = "0x6000179")]
	private AndroidJavaObject CreateAdvertisingOptions() { }

	[Address(RVA = "0x10E7448", Offset = "0x10E7448", Length = "0x534")]
	[Token(Token = "0x600017E")]
	private AndroidJavaObject CreateDiscoveryOptions() { }

	[Address(RVA = "0x10E7BE0", Offset = "0x10E7BE0", Length = "0xC8")]
	[Token(Token = "0x6000181")]
	public override void DisconnectFromEndpoint(string remoteEndpointId) { }

	[Address(RVA = "0x10E7D78", Offset = "0x10E7D78", Length = "0x1D0")]
	[Token(Token = "0x6000183")]
	public override string GetAppBundleId() { }

	[Address(RVA = "0x10E7F48", Offset = "0x10E7F48", Length = "0x58")]
	[Token(Token = "0x6000184")]
	public override string GetServiceId() { }

	[Address(RVA = "0x10E50B4", Offset = "0x10E50B4", Length = "0x47C")]
	[Token(Token = "0x6000177")]
	private void InternalSend(List<String> recipientEndpointIds, Byte[] payload) { }

	[Address(RVA = "0x10E50A8", Offset = "0x10E50A8", Length = "0x8")]
	[Token(Token = "0x6000174")]
	public override int MaxReliableMessagePayloadLength() { }

	[Address(RVA = "0x10E50A0", Offset = "0x10E50A0", Length = "0x8")]
	[Token(Token = "0x6000173")]
	public override int MaxUnreliableMessagePayloadLength() { }

	[Address(RVA = "0x10E7FA0", Offset = "0x10E7FA0", Length = "0x760")]
	[Token(Token = "0x6000185")]
	private static string ReadServiceId() { }

	[Address(RVA = "0x10E7A44", Offset = "0x10E7A44", Length = "0x19C")]
	[Token(Token = "0x6000180")]
	public override void RejectConnectionRequest(string requestingEndpointId) { }

	[Address(RVA = "0x10E6378", Offset = "0x10E6378", Length = "0x404")]
	[Token(Token = "0x600017B")]
	public override void SendConnectionRequest(string name, string remoteEndpointId, Byte[] payload, Action<ConnectionResponse> responseCallback, IMessageListener listener) { }

	[Address(RVA = "0x10E50B0", Offset = "0x10E50B0", Length = "0x4")]
	[Token(Token = "0x6000175")]
	public override void SendReliable(List<String> recipientEndpointIds, Byte[] payload) { }

	[Address(RVA = "0x10E5530", Offset = "0x10E5530", Length = "0x4")]
	[Token(Token = "0x6000176")]
	public override void SendUnreliable(List<String> recipientEndpointIds, Byte[] payload) { }

	[Address(RVA = "0x10E5534", Offset = "0x10E5534", Length = "0x7A0")]
	[Token(Token = "0x6000178")]
	public override void StartAdvertising(string name, List<String> appIdentifiers, Nullable<TimeSpan> advertisingDuration, Action<AdvertisingResult> resultCallback, Action<ConnectionRequest> connectionRequestCallback) { }

	[Address(RVA = "0x10E6CB8", Offset = "0x10E6CB8", Length = "0x6DC")]
	[Token(Token = "0x600017D")]
	public override void StartDiscovery(string serviceId, Nullable<TimeSpan> advertisingDuration, IDiscoveryListener listener) { }

	[Address(RVA = "0x10E62A8", Offset = "0x10E62A8", Length = "0xD0")]
	[Token(Token = "0x600017A")]
	public override void StopAdvertising() { }

	[Address(RVA = "0x10E7CA8", Offset = "0x10E7CA8", Length = "0xD0")]
	[Token(Token = "0x6000182")]
	public override void StopAllConnections() { }

	[Address(RVA = "0x10E797C", Offset = "0x10E797C", Length = "0xC8")]
	[Token(Token = "0x600017F")]
	public override void StopDiscovery(string serviceId) { }

	[Address(RVA = "0xEF8960", Offset = "0xEF8960", Length = "0x98")]
	[Token(Token = "0x6000187")]
	private static Action<T1, T2> ToOnGameThread(Action<T1, T2> toConvert) { }

	[Address(RVA = "0xEF88C8", Offset = "0xEF88C8", Length = "0x98")]
	[Token(Token = "0x6000186")]
	private static Action<T> ToOnGameThread(Action<T> toConvert) { }

}

