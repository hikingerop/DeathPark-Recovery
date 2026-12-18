namespace MoreMountains.NiceVibrations;

[Token(Token = "0x2000026")]
public class MMSwitch : MMTouchButton
{
	[Token(Token = "0x2000027")]
	internal enum SwitchStates
	{
		Off = 0,
		On = 1,
	}

	[FieldOffset(Offset = "0x140")]
	[Header("Switch")]
	[Token(Token = "0x4000120")]
	public Image SwitchKnob; //Field offset: 0x140
	[CompilerGenerated]
	[FieldOffset(Offset = "0x148")]
	[Token(Token = "0x4000121")]
	private SwitchStates <CurrentSwitchState>k__BackingField; //Field offset: 0x148
	[FieldOffset(Offset = "0x14C")]
	[Header("Knob")]
	[Token(Token = "0x4000122")]
	public SwitchStates InitialState; //Field offset: 0x14C
	[FieldOffset(Offset = "0x150")]
	[Token(Token = "0x4000123")]
	public Transform OffPosition; //Field offset: 0x150
	[FieldOffset(Offset = "0x158")]
	[Token(Token = "0x4000124")]
	public Transform OnPosition; //Field offset: 0x158
	[FieldOffset(Offset = "0x160")]
	[Token(Token = "0x4000125")]
	public AnimationCurve KnobMovementCurve; //Field offset: 0x160
	[FieldOffset(Offset = "0x168")]
	[Token(Token = "0x4000126")]
	public float KnobMovementDuration; //Field offset: 0x168
	[FieldOffset(Offset = "0x170")]
	[Header("Binding")]
	[Token(Token = "0x4000127")]
	public UnityEvent SwitchOn; //Field offset: 0x170
	[FieldOffset(Offset = "0x178")]
	[Token(Token = "0x4000128")]
	public UnityEvent SwitchOff; //Field offset: 0x178
	[FieldOffset(Offset = "0x180")]
	[Token(Token = "0x4000129")]
	protected float _knobMovementStartedAt; //Field offset: 0x180

	[Token(Token = "0x17000010")]
	public SwitchStates CurrentSwitchState
	{
		[Address(RVA = "0x1120B34", Offset = "0x1120B34", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000BB")]
		 get { } //Length: 8
		[Address(RVA = "0x1120B3C", Offset = "0x1120B3C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000BC")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1121560", Offset = "0x1121560", Length = "0x44")]
	[Token(Token = "0x60000C1")]
	public MMSwitch() { }

	[Address(RVA = "0x1120B34", Offset = "0x1120B34", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000BB")]
	public SwitchStates get_CurrentSwitchState() { }

	[Address(RVA = "0x1120B44", Offset = "0x1120B44", Length = "0x2C")]
	[Token(Token = "0x60000BD")]
	protected virtual void Initialization() { }

	[Address(RVA = "0x1120D64", Offset = "0x1120D64", Length = "0x13C")]
	[Token(Token = "0x60000BE")]
	public override void InitializeState() { }

	[Address(RVA = "0x1120B3C", Offset = "0x1120B3C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000BC")]
	public void set_CurrentSwitchState(SwitchStates value) { }

	[Address(RVA = "0x1121440", Offset = "0x1121440", Length = "0x120")]
	[Token(Token = "0x60000C0")]
	public override void SwitchState() { }

	[Address(RVA = "0x1120EA0", Offset = "0x1120EA0", Length = "0x190")]
	[Token(Token = "0x60000BF")]
	protected virtual void Update() { }

}

