namespace EuphoriaGames.DeathPark.RuStore;

[Token(Token = "0x2000327")]
public class RuStorePromise : Promise
{

	[Address(RVA = "0xEB7764", Offset = "0xEB7764", Length = "0x8")]
	[Token(Token = "0x6001111")]
	public RuStorePromise() { }

	[Address(RVA = "0xEB7684", Offset = "0xEB7684", Length = "0x70")]
	[Token(Token = "0x600110F")]
	public void Reject(RuStoreError error) { }

	[Address(RVA = "0xEB76F4", Offset = "0xEB76F4", Length = "0x70")]
	[Token(Token = "0x6001110")]
	public bool TryReject(RuStoreError error) { }

}

