//Type is in global namespace

[Token(Token = "0x200012E")]
public class FireworkExplode : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x200012F")]
	private sealed class <CreateExplodeSphere>d__5 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400054B")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400054C")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400054D")]
		public FireworkExplode <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400054E")]
		private float <elapsed>5__2; //Field offset: 0x28
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x400054F")]
		private float <speed>5__3; //Field offset: 0x2C
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000550")]
		private int <maxRadius>5__4; //Field offset: 0x30

		[Token(Token = "0x170000F2")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE41A04", Offset = "0xE41A04", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x60005C4")]
			private get { } //Length: 8
		}

		[Token(Token = "0x170000F3")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE41A44", Offset = "0xE41A44", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x60005C6")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE415E8", Offset = "0xE415E8", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x60005C1")]
		public <CreateExplodeSphere>d__5(int <>1__state) { }

		[Address(RVA = "0xE417D0", Offset = "0xE417D0", Length = "0x234")]
		[Token(Token = "0x60005C3")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE41A04", Offset = "0xE41A04", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x60005C4")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE41A44", Offset = "0xE41A44", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x60005C6")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE41A0C", Offset = "0xE41A0C", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x60005C5")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE417CC", Offset = "0xE417CC", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x60005C2")]
		private override void System.IDisposable.Dispose() { }

	}

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000547")]
	private SphereCollider _sphere; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000548")]
	private ParticleSystem _particleSystem; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000549")]
	private Color[] _colorList1; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400054A")]
	private Color[] _colorList2; //Field offset: 0x38

	[Address(RVA = "0xE416D4", Offset = "0xE416D4", Length = "0xF8")]
	[Token(Token = "0x60005C0")]
	public FireworkExplode() { }

	[Address(RVA = "0xE41588", Offset = "0xE41588", Length = "0x60")]
	[IteratorStateMachine(typeof(<CreateExplodeSphere>d__5))]
	[Token(Token = "0x60005BE")]
	private IEnumerator CreateExplodeSphere() { }

	[Address(RVA = "0xE41480", Offset = "0xE41480", Length = "0x108")]
	[Token(Token = "0x60005BD")]
	private void OnEnable() { }

	[Address(RVA = "0xE41610", Offset = "0xE41610", Length = "0xC4")]
	[Token(Token = "0x60005BF")]
	private void OnTriggerEnter(Collider other) { }

}

