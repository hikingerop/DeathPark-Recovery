//Type is in global namespace

[Token(Token = "0x2000220")]
public class LightsGlitch : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x2000221")]
	private sealed class <LightsBecomeNormal>d__15 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40008E3")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40008E4")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40008E5")]
		public LightsGlitch <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40008E6")]
		private float <t>5__2; //Field offset: 0x28

		[Token(Token = "0x170001CB")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE82D90", Offset = "0xE82D90", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000B7E")]
			private get { } //Length: 8
		}

		[Token(Token = "0x170001CC")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE82DD0", Offset = "0xE82DD0", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000B80")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE82BA8", Offset = "0xE82BA8", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x6000B7B")]
		public <LightsBecomeNormal>d__15(int <>1__state) { }

		[Address(RVA = "0xE82C04", Offset = "0xE82C04", Length = "0x18C")]
		[Token(Token = "0x6000B7D")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE82D90", Offset = "0xE82D90", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000B7E")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE82DD0", Offset = "0xE82DD0", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000B80")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE82D98", Offset = "0xE82D98", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x6000B7F")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE82C00", Offset = "0xE82C00", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x6000B7C")]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000222")]
	private sealed class <LightsIsGlitching>d__14 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40008E7")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40008E8")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40008E9")]
		public LightsGlitch <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40008EA")]
		private float <step>5__2; //Field offset: 0x28
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x40008EB")]
		private float <t>5__3; //Field offset: 0x2C

		[Token(Token = "0x170001CD")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE83120", Offset = "0xE83120", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000B84")]
			private get { } //Length: 8
		}

		[Token(Token = "0x170001CE")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE83160", Offset = "0xE83160", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000B86")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE82B20", Offset = "0xE82B20", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x6000B81")]
		public <LightsIsGlitching>d__14(int <>1__state) { }

		[Address(RVA = "0xE82DDC", Offset = "0xE82DDC", Length = "0x344")]
		[Token(Token = "0x6000B83")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE83120", Offset = "0xE83120", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000B84")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE83160", Offset = "0xE83160", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000B86")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE83128", Offset = "0xE83128", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x6000B85")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE82DD8", Offset = "0xE82DD8", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x6000B82")]
		private override void System.IDisposable.Dispose() { }

	}

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40008D7")]
	public float minPause; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x40008D8")]
	public float maxPause; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Range(0, 30)]
	[Token(Token = "0x40008D9")]
	public float minGlitchTime; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Range(0, 30)]
	[Token(Token = "0x40008DA")]
	public float maxGlitchTime; //Field offset: 0x2C
	[FieldOffset(Offset = "0x30")]
	[Range(0, 1)]
	[Token(Token = "0x40008DB")]
	public float minLight; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[Range(0, 1)]
	[Token(Token = "0x40008DC")]
	public float maxLight; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40008DD")]
	public float speed; //Field offset: 0x38
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x40008DE")]
	private Color color; //Field offset: 0x3C
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40008DF")]
	private Material material; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40008E0")]
	private GameObject lightsOff; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40008E1")]
	private bool isActive; //Field offset: 0x60
	[FieldOffset(Offset = "0x61")]
	[Token(Token = "0x40008E2")]
	private bool canUse; //Field offset: 0x61

	[Address(RVA = "0xE82BD0", Offset = "0xE82BD0", Length = "0x30")]
	[Token(Token = "0x6000B7A")]
	public LightsGlitch() { }

	[Address(RVA = "0xE82B48", Offset = "0xE82B48", Length = "0x60")]
	[IteratorStateMachine(typeof(<LightsBecomeNormal>d__15))]
	[Token(Token = "0x6000B79")]
	private IEnumerator LightsBecomeNormal() { }

	[Address(RVA = "0xE82A54", Offset = "0xE82A54", Length = "0x60")]
	[IteratorStateMachine(typeof(<LightsIsGlitching>d__14))]
	[Token(Token = "0x6000B78")]
	private IEnumerator LightsIsGlitching() { }

	[Address(RVA = "0xE829BC", Offset = "0xE829BC", Length = "0x98")]
	[Token(Token = "0x6000B76")]
	private void OnTriggerEnter(Collider collider) { }

	[Address(RVA = "0xE82AB4", Offset = "0xE82AB4", Length = "0x6C")]
	[Token(Token = "0x6000B77")]
	private void OnTriggerExit(Collider collider) { }

}

