namespace Vibration;

[Token(Token = "0x20002A2")]
public class VibrationManager
{
	[CompilerGenerated]
	[Token(Token = "0x20002A3")]
	private sealed class <HapticVibrationDelayed>d__5 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000ADF")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000AE0")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000AE1")]
		public HapticVibration args; //Field offset: 0x20

		[Token(Token = "0x170002B6")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE9A808", Offset = "0xE9A808", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000E81")]
			private get { } //Length: 8
		}

		[Token(Token = "0x170002B7")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE9A848", Offset = "0xE9A848", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000E83")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE9A684", Offset = "0xE9A684", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x6000E7E")]
		public <HapticVibrationDelayed>d__5(int <>1__state) { }

		[Address(RVA = "0xE9A714", Offset = "0xE9A714", Length = "0xF4")]
		[Token(Token = "0x6000E80")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE9A808", Offset = "0xE9A808", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000E81")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE9A848", Offset = "0xE9A848", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000E83")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE9A810", Offset = "0xE9A810", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x6000E82")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE9A710", Offset = "0xE9A710", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x6000E7F")]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x4000ADE")]
	private static readonly VibrationManager <Default>k__BackingField; //Field offset: 0x0

	[Token(Token = "0x170002B5")]
	public static VibrationManager Default
	{
		[Address(RVA = "0xE9A3C8", Offset = "0xE9A3C8", Length = "0x58")]
		[CompilerGenerated]
		[Token(Token = "0x6000E78")]
		 get { } //Length: 88
	}

	[Address(RVA = "0xE9A6B4", Offset = "0xE9A6B4", Length = "0x5C")]
	[Token(Token = "0x6000E7D")]
	private static VibrationManager() { }

	[Address(RVA = "0xE9A6AC", Offset = "0xE9A6AC", Length = "0x8")]
	[Token(Token = "0x6000E7C")]
	public VibrationManager() { }

	[Address(RVA = "0xE9A3C8", Offset = "0xE9A3C8", Length = "0x58")]
	[CompilerGenerated]
	[Token(Token = "0x6000E78")]
	public static VibrationManager get_Default() { }

	[Address(RVA = "0xE9A560", Offset = "0xE9A560", Length = "0xC4")]
	[Token(Token = "0x6000E7A")]
	private void HapticVibration(HapticVibration args) { }

	[Address(RVA = "0xE9A624", Offset = "0xE9A624", Length = "0x60")]
	[IteratorStateMachine(typeof(<HapticVibrationDelayed>d__5))]
	[Token(Token = "0x6000E7B")]
	private IEnumerator HapticVibrationDelayed(HapticVibration args) { }

	[Address(RVA = "0xE9A420", Offset = "0xE9A420", Length = "0x140")]
	[Token(Token = "0x6000E79")]
	public void Initialize() { }

}

