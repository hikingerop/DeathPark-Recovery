namespace EuphoriaGames.DeathPark.Utils;

[Token(Token = "0x20002FE")]
public class EnumErrorPromise : Promise<TResult>
{

	[Address(RVA = "0xFD40A0", Offset = "0xFD40A0", Length = "0x10")]
	[Token(Token = "0x6001065")]
	public EnumErrorPromise`2() { }

	[Address(RVA = "0xFD3E88", Offset = "0xFD3E88", Length = "0x10C")]
	[Token(Token = "0x6001063")]
	public override void Reject(TError error) { }

	[Address(RVA = "0xFD3F94", Offset = "0xFD3F94", Length = "0x10C")]
	[Token(Token = "0x6001064")]
	public override bool TryReject(TError error) { }

}

