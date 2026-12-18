//Type is in global namespace

[Token(Token = "0x2000057")]
public class FreezeEnemyState : State<Enemy>
{
	[CompilerGenerated]
	[Token(Token = "0x2000058")]
	private sealed class <OffAnimator>d__10 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40001C9")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40001CA")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40001CB")]
		public Enemy enemy; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40001CC")]
		private float <speed>5__2; //Field offset: 0x28
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x40001CD")]
		private float <counter>5__3; //Field offset: 0x2C

		[Token(Token = "0x17000039")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE1D6CC", Offset = "0xE1D6CC", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x600018F")]
			private get { } //Length: 8
		}

		[Token(Token = "0x1700003A")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE1D70C", Offset = "0xE1D70C", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000191")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE1D490", Offset = "0xE1D490", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x600018C")]
		public <OffAnimator>d__10(int <>1__state) { }

		[Address(RVA = "0xE1D4E4", Offset = "0xE1D4E4", Length = "0x1E8")]
		[Token(Token = "0x600018E")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE1D6CC", Offset = "0xE1D6CC", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x600018F")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE1D70C", Offset = "0xE1D70C", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000191")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE1D6D4", Offset = "0xE1D6D4", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x6000190")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE1D4E0", Offset = "0xE1D4E0", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x600018D")]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000059")]
	private sealed class <OnAnimator>d__11 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40001CE")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40001CF")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40001D0")]
		public Enemy enemy; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40001D1")]
		public FreezeEnemyState <>4__this; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40001D2")]
		private float <speed>5__2; //Field offset: 0x30
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x40001D3")]
		private float <counter>5__3; //Field offset: 0x34

		[Token(Token = "0x1700003B")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE1D9F8", Offset = "0xE1D9F8", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000195")]
			private get { } //Length: 8
		}

		[Token(Token = "0x1700003C")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE1DA38", Offset = "0xE1DA38", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000197")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE1D4B8", Offset = "0xE1D4B8", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x6000192")]
		public <OnAnimator>d__11(int <>1__state) { }

		[Address(RVA = "0xE1D718", Offset = "0xE1D718", Length = "0x2E0")]
		[Token(Token = "0x6000194")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE1D9F8", Offset = "0xE1D9F8", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000195")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE1DA38", Offset = "0xE1DA38", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000197")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE1DA00", Offset = "0xE1DA00", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x6000196")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE1D714", Offset = "0xE1D714", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x6000193")]
		private override void System.IDisposable.Dispose() { }

	}

	[Token(Token = "0x40001C8")]
	private static FreezeEnemyState _instanse; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40001C5")]
	private float _startFreeze; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x40001C6")]
	private bool _freezeIsOver; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40001C7")]
	private Material _generalMaterial; //Field offset: 0x18

	[Token(Token = "0x17000038")]
	public static FreezeEnemyState Instanse
	{
		[Address(RVA = "0xE1D0DC", Offset = "0xE1D0DC", Length = "0x64")]
		[Token(Token = "0x6000186")]
		 get { } //Length: 100
	}

	[Address(RVA = "0xE1D060", Offset = "0xE1D060", Length = "0x7C")]
	[Token(Token = "0x6000185")]
	private FreezeEnemyState() { }

	[Address(RVA = "0xE1D140", Offset = "0xE1D140", Length = "0x15C")]
	[Token(Token = "0x6000187")]
	public virtual void EnterState(Enemy enemy) { }

	[Address(RVA = "0xE1D3DC", Offset = "0xE1D3DC", Length = "0xB4")]
	[Token(Token = "0x6000189")]
	public virtual void ExitState(Enemy enemy) { }

	[Address(RVA = "0xE1D0DC", Offset = "0xE1D0DC", Length = "0x64")]
	[Token(Token = "0x6000186")]
	public static FreezeEnemyState get_Instanse() { }

	[Address(RVA = "0xE1D29C", Offset = "0xE1D29C", Length = "0x60")]
	[IteratorStateMachine(typeof(<OffAnimator>d__10))]
	[Token(Token = "0x600018A")]
	private IEnumerator OffAnimator(Enemy enemy) { }

	[Address(RVA = "0xE1D370", Offset = "0xE1D370", Length = "0x6C")]
	[IteratorStateMachine(typeof(<OnAnimator>d__11))]
	[Token(Token = "0x600018B")]
	private IEnumerator OnAnimator(Enemy enemy) { }

	[Address(RVA = "0xE1D2FC", Offset = "0xE1D2FC", Length = "0x74")]
	[Token(Token = "0x6000188")]
	public virtual void UpdateState(Enemy enemy) { }

}

