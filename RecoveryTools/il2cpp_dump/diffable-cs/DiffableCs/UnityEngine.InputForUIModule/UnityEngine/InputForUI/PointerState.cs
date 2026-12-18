namespace UnityEngine.InputForUI;

[Token(Token = "0x200002C")]
internal struct PointerState
{
	[Token(Token = "0x40000DB")]
	private static readonly DiscreteTime kClickDelay; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40000D4")]
	private Button <LastPressedButton>k__BackingField; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x40000D5")]
	private ButtonsState _buttonsState; //Field offset: 0x4
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x40000D6")]
	private DiscreteTime <NextPressTime>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40000D7")]
	private int <ClickCount>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x40000D8")]
	private Vector2 <LastPosition>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x40000D9")]
	private int <LastDisplayIndex>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40000DA")]
	private bool <LastPositionValid>k__BackingField; //Field offset: 0x20

	[Token(Token = "0x17000043")]
	public ButtonsState ButtonsState
	{
		[Address(RVA = "0x1AA19EC", Offset = "0x1AA19EC", Length = "0x8")]
		[Token(Token = "0x60000D6")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000045")]
	public private int ClickCount
	{
		[Address(RVA = "0x1AA1A04", Offset = "0x1AA1A04", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x60000D9")]
		 get { } //Length: 8
		[Address(RVA = "0x1AA1A0C", Offset = "0x1AA1A0C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000DA")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000047")]
	public private int LastDisplayIndex
	{
		[Address(RVA = "0x1AA1A24", Offset = "0x1AA1A24", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x60000DD")]
		 get { } //Length: 8
		[Address(RVA = "0x1AA1A2C", Offset = "0x1AA1A2C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000DE")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000046")]
	public private Vector2 LastPosition
	{
		[Address(RVA = "0x1AA1A14", Offset = "0x1AA1A14", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x60000DB")]
		 get { } //Length: 8
		[Address(RVA = "0x1AA1A1C", Offset = "0x1AA1A1C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000DC")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000048")]
	public bool LastPositionValid
	{
		[Address(RVA = "0x1AA1A34", Offset = "0x1AA1A34", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x60000DF")]
		 get { } //Length: 8
		[Address(RVA = "0x1AA1A3C", Offset = "0x1AA1A3C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000E0")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000042")]
	public private Button LastPressedButton
	{
		[Address(RVA = "0x1AA19DC", Offset = "0x1AA19DC", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x60000D4")]
		 get { } //Length: 8
		[Address(RVA = "0x1AA19E4", Offset = "0x1AA19E4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000D5")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000044")]
	public private DiscreteTime NextPressTime
	{
		[Address(RVA = "0x1AA19F4", Offset = "0x1AA19F4", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x60000D7")]
		 get { } //Length: 8
		[Address(RVA = "0x1AA19FC", Offset = "0x1AA19FC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000D8")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x1AA1A44", Offset = "0x1AA1A44", Length = "0x12C")]
	[Token(Token = "0x60000E6")]
	private static PointerState() { }

	[Address(RVA = "0x1AA19EC", Offset = "0x1AA19EC", Length = "0x8")]
	[Token(Token = "0x60000D6")]
	public ButtonsState get_ButtonsState() { }

	[Address(RVA = "0x1AA1A04", Offset = "0x1AA1A04", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x60000D9")]
	public int get_ClickCount() { }

	[Address(RVA = "0x1AA1A24", Offset = "0x1AA1A24", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x60000DD")]
	public int get_LastDisplayIndex() { }

	[Address(RVA = "0x1AA1A14", Offset = "0x1AA1A14", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x60000DB")]
	public Vector2 get_LastPosition() { }

	[Address(RVA = "0x1AA1A34", Offset = "0x1AA1A34", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x60000DF")]
	public bool get_LastPositionValid() { }

	[Address(RVA = "0x1AA19DC", Offset = "0x1AA19DC", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x60000D4")]
	public Button get_LastPressedButton() { }

	[Address(RVA = "0x1AA19F4", Offset = "0x1AA19F4", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x60000D7")]
	public DiscreteTime get_NextPressTime() { }

	[Address(RVA = "0x1AA0CD4", Offset = "0x1AA0CD4", Length = "0xD8")]
	[Token(Token = "0x60000E3")]
	public void OnButtonChange(DiscreteTime currentTime, Button button, bool previousState, bool newState) { }

	[Address(RVA = "0x1AA09BC", Offset = "0x1AA09BC", Length = "0x14C")]
	[Token(Token = "0x60000E1")]
	public void OnButtonDown(DiscreteTime currentTime, Button button) { }

	[Address(RVA = "0x1AA0B08", Offset = "0x1AA0B08", Length = "0x8C")]
	[Token(Token = "0x60000E2")]
	public void OnButtonUp(DiscreteTime currentTime, Button button) { }

	[Address(RVA = "0x1AA0C28", Offset = "0x1AA0C28", Length = "0x7C")]
	[Token(Token = "0x60000E4")]
	public void OnMove(DiscreteTime currentTime, Vector2 position, int displayIndex) { }

	[Address(RVA = "0x1A9E98C", Offset = "0x1A9E98C", Length = "0xCC")]
	[Token(Token = "0x60000E5")]
	public void Reset() { }

	[Address(RVA = "0x1AA1A0C", Offset = "0x1AA1A0C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000DA")]
	private void set_ClickCount(int value) { }

	[Address(RVA = "0x1AA1A2C", Offset = "0x1AA1A2C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000DE")]
	private void set_LastDisplayIndex(int value) { }

	[Address(RVA = "0x1AA1A1C", Offset = "0x1AA1A1C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000DC")]
	private void set_LastPosition(Vector2 value) { }

	[Address(RVA = "0x1AA1A3C", Offset = "0x1AA1A3C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000E0")]
	public void set_LastPositionValid(bool value) { }

	[Address(RVA = "0x1AA19E4", Offset = "0x1AA19E4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000D5")]
	private void set_LastPressedButton(Button value) { }

	[Address(RVA = "0x1AA19FC", Offset = "0x1AA19FC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000D8")]
	private void set_NextPressTime(DiscreteTime value) { }

}

