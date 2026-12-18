namespace EuphoriaGames.DeathPark.RuStore;

[Token(Token = "0x2000328")]
public class RuStorePromise : Promise<T>
{

	[Address(RVA = "0x10481D0", Offset = "0x10481D0", Length = "0x10")]
	[Token(Token = "0x6001114")]
	public RuStorePromise`1() { }

	[Address(RVA = "0x10480C8", Offset = "0x10480C8", Length = "0x84")]
	[Token(Token = "0x6001112")]
	public void Reject(RuStoreError error) { }

	[Address(RVA = "0x104814C", Offset = "0x104814C", Length = "0x84")]
	[Token(Token = "0x6001113")]
	public bool TryReject(RuStoreError error) { }

}

