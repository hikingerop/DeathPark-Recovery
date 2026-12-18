namespace MoreMountains.NiceVibrations;

[Token(Token = "0x2000005")]
public class PresetDemoManager : DemoManager
{
	[CompilerGenerated]
	[Token(Token = "0x2000006")]
	private sealed class <BackToIdle>d__10 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000011")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000012")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000013")]
		public PresetDemoManager <>4__this; //Field offset: 0x20

		[Token(Token = "0x17000001")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0x11174F0", Offset = "0x11174F0", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000012")]
			private get { } //Length: 8
		}

		[Token(Token = "0x17000002")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0x1117530", Offset = "0x1117530", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000014")]
			private get { } //Length: 8
		}

		[Address(RVA = "0x11171A8", Offset = "0x11171A8", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x600000F")]
		public <BackToIdle>d__10(int <>1__state) { }

		[Address(RVA = "0x1117400", Offset = "0x1117400", Length = "0xF0")]
		[Token(Token = "0x6000011")]
		private override bool MoveNext() { }

		[Address(RVA = "0x11174F0", Offset = "0x11174F0", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000012")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0x1117530", Offset = "0x1117530", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000014")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0x11174F8", Offset = "0x11174F8", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x6000013")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0x11173FC", Offset = "0x11173FC", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x6000010")]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000007")]
	private sealed class <ChangeIcon>d__7 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000014")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000015")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000016")]
		public PresetDemoManager <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000017")]
		public Sprite newSprite; //Field offset: 0x28

		[Token(Token = "0x17000003")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0x11175CC", Offset = "0x11175CC", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000018")]
			private get { } //Length: 8
		}

		[Token(Token = "0x17000004")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0x111760C", Offset = "0x111760C", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x600001A")]
			private get { } //Length: 8
		}

		[Address(RVA = "0x11170D0", Offset = "0x11170D0", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x6000015")]
		public <ChangeIcon>d__7(int <>1__state) { }

		[Address(RVA = "0x111753C", Offset = "0x111753C", Length = "0x90")]
		[Token(Token = "0x6000017")]
		private override bool MoveNext() { }

		[Address(RVA = "0x11175CC", Offset = "0x11175CC", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000018")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0x111760C", Offset = "0x111760C", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x600001A")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0x11175D4", Offset = "0x11175D4", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x6000019")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0x1117538", Offset = "0x1117538", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x6000016")]
		private override void System.IDisposable.Dispose() { }

	}

	[FieldOffset(Offset = "0x38")]
	[Header("Image")]
	[Token(Token = "0x400000C")]
	public Image IconImage; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400000D")]
	public Animator IconImageAnimator; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400000E")]
	public List<PresetDemoItem> DemoItems; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x400000F")]
	protected WaitForSeconds _ahapTurnDelay; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000010")]
	protected int _idleAnimationParameter; //Field offset: 0x58

	[Address(RVA = "0x11173EC", Offset = "0x11173EC", Length = "0x8")]
	[Token(Token = "0x600000E")]
	public PresetDemoManager() { }

	[Address(RVA = "0x1116B8C", Offset = "0x1116B8C", Length = "0xA8")]
	[Token(Token = "0x6000004")]
	protected override void Awake() { }

	[Address(RVA = "0x1117148", Offset = "0x1117148", Length = "0x60")]
	[IteratorStateMachine(typeof(<BackToIdle>d__10))]
	[Token(Token = "0x6000009")]
	protected override IEnumerator BackToIdle() { }

	[Address(RVA = "0x1117064", Offset = "0x1117064", Length = "0x6C")]
	[IteratorStateMachine(typeof(<ChangeIcon>d__7))]
	[Token(Token = "0x6000006")]
	protected override IEnumerator ChangeIcon(Sprite newSprite) { }

	[Address(RVA = "0x11172CC", Offset = "0x11172CC", Length = "0x120")]
	[Token(Token = "0x600000D")]
	protected override void OnDisable() { }

	[Address(RVA = "0x11171D8", Offset = "0x11171D8", Length = "0xF4")]
	[Token(Token = "0x600000C")]
	protected override void OnEnable() { }

	[Address(RVA = "0x11171D0", Offset = "0x11171D0", Length = "0x4")]
	[Token(Token = "0x600000A")]
	protected override void OnHapticsError() { }

	[Address(RVA = "0x11171D4", Offset = "0x11171D4", Length = "0x4")]
	[Token(Token = "0x600000B")]
	protected override void OnHapticsReset() { }

	[Address(RVA = "0x1117120", Offset = "0x1117120", Length = "0x28")]
	[Token(Token = "0x6000008")]
	protected override void OnHapticsStopped() { }

	[Address(RVA = "0x1116C34", Offset = "0x1116C34", Length = "0x430")]
	[Token(Token = "0x6000005")]
	public override void PlayAHAP(int index) { }

	[Address(RVA = "0x11170F8", Offset = "0x11170F8", Length = "0x28")]
	[Token(Token = "0x6000007")]
	public override void Test() { }

}

