namespace UnityEngine;

[Token(Token = "0x200016F")]
public abstract class CustomYieldInstruction : IEnumerator
{

	[Token(Token = "0x170001B2")]
	public override object Current
	{
		[Address(RVA = "0x1A2FAAC", Offset = "0x1A2FAAC", Length = "0x8")]
		[Token(Token = "0x6000A1B")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170001B1")]
	public abstract bool keepWaiting
	{
		[Token(Token = "0x6000A1A")]
		 get { } //Length: 0
	}

	[Address(RVA = "0x1A2FAC4", Offset = "0x1A2FAC4", Length = "0x8")]
	[Token(Token = "0x6000A1E")]
	protected CustomYieldInstruction() { }

	[Address(RVA = "0x1A2FAAC", Offset = "0x1A2FAAC", Length = "0x8")]
	[Token(Token = "0x6000A1B")]
	public override object get_Current() { }

	[Token(Token = "0x6000A1A")]
	public abstract bool get_keepWaiting() { }

	[Address(RVA = "0x1A2FAB4", Offset = "0x1A2FAB4", Length = "0xC")]
	[Token(Token = "0x6000A1C")]
	public override bool MoveNext() { }

	[Address(RVA = "0x1A2FAC0", Offset = "0x1A2FAC0", Length = "0x4")]
	[Token(Token = "0x6000A1D")]
	public override void Reset() { }

}

