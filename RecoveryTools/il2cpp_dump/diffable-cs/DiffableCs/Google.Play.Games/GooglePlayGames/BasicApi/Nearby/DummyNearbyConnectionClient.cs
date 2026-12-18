namespace GooglePlayGames.BasicApi.Nearby;

[Token(Token = "0x2000096")]
public class DummyNearbyConnectionClient : INearbyConnectionClient
{

	[Address(RVA = "0x10F39E4", Offset = "0x10F39E4", Length = "0x8")]
	[Token(Token = "0x60002F8")]
	public DummyNearbyConnectionClient() { }

	[Address(RVA = "0x10F369C", Offset = "0x10F369C", Length = "0x68")]
	[Token(Token = "0x60002EE")]
	public override void AcceptConnectionRequest(string remoteEndpointId, Byte[] payload, IMessageListener listener) { }

	[Address(RVA = "0x10F383C", Offset = "0x10F383C", Length = "0x68")]
	[Token(Token = "0x60002F2")]
	public override void DisconnectFromEndpoint(string remoteEndpointId) { }

	[Address(RVA = "0x10F3964", Offset = "0x10F3964", Length = "0x40")]
	[Token(Token = "0x60002F6")]
	public override string GetAppBundleId() { }

	[Address(RVA = "0x10F39A4", Offset = "0x10F39A4", Length = "0x40")]
	[Token(Token = "0x60002F7")]
	public override string GetServiceId() { }

	[Address(RVA = "0x10F3924", Offset = "0x10F3924", Length = "0x40")]
	[Token(Token = "0x60002F5")]
	public string LocalDeviceId() { }

	[Address(RVA = "0x10F390C", Offset = "0x10F390C", Length = "0x18")]
	[Token(Token = "0x60002F4")]
	public string LocalEndpointId() { }

	[Address(RVA = "0x10F3414", Offset = "0x10F3414", Length = "0x8")]
	[Token(Token = "0x60002E8")]
	public override int MaxReliableMessagePayloadLength() { }

	[Address(RVA = "0x10F340C", Offset = "0x10F340C", Length = "0x8")]
	[Token(Token = "0x60002E7")]
	public override int MaxUnreliableMessagePayloadLength() { }

	[Address(RVA = "0x10F37D4", Offset = "0x10F37D4", Length = "0x68")]
	[Token(Token = "0x60002F1")]
	public override void RejectConnectionRequest(string requestingEndpointId) { }

	[Address(RVA = "0x10F35B4", Offset = "0x10F35B4", Length = "0xE8")]
	[Token(Token = "0x60002ED")]
	public override void SendConnectionRequest(string name, string remoteEndpointId, Byte[] payload, Action<ConnectionResponse> responseCallback, IMessageListener listener) { }

	[Address(RVA = "0x10F341C", Offset = "0x10F341C", Length = "0x68")]
	[Token(Token = "0x60002E9")]
	public override void SendReliable(List<String> recipientEndpointIds, Byte[] payload) { }

	[Address(RVA = "0x10F3484", Offset = "0x10F3484", Length = "0x68")]
	[Token(Token = "0x60002EA")]
	public override void SendUnreliable(List<String> recipientEndpointIds, Byte[] payload) { }

	[Address(RVA = "0x10F34EC", Offset = "0x10F34EC", Length = "0x60")]
	[Token(Token = "0x60002EB")]
	public override void StartAdvertising(string name, List<String> appIdentifiers, Nullable<TimeSpan> advertisingDuration, Action<AdvertisingResult> resultCallback, Action<ConnectionRequest> connectionRequestCallback) { }

	[Address(RVA = "0x10F3704", Offset = "0x10F3704", Length = "0x68")]
	[Token(Token = "0x60002EF")]
	public override void StartDiscovery(string serviceId, Nullable<TimeSpan> advertisingTimeout, IDiscoveryListener listener) { }

	[Address(RVA = "0x10F354C", Offset = "0x10F354C", Length = "0x68")]
	[Token(Token = "0x60002EC")]
	public override void StopAdvertising() { }

	[Address(RVA = "0x10F38A4", Offset = "0x10F38A4", Length = "0x68")]
	[Token(Token = "0x60002F3")]
	public override void StopAllConnections() { }

	[Address(RVA = "0x10F376C", Offset = "0x10F376C", Length = "0x68")]
	[Token(Token = "0x60002F0")]
	public override void StopDiscovery(string serviceId) { }

}

