namespace GooglePlayGames.BasicApi.Nearby;

[Token(Token = "0x200009A")]
public interface IDiscoveryListener
{

	[Token(Token = "0x600030E")]
	public void OnEndpointFound(EndpointDetails discoveredEndpoint) { }

	[Token(Token = "0x600030F")]
	public void OnEndpointLost(string lostEndpointId) { }

}

