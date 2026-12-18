namespace UnityEngine.Purchasing;

[Token(Token = "0x20000BB")]
public class Price : ISerializationCallbackReceiver
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400012B")]
	public decimal value; //Field offset: 0x10
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	[Token(Token = "0x400012C")]
	private Int32[] data; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	[Token(Token = "0x400012D")]
	private double num; //Field offset: 0x28

	[Address(RVA = "0x1893F58", Offset = "0x1893F58", Length = "0x8")]
	[Token(Token = "0x6000265")]
	public Price() { }

	[Address(RVA = "0x1893EEC", Offset = "0x1893EEC", Length = "0x6C")]
	[Token(Token = "0x6000264")]
	public override void OnAfterDeserialize() { }

	[Address(RVA = "0x1893E70", Offset = "0x1893E70", Length = "0x7C")]
	[Token(Token = "0x6000263")]
	public override void OnBeforeSerialize() { }

}

