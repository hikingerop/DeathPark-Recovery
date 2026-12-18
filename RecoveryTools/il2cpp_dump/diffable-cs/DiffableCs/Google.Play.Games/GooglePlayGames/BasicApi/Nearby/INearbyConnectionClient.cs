namespace GooglePlayGames.BasicApi.Nearby;

[Token(Token = "0x2000098")]
public interface INearbyConnectionClient
{

	[Token(Token = "0x6000304")]
	public void AcceptConnectionRequest(string remoteEndpointId, Byte[] payload, IMessageListener listener) { }

	[Token(Token = "0x6000308")]
	public void DisconnectFromEndpoint(string remoteEndpointId) { }

	[Token(Token = "0x600030A")]
	public string GetAppBundleId() { }

	[Token(Token = "0x600030B")]
	public string GetServiceId() { }

	[Token(Token = "0x60002FE")]
	public int MaxReliableMessagePayloadLength() { }

	[Token(Token = "0x60002FD")]
	public int MaxUnreliableMessagePayloadLength() { }

	[Token(Token = "0x6000307")]
	public void RejectConnectionRequest(string requestingEndpointId) { }

	[Token(Token = "0x6000303")]
	public void SendConnectionRequest(string name, string remoteEndpointId, Byte[] payload, Action<ConnectionResponse> responseCallback, IMessageListener listener) { }

	[Token(Token = "0x60002FF")]
	public void SendReliable(List<String> recipientEndpointIds, Byte[] payload) { }

	[Token(Token = "0x6000300")]
	public void SendUnreliable(List<String> recipientEndpointIds, Byte[] payload) { }

	[Token(Token = "0x6000301")]
	public void StartAdvertising(string name, List<String> appIdentifiers, Nullable<TimeSpan> advertisingDuration, Action<AdvertisingResult> resultCallback, Action<ConnectionRequest> connectionRequestCallback) { }

	[Token(Token = "0x6000305")]
	public void StartDiscovery(string serviceId, Nullable<TimeSpan> advertisingTimeout, IDiscoveryListener listener) { }

	[Token(Token = "0x6000302")]
	public void StopAdvertising() { }

	[Token(Token = "0x6000309")]
	public void StopAllConnections() { }

	[Token(Token = "0x6000306")]
	public void StopDiscovery(string serviceId) { }

}

