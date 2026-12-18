//Type is in global namespace

[Token(Token = "0x200014D")]
public class StateMachine
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400059F")]
	private State<T> <CurrentState>k__BackingField; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40005A0")]
	public T Owner; //Field offset: 0x0

	[Token(Token = "0x1700011E")]
	public private State<T> CurrentState
	{
		[Address(RVA = "0x105CD78", Offset = "0x105CD78", Length = "0x24")]
		[CompilerGenerated]
		[Token(Token = "0x6000653")]
		 get { } //Length: 36
		[Address(RVA = "0x105CD9C", Offset = "0x105CD9C", Length = "0x48")]
		[CompilerGenerated]
		[Token(Token = "0x6000654")]
		private set { } //Length: 72
	}

	[Address(RVA = "0x105CDE4", Offset = "0x105CDE4", Length = "0x110")]
	[Token(Token = "0x6000655")]
	public StateMachine`1(T owner) { }

	[Address(RVA = "0x105CEF4", Offset = "0x105CEF4", Length = "0x214")]
	[Token(Token = "0x6000656")]
	public void ChangeState(State<T> newState) { }

	[Address(RVA = "0x105CD78", Offset = "0x105CD78", Length = "0x24")]
	[CompilerGenerated]
	[Token(Token = "0x6000653")]
	public State<T> get_CurrentState() { }

	[Address(RVA = "0x105CD9C", Offset = "0x105CD9C", Length = "0x48")]
	[CompilerGenerated]
	[Token(Token = "0x6000654")]
	private void set_CurrentState(State<T> value) { }

	[Address(RVA = "0x105D108", Offset = "0x105D108", Length = "0x140")]
	[Token(Token = "0x6000657")]
	public void Update() { }

}

