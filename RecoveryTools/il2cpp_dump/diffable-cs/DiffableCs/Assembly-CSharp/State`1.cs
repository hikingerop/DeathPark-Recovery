//Type is in global namespace

[Token(Token = "0x200014C")]
public abstract class State
{

	[Address(RVA = "0x105D248", Offset = "0x105D248", Length = "0x8")]
	[Token(Token = "0x6000652")]
	protected State`1() { }

	[Token(Token = "0x600064F")]
	public abstract void EnterState(T owner) { }

	[Token(Token = "0x6000651")]
	public abstract void ExitState(T owner) { }

	[Token(Token = "0x6000650")]
	public abstract void UpdateState(T owner) { }

}

