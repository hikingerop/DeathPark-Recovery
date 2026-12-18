//Type is in global namespace

[Token(Token = "0x200001D")]
public class DoorKnock : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x200001E")]
	private sealed class <KnockSession>d__15 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400008E")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400008F")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000090")]
		public DoorKnock <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000091")]
		public float pauseKnock; //Field offset: 0x28
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000092")]
		public int knockCount; //Field offset: 0x2C
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000093")]
		public float pauseSession; //Field offset: 0x30
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000094")]
		private int <count>5__2; //Field offset: 0x34

		[Token(Token = "0x17000016")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE11AF8", Offset = "0xE11AF8", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000084")]
			private get { } //Length: 8
		}

		[Token(Token = "0x17000017")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE11B38", Offset = "0xE11B38", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000086")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE11888", Offset = "0xE11888", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x6000081")]
		public <KnockSession>d__15(int <>1__state) { }

		[Address(RVA = "0xE118BC", Offset = "0xE118BC", Length = "0x23C")]
		[Token(Token = "0x6000083")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE11AF8", Offset = "0xE11AF8", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000084")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE11B38", Offset = "0xE11B38", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000086")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE11B00", Offset = "0xE11B00", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x6000085")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE118B8", Offset = "0xE118B8", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x6000082")]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200001F")]
	private sealed class <SettingsKnocksSession>d__14 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000095")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000096")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000097")]
		public DoorKnock <>4__this; //Field offset: 0x20

		[Token(Token = "0x17000018")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE11C20", Offset = "0xE11C20", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x600008A")]
			private get { } //Length: 8
		}

		[Token(Token = "0x17000019")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE11C60", Offset = "0xE11C60", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x600008C")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE117D8", Offset = "0xE117D8", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x6000087")]
		public <SettingsKnocksSession>d__14(int <>1__state) { }

		[Address(RVA = "0xE11B44", Offset = "0xE11B44", Length = "0xDC")]
		[Token(Token = "0x6000089")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE11C20", Offset = "0xE11C20", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x600008A")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE11C60", Offset = "0xE11C60", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x600008C")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE11C28", Offset = "0xE11C28", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x600008B")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE11B40", Offset = "0xE11B40", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x6000088")]
		private override void System.IDisposable.Dispose() { }

	}

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000081")]
	private AudioSource _audio; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000082")]
	public AudioClip[] knocks; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000083")]
	public float minPauseKnock; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x4000084")]
	public float maxPauseKnock; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000085")]
	public float minPauseSession; //Field offset: 0x38
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x4000086")]
	public float maxPauseSession; //Field offset: 0x3C
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000087")]
	public int minKnockCount; //Field offset: 0x40
	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x4000088")]
	public int maxKnockCount; //Field offset: 0x44
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000089")]
	public int knockCount; //Field offset: 0x48
	[FieldOffset(Offset = "0x4C")]
	[Token(Token = "0x400008A")]
	private int knockNumberPrevious; //Field offset: 0x4C
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x400008B")]
	private int knockNumber; //Field offset: 0x50
	[FieldOffset(Offset = "0x54")]
	[Token(Token = "0x400008C")]
	private float pauseKnock; //Field offset: 0x54
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x400008D")]
	private float pauseSession; //Field offset: 0x58

	[Address(RVA = "0xE118B0", Offset = "0xE118B0", Length = "0x8")]
	[Token(Token = "0x6000080")]
	public DoorKnock() { }

	[Address(RVA = "0xE11800", Offset = "0xE11800", Length = "0x88")]
	[IteratorStateMachine(typeof(<KnockSession>d__15))]
	[Token(Token = "0x600007F")]
	private IEnumerator KnockSession(int knockCount, float pauseSession, float pauseKnock) { }

	[Address(RVA = "0xE11778", Offset = "0xE11778", Length = "0x60")]
	[IteratorStateMachine(typeof(<SettingsKnocksSession>d__14))]
	[Token(Token = "0x600007E")]
	private IEnumerator SettingsKnocksSession() { }

	[Address(RVA = "0xE11688", Offset = "0xE11688", Length = "0xF0")]
	[Token(Token = "0x600007D")]
	private void Start() { }

}

