namespace LipingShare.LCLib.Asn1Processor;

[Token(Token = "0x2000007")]
internal class RelativeOid : Oid
{

	[Address(RVA = "0x189F310", Offset = "0x189F310", Length = "0x8")]
	[Token(Token = "0x6000050")]
	public RelativeOid() { }

	[Address(RVA = "0x18A1424", Offset = "0x18A1424", Length = "0x224")]
	[Token(Token = "0x6000051")]
	public virtual string Decode(Stream bt) { }

}

