namespace MoreMountains.NiceVibrations;

[Token(Token = "0x2000012")]
public class RegularPresetsDemoManager : DemoManager
{
	[CompilerGenerated]
	[Token(Token = "0x2000013")]
	private sealed class <ChangeImageCoroutine>d__17 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400007C")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400007D")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400007E")]
		public RegularPresetsDemoManager <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400007F")]
		public Sprite newSprite; //Field offset: 0x28

		[Token(Token = "0x17000008")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0x111A40C", Offset = "0x111A40C", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000063")]
			private get { } //Length: 8
		}

		[Token(Token = "0x17000009")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0x111A44C", Offset = "0x111A44C", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000065")]
			private get { } //Length: 8
		}

		[Address(RVA = "0x1119E58", Offset = "0x1119E58", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x6000060")]
		public <ChangeImageCoroutine>d__17(int <>1__state) { }

		[Address(RVA = "0x111A2E8", Offset = "0x111A2E8", Length = "0x124")]
		[Token(Token = "0x6000062")]
		private override bool MoveNext() { }

		[Address(RVA = "0x111A40C", Offset = "0x111A40C", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000063")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0x111A44C", Offset = "0x111A44C", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000065")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0x111A414", Offset = "0x111A414", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x6000064")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0x111A2E4", Offset = "0x111A2E4", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x6000061")]
		private override void System.IDisposable.Dispose() { }

	}

	[FieldOffset(Offset = "0x38")]
	[Header("Image")]
	[Token(Token = "0x400006D")]
	public Image IconImage; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400006E")]
	public Animator IconImageAnimator; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Header("Sprites")]
	[Token(Token = "0x400006F")]
	public Sprite IdleSprite; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000070")]
	public Sprite SelectionSprite; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000071")]
	public Sprite SuccessSprite; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000072")]
	public Sprite WarningSprite; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000073")]
	public Sprite FailureSprite; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000074")]
	public Sprite RigidSprite; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000075")]
	public Sprite SoftSprite; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000076")]
	public Sprite LightSprite; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x4000077")]
	public Sprite MediumSprite; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x4000078")]
	public Sprite HeavySprite; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x4000079")]
	protected WaitForSeconds _turnDelay; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x400007A")]
	protected WaitForSeconds _shakeDelay; //Field offset: 0xA0
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x400007B")]
	protected int _idleAnimationParameter; //Field offset: 0xA8

	[Address(RVA = "0x111A2DC", Offset = "0x111A2DC", Length = "0x8")]
	[Token(Token = "0x600005F")]
	public RegularPresetsDemoManager() { }

	[Address(RVA = "0x1119CE8", Offset = "0x1119CE8", Length = "0xDC")]
	[Token(Token = "0x6000053")]
	protected override void Awake() { }

	[Address(RVA = "0x1119DC4", Offset = "0x1119DC4", Length = "0x28")]
	[Token(Token = "0x6000054")]
	protected override void ChangeImage(Sprite newSprite) { }

	[Address(RVA = "0x1119DEC", Offset = "0x1119DEC", Length = "0x6C")]
	[IteratorStateMachine(typeof(<ChangeImageCoroutine>d__17))]
	[Token(Token = "0x6000055")]
	protected override IEnumerator ChangeImageCoroutine(Sprite newSprite) { }

	[Address(RVA = "0x1119FF4", Offset = "0x1119FF4", Length = "0x7C")]
	[Token(Token = "0x6000059")]
	public override void FailureButton() { }

	[Address(RVA = "0x111A260", Offset = "0x111A260", Length = "0x7C")]
	[Token(Token = "0x600005E")]
	public override void HeavyButton() { }

	[Address(RVA = "0x111A168", Offset = "0x111A168", Length = "0x7C")]
	[Token(Token = "0x600005C")]
	public override void LightButton() { }

	[Address(RVA = "0x111A1E4", Offset = "0x111A1E4", Length = "0x7C")]
	[Token(Token = "0x600005D")]
	public override void MediumButton() { }

	[Address(RVA = "0x111A070", Offset = "0x111A070", Length = "0x7C")]
	[Token(Token = "0x600005A")]
	public override void RigidButton() { }

	[Address(RVA = "0x1119E80", Offset = "0x1119E80", Length = "0x7C")]
	[Token(Token = "0x6000056")]
	public override void SelectionButton() { }

	[Address(RVA = "0x111A0EC", Offset = "0x111A0EC", Length = "0x7C")]
	[Token(Token = "0x600005B")]
	public override void SoftButton() { }

	[Address(RVA = "0x1119EFC", Offset = "0x1119EFC", Length = "0x7C")]
	[Token(Token = "0x6000057")]
	public override void SuccessButton() { }

	[Address(RVA = "0x1119F78", Offset = "0x1119F78", Length = "0x7C")]
	[Token(Token = "0x6000058")]
	public override void WarningButton() { }

}

