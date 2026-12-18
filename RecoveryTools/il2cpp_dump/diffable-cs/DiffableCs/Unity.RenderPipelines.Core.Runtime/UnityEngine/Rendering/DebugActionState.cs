namespace UnityEngine.Rendering;

[Token(Token = "0x2000090")]
internal class DebugActionState
{
	[Token(Token = "0x2000091")]
	private enum DebugActionKeyType
	{
		Button = 0,
		Axis = 1,
		Key = 2,
	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40001E5")]
	private DebugActionKeyType m_Type; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40001E6")]
	private String[] m_PressedButtons; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40001E7")]
	private string m_PressedAxis; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40001E8")]
	private KeyCode[] m_PressedKeys; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40001E9")]
	private Boolean[] m_TriggerPressedUp; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40001EA")]
	private float m_Timer; //Field offset: 0x38
	[CompilerGenerated]
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x40001EB")]
	private bool <runningAction>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40001EC")]
	private float <actionState>k__BackingField; //Field offset: 0x40

	[Token(Token = "0x1700005E")]
	internal float actionState
	{
		[Address(RVA = "0x18F2B10", Offset = "0x18F2B10", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60005CC")]
		internal get { } //Length: 8
		[Address(RVA = "0x18F2B18", Offset = "0x18F2B18", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60005CD")]
		private set { } //Length: 8
	}

	[Token(Token = "0x1700005D")]
	internal bool runningAction
	{
		[Address(RVA = "0x18F2B00", Offset = "0x18F2B00", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60005CA")]
		internal get { } //Length: 8
		[Address(RVA = "0x18F2B08", Offset = "0x18F2B08", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60005CB")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x18EEE6C", Offset = "0x18EEE6C", Length = "0x50")]
	[Token(Token = "0x60005D4")]
	public DebugActionState() { }

	[Address(RVA = "0x18F2B10", Offset = "0x18F2B10", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60005CC")]
	internal float get_actionState() { }

	[Address(RVA = "0x18F2B00", Offset = "0x18F2B00", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60005CA")]
	internal bool get_runningAction() { }

	[Address(RVA = "0x18F2BD0", Offset = "0x18F2BD0", Length = "0x10")]
	[Token(Token = "0x60005D2")]
	private void Reset() { }

	[Address(RVA = "0x18F2B18", Offset = "0x18F2B18", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60005CD")]
	private void set_actionState(float value) { }

	[Address(RVA = "0x18F2B08", Offset = "0x18F2B08", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60005CB")]
	private void set_runningAction(bool value) { }

	[Address(RVA = "0x18F2B20", Offset = "0x18F2B20", Length = "0xB0")]
	[Token(Token = "0x60005CE")]
	private void Trigger(int triggerCount, float state) { }

	[Address(RVA = "0x18EF370", Offset = "0x18EF370", Length = "0x18")]
	[Token(Token = "0x60005D0")]
	public void TriggerWithAxis(string axis, float state) { }

	[Address(RVA = "0x18EF2F8", Offset = "0x18EF2F8", Length = "0x78")]
	[Token(Token = "0x60005CF")]
	public void TriggerWithButton(String[] buttons, float state) { }

	[Address(RVA = "0x18EF388", Offset = "0x18EF388", Length = "0x7C")]
	[Token(Token = "0x60005D1")]
	public void TriggerWithKey(KeyCode[] keys, float state) { }

	[Address(RVA = "0x18EF468", Offset = "0x18EF468", Length = "0x1F8")]
	[Token(Token = "0x60005D3")]
	public void Update(DebugActionDesc desc) { }

}

