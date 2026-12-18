namespace UnityEngine.UIElements;

[Token(Token = "0x20001E7")]
public class InputEvent : EventBase<InputEvent>
{
	[CompilerGenerated]
	[Token(Token = "0x20001E8")]
	private sealed class <>c
	{
		[Token(Token = "0x4000873")]
		public static readonly <>c <>9; //Field offset: 0x0

		[Address(RVA = "0x1C89850", Offset = "0x1C89850", Length = "0x5C")]
		[Token(Token = "0x6000DD1")]
		private static <>c() { }

		[Address(RVA = "0x1C898AC", Offset = "0x1C898AC", Length = "0x8")]
		[Token(Token = "0x6000DD2")]
		public <>c() { }

		[Address(RVA = "0x1C898B4", Offset = "0x1C898B4", Length = "0x50")]
		[Token(Token = "0x6000DD3")]
		internal InputEvent <.cctor>b__0_0() { }

	}

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000871")]
	private string <previousData>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000872")]
	private string <newData>k__BackingField; //Field offset: 0x70

	[Token(Token = "0x1700026C")]
	protected string newData
	{
		[Address(RVA = "0x1C896E0", Offset = "0x1C896E0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000DCC")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700026B")]
	protected string previousData
	{
		[Address(RVA = "0x1C896D8", Offset = "0x1C896D8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000DCB")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1C895EC", Offset = "0x1C895EC", Length = "0xEC")]
	[Token(Token = "0x6000DCA")]
	private static InputEvent() { }

	[Address(RVA = "0x1C897D4", Offset = "0x1C897D4", Length = "0x7C")]
	[Token(Token = "0x6000DD0")]
	public InputEvent() { }

	[Address(RVA = "0x1C89750", Offset = "0x1C89750", Length = "0x84")]
	[Token(Token = "0x6000DCF")]
	public static InputEvent GetPooled(string previousData, string newData) { }

	[Address(RVA = "0x1C896E8", Offset = "0x1C896E8", Length = "0x58")]
	[Token(Token = "0x6000DCD")]
	protected virtual void Init() { }

	[Address(RVA = "0x1C89740", Offset = "0x1C89740", Length = "0x10")]
	[Token(Token = "0x6000DCE")]
	private void LocalInit() { }

	[Address(RVA = "0x1C896E0", Offset = "0x1C896E0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000DCC")]
	protected void set_newData(string value) { }

	[Address(RVA = "0x1C896D8", Offset = "0x1C896D8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000DCB")]
	protected void set_previousData(string value) { }

}

