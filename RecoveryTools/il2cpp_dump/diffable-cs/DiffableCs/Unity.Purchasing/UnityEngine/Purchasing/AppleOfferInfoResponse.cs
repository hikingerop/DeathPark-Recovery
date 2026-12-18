namespace UnityEngine.Purchasing;

[Token(Token = "0x20000E5")]
internal struct AppleOfferInfoResponse
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40001F1")]
	public string paymentMode; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x40001F2")]
	public Nullable<Decimal> price; //Field offset: 0x8
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40001F3")]
	public string displayPrice; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40001F4")]
	public string periodUnit; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40001F5")]
	public Nullable<Int64> periodValue; //Field offset: 0x30
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40001F6")]
	public Nullable<Int64> periodCount; //Field offset: 0x40
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40001F7")]
	public string type; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40001F8")]
	public string id; //Field offset: 0x58

}

