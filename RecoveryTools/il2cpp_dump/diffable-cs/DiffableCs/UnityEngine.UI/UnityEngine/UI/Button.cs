namespace UnityEngine.UI;

[AddComponentMenu("UI/Button", 30)]
[Token(Token = "0x2000005")]
public class Button : Selectable, IPointerClickHandler, IEventSystemHandler, ISubmitHandler
{
	[CompilerGenerated]
	[Token(Token = "0x2000007")]
	private sealed class <OnFinishSubmit>d__9 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000011")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000012")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000013")]
		public Button <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000014")]
		private float <fadeTime>5__2; //Field offset: 0x28
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000015")]
		private float <elapsedTime>5__3; //Field offset: 0x2C

		[Token(Token = "0x17000007")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0x1B0B7FC", Offset = "0x1B0B7FC", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000019")]
			private get { } //Length: 8
		}

		[Token(Token = "0x17000008")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0x1B0B83C", Offset = "0x1B0B83C", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x600001B")]
			private get { } //Length: 8
		}

		[Address(RVA = "0x1B0B6DC", Offset = "0x1B0B6DC", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x6000016")]
		public <OnFinishSubmit>d__9(int <>1__state) { }

		[Address(RVA = "0x1B0B708", Offset = "0x1B0B708", Length = "0xF4")]
		[Token(Token = "0x6000018")]
		private override bool MoveNext() { }

		[Address(RVA = "0x1B0B7FC", Offset = "0x1B0B7FC", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000019")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0x1B0B83C", Offset = "0x1B0B83C", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x600001B")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0x1B0B804", Offset = "0x1B0B804", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x600001A")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0x1B0B704", Offset = "0x1B0B704", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x6000017")]
		private override void System.IDisposable.Dispose() { }

	}

	[Token(Token = "0x2000006")]
	internal class ButtonClickedEvent : UnityEvent
	{

		[Address(RVA = "0x1B0B538", Offset = "0x1B0B538", Length = "0x8")]
		[Token(Token = "0x6000015")]
		public ButtonClickedEvent() { }

	}

	[FieldOffset(Offset = "0x100")]
	[FormerlySerializedAs("onClick")]
	[SerializeField]
	[Token(Token = "0x4000010")]
	private ButtonClickedEvent m_OnClick; //Field offset: 0x100

	[Token(Token = "0x17000006")]
	public ButtonClickedEvent onClick
	{
		[Address(RVA = "0x1B0B540", Offset = "0x1B0B540", Length = "0x8")]
		[Token(Token = "0x600000F")]
		 get { } //Length: 8
		[Address(RVA = "0x1B0B548", Offset = "0x1B0B548", Length = "0x8")]
		[Token(Token = "0x6000010")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1B0B4AC", Offset = "0x1B0B4AC", Length = "0x8C")]
	[Token(Token = "0x600000E")]
	protected Button() { }

	[Address(RVA = "0x1B0B540", Offset = "0x1B0B540", Length = "0x8")]
	[Token(Token = "0x600000F")]
	public ButtonClickedEvent get_onClick() { }

	[Address(RVA = "0x1B0B67C", Offset = "0x1B0B67C", Length = "0x60")]
	[IteratorStateMachine(typeof(<OnFinishSubmit>d__9))]
	[Token(Token = "0x6000014")]
	private IEnumerator OnFinishSubmit() { }

	[Address(RVA = "0x1B0B5E8", Offset = "0x1B0B5E8", Length = "0x1C")]
	[Token(Token = "0x6000012")]
	public override void OnPointerClick(PointerEventData eventData) { }

	[Address(RVA = "0x1B0B604", Offset = "0x1B0B604", Length = "0x78")]
	[Token(Token = "0x6000013")]
	public override void OnSubmit(BaseEventData eventData) { }

	[Address(RVA = "0x1B0B550", Offset = "0x1B0B550", Length = "0x98")]
	[Token(Token = "0x6000011")]
	private void Press() { }

	[Address(RVA = "0x1B0B548", Offset = "0x1B0B548", Length = "0x8")]
	[Token(Token = "0x6000010")]
	public void set_onClick(ButtonClickedEvent value) { }

}

