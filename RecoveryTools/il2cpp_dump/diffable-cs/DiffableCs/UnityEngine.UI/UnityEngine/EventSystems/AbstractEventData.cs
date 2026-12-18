namespace UnityEngine.EventSystems;

[Token(Token = "0x2000097")]
public abstract class AbstractEventData
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40002AD")]
	protected bool m_Used; //Field offset: 0x10

	[Token(Token = "0x1700018E")]
	public override bool used
	{
		[Address(RVA = "0x1D02DE4", Offset = "0x1D02DE4", Length = "0x8")]
		[Token(Token = "0x60005F4")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1D02DEC", Offset = "0x1D02DEC", Length = "0x8")]
	[Token(Token = "0x60005F5")]
	protected AbstractEventData() { }

	[Address(RVA = "0x1D02DE4", Offset = "0x1D02DE4", Length = "0x8")]
	[Token(Token = "0x60005F4")]
	public override bool get_used() { }

	[Address(RVA = "0x1D02DD0", Offset = "0x1D02DD0", Length = "0x8")]
	[Token(Token = "0x60005F2")]
	public override void Reset() { }

	[Address(RVA = "0x1D02DD8", Offset = "0x1D02DD8", Length = "0xC")]
	[Token(Token = "0x60005F3")]
	public override void Use() { }

}

