//Type is in global namespace

[Token(Token = "0x20000B0")]
public abstract class DoorBase : State<Door>
{
	[CompilerGenerated]
	[Token(Token = "0x20000B1")]
	private sealed class <CloseDoorOcclusion>d__4 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000304")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000305")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000306")]
		public Door door; //Field offset: 0x20

		[Token(Token = "0x17000081")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE2CD54", Offset = "0xE2CD54", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000347")]
			private get { } //Length: 8
		}

		[Token(Token = "0x17000082")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE2CD94", Offset = "0xE2CD94", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000349")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE2CB98", Offset = "0xE2CB98", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x6000344")]
		public <CloseDoorOcclusion>d__4(int <>1__state) { }

		[Address(RVA = "0xE2CC14", Offset = "0xE2CC14", Length = "0x140")]
		[Token(Token = "0x6000346")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE2CD54", Offset = "0xE2CD54", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000347")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE2CD94", Offset = "0xE2CD94", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000349")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE2CD5C", Offset = "0xE2CD5C", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x6000348")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE2CC10", Offset = "0xE2CC10", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x6000345")]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x20000B2")]
	private sealed class <Rotate>d__3 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000307")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000308")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000309")]
		public Door door; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400030A")]
		public DoorBase <>4__this; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x400030B")]
		private Quaternion <from>5__2; //Field offset: 0x30
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x400030C")]
		private Quaternion <to>5__3; //Field offset: 0x40
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x400030D")]
		private float <counter>5__4; //Field offset: 0x50

		[Token(Token = "0x17000083")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE2CFF8", Offset = "0xE2CFF8", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x600034D")]
			private get { } //Length: 8
		}

		[Token(Token = "0x17000084")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE2D038", Offset = "0xE2D038", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x600034F")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE2CB10", Offset = "0xE2CB10", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x600034A")]
		public <Rotate>d__3(int <>1__state) { }

		[Address(RVA = "0xE2CDA0", Offset = "0xE2CDA0", Length = "0x258")]
		[Token(Token = "0x600034C")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE2CFF8", Offset = "0xE2CFF8", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x600034D")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE2D038", Offset = "0xE2D038", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x600034F")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE2D000", Offset = "0xE2D000", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x600034E")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE2CD9C", Offset = "0xE2CD9C", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x600034B")]
		private override void System.IDisposable.Dispose() { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000303")]
	private float _duration; //Field offset: 0x10

	[Token(Token = "0x17000080")]
	public abstract bool IsOpen
	{
		[Token(Token = "0x6000340")]
		 get { } //Length: 0
	}

	[Address(RVA = "0xE2CBC0", Offset = "0xE2CBC0", Length = "0x50")]
	[Token(Token = "0x6000343")]
	protected DoorBase() { }

	[Address(RVA = "0xE2CB38", Offset = "0xE2CB38", Length = "0x60")]
	[IteratorStateMachine(typeof(<CloseDoorOcclusion>d__4))]
	[Token(Token = "0x6000342")]
	protected IEnumerator CloseDoorOcclusion(Door door) { }

	[Token(Token = "0x6000340")]
	public abstract bool get_IsOpen() { }

	[Address(RVA = "0xE2CAA4", Offset = "0xE2CAA4", Length = "0x6C")]
	[IteratorStateMachine(typeof(<Rotate>d__3))]
	[Token(Token = "0x6000341")]
	protected IEnumerator Rotate(Door door) { }

}

