namespace UnityEngine.Rendering;

[Token(Token = "0x20000C2")]
internal class DebugUpdater : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x20000C3")]
	private sealed class <DoAfterInputModuleUpdated>d__9 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400026A")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400026B")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400026C")]
		public Action action; //Field offset: 0x20

		[Token(Token = "0x1700009A")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0x18F8A38", Offset = "0x18F8A38", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x60006B8")]
			private get { } //Length: 8
		}

		[Token(Token = "0x1700009B")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0x18F8A78", Offset = "0x18F8A78", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x60006BA")]
			private get { } //Length: 8
		}

		[Address(RVA = "0x18F861C", Offset = "0x18F861C", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x60006B5")]
		public <DoAfterInputModuleUpdated>d__9(int <>1__state) { }

		[Address(RVA = "0x18F8954", Offset = "0x18F8954", Length = "0xE4")]
		[Token(Token = "0x60006B7")]
		private override bool MoveNext() { }

		[Address(RVA = "0x18F8A38", Offset = "0x18F8A38", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x60006B8")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0x18F8A78", Offset = "0x18F8A78", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x60006BA")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0x18F8A40", Offset = "0x18F8A40", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x60006B9")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0x18F8950", Offset = "0x18F8950", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x60006B6")]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x20000C4")]
	private sealed class <RefreshRuntimeUINextFrame>d__14 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400026D")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400026E")]
		private object <>2__current; //Field offset: 0x18

		[Token(Token = "0x1700009C")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0x18F8B14", Offset = "0x18F8B14", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x60006BE")]
			private get { } //Length: 8
		}

		[Token(Token = "0x1700009D")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0x18F8B54", Offset = "0x18F8B54", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x60006C0")]
			private get { } //Length: 8
		}

		[Address(RVA = "0x18F8920", Offset = "0x18F8920", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x60006BB")]
		public <RefreshRuntimeUINextFrame>d__14(int <>1__state) { }

		[Address(RVA = "0x18F8A84", Offset = "0x18F8A84", Length = "0x90")]
		[Token(Token = "0x60006BD")]
		private override bool MoveNext() { }

		[Address(RVA = "0x18F8B14", Offset = "0x18F8B14", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x60006BE")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0x18F8B54", Offset = "0x18F8B54", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x60006C0")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0x18F8B1C", Offset = "0x18F8B1C", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x60006BF")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0x18F8A80", Offset = "0x18F8A80", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x60006BC")]
		private override void System.IDisposable.Dispose() { }

	}

	[Token(Token = "0x4000267")]
	private static DebugUpdater s_Instance; //Field offset: 0x0
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000268")]
	private ScreenOrientation m_Orientation; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000269")]
	private bool m_RuntimeUiWasVisibleLastFrame; //Field offset: 0x24

	[Address(RVA = "0x18F8948", Offset = "0x18F8948", Length = "0x8")]
	[Token(Token = "0x60006B4")]
	public DebugUpdater() { }

	[Address(RVA = "0x18F8644", Offset = "0x18F8644", Length = "0x12C")]
	[Token(Token = "0x60006AF")]
	private void CheckInputModuleExists() { }

	[Address(RVA = "0x18F8538", Offset = "0x18F8538", Length = "0x84")]
	[Token(Token = "0x60006B0")]
	private void CreateDebugEventSystem() { }

	[Address(RVA = "0x18F8440", Offset = "0x18F8440", Length = "0xF8")]
	[Token(Token = "0x60006B1")]
	private void DestroyDebugEventSystem() { }

	[Address(RVA = "0x18F8148", Offset = "0x18F8148", Length = "0x124")]
	[Token(Token = "0x60006AB")]
	private static void DisableRuntime() { }

	[Address(RVA = "0x18F85BC", Offset = "0x18F85BC", Length = "0x60")]
	[IteratorStateMachine(typeof(<DoAfterInputModuleUpdated>d__9))]
	[Token(Token = "0x60006AE")]
	private IEnumerator DoAfterInputModuleUpdated(Action action) { }

	[Address(RVA = "0x18F7FE0", Offset = "0x18F7FE0", Length = "0x168")]
	[Token(Token = "0x60006AA")]
	private static void EnableRuntime() { }

	[Address(RVA = "0x18F826C", Offset = "0x18F826C", Length = "0x1D4")]
	[Token(Token = "0x60006AD")]
	private void EnsureExactlyOneEventSystem() { }

	[Address(RVA = "0x18F2738", Offset = "0x18F2738", Length = "0xC8")]
	[Token(Token = "0x60006AC")]
	internal static void HandleInternalEventSystemComponents(bool uiEnabled) { }

	[Address(RVA = "0x18F88C8", Offset = "0x18F88C8", Length = "0x58")]
	[IteratorStateMachine(typeof(<RefreshRuntimeUINextFrame>d__14))]
	[Token(Token = "0x60006B3")]
	private static IEnumerator RefreshRuntimeUINextFrame() { }

	[Address(RVA = "0x18F7FDC", Offset = "0x18F7FDC", Length = "0x4")]
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::AfterSceneLoad (0))]
	[Token(Token = "0x60006A8")]
	private static void RuntimeInit() { }

	[Address(RVA = "0x18F2498", Offset = "0x18F2498", Length = "0xC")]
	[Token(Token = "0x60006A9")]
	internal static void SetEnabled(bool enabled) { }

	[Address(RVA = "0x18F8770", Offset = "0x18F8770", Length = "0x158")]
	[Token(Token = "0x60006B2")]
	private void Update() { }

}

