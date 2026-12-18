namespace UnityEngine.InputForUI;

[Token(Token = "0x2000010")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
internal struct KeyEvent : IEventProperties
{
	[Token(Token = "0x2000012")]
	internal struct ButtonsState
	{
		[CompilerGenerated]
		[Token(Token = "0x2000014")]
		[UnsafeValueType]
		internal struct <buttons>e__FixedBuffer
		{
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000064")]
			public byte FixedElementField; //Field offset: 0x0

		}

		[CompilerGenerated]
		[Token(Token = "0x2000013")]
		private sealed class <GetAllPressed>d__8 : IEnumerable<KeyCode>, IEnumerable, IEnumerator<KeyCode>, IEnumerator, IDisposable
		{
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x400005E")]
			private int <>1__state; //Field offset: 0x10
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x400005F")]
			private KeyCode <>2__current; //Field offset: 0x14
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000060")]
			private int <>l__initialThreadId; //Field offset: 0x18
			[FieldOffset(Offset = "0x1C")]
			[Token(Token = "0x4000061")]
			public ButtonsState <>4__this; //Field offset: 0x1C
			[FieldOffset(Offset = "0x44")]
			[Token(Token = "0x4000062")]
			public ButtonsState <>3__<>4__this; //Field offset: 0x44
			[FieldOffset(Offset = "0x6C")]
			[Token(Token = "0x4000063")]
			private uint <index>5__1; //Field offset: 0x6C

			[Token(Token = "0x17000020")]
			private override KeyCode System.Collections.Generic.IEnumerator<UnityEngine.KeyCode>.Current
			{
				[Address(RVA = "0x1A9ABF8", Offset = "0x1A9ABF8", Length = "0x8")]
				[DebuggerHidden]
				[Token(Token = "0x6000049")]
				private get { } //Length: 8
			}

			[Token(Token = "0x17000021")]
			private override object System.Collections.IEnumerator.Current
			{
				[Address(RVA = "0x1A9AC38", Offset = "0x1A9AC38", Length = "0x5C")]
				[DebuggerHidden]
				[Token(Token = "0x600004B")]
				private get { } //Length: 92
			}

			[Address(RVA = "0x1A9A934", Offset = "0x1A9A934", Length = "0x34")]
			[DebuggerHidden]
			[Token(Token = "0x6000046")]
			public <GetAllPressed>d__8(int <>1__state) { }

			[Address(RVA = "0x1A9AB84", Offset = "0x1A9AB84", Length = "0x74")]
			[Token(Token = "0x6000048")]
			private override bool MoveNext() { }

			[Address(RVA = "0x1A9AC94", Offset = "0x1A9AC94", Length = "0xAC")]
			[DebuggerHidden]
			[Token(Token = "0x600004C")]
			private override IEnumerator<KeyCode> System.Collections.Generic.IEnumerable<UnityEngine.KeyCode>.GetEnumerator() { }

			[Address(RVA = "0x1A9ABF8", Offset = "0x1A9ABF8", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000049")]
			private override KeyCode System.Collections.Generic.IEnumerator<UnityEngine.KeyCode>.get_Current() { }

			[Address(RVA = "0x1A9AD40", Offset = "0x1A9AD40", Length = "0x4")]
			[DebuggerHidden]
			[Token(Token = "0x600004D")]
			private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

			[Address(RVA = "0x1A9AC38", Offset = "0x1A9AC38", Length = "0x5C")]
			[DebuggerHidden]
			[Token(Token = "0x600004B")]
			private override object System.Collections.IEnumerator.get_Current() { }

			[Address(RVA = "0x1A9AC00", Offset = "0x1A9AC00", Length = "0x38")]
			[DebuggerHidden]
			[Token(Token = "0x600004A")]
			private override void System.Collections.IEnumerator.Reset() { }

			[Address(RVA = "0x1A9AB80", Offset = "0x1A9AB80", Length = "0x4")]
			[DebuggerHidden]
			[Token(Token = "0x6000047")]
			private override void System.IDisposable.Dispose() { }

		}

		[FieldOffset(Offset = "0x0")]
		[FixedBuffer(typeof(byte), 40)]
		[Token(Token = "0x400005D")]
		private <buttons>e__FixedBuffer buttons; //Field offset: 0x0

		[Address(RVA = "0x1A9A860", Offset = "0x1A9A860", Length = "0x24")]
		[Token(Token = "0x6000040")]
		private void ClearUnchecked(uint index) { }

		[Address(RVA = "0x1A9A8B0", Offset = "0x1A9A8B0", Length = "0x84")]
		[IteratorStateMachine(typeof(<GetAllPressed>d__8))]
		[Token(Token = "0x6000042")]
		public IEnumerable<KeyCode> GetAllPressed() { }

		[Address(RVA = "0x1A9A820", Offset = "0x1A9A820", Length = "0x1C")]
		[Token(Token = "0x600003E")]
		private bool GetUnchecked(uint index) { }

		[Address(RVA = "0x1A9A884", Offset = "0x1A9A884", Length = "0x2C")]
		[Token(Token = "0x6000041")]
		public bool IsPressed(KeyCode keyCode) { }

		[Address(RVA = "0x1A9A9A0", Offset = "0x1A9A9A0", Length = "0x16C")]
		[Token(Token = "0x6000044")]
		public void Reset() { }

		[Address(RVA = "0x1A9A968", Offset = "0x1A9A968", Length = "0x38")]
		[Token(Token = "0x6000043")]
		public void SetPressed(KeyCode keyCode, bool pressed) { }

		[Address(RVA = "0x1A9A83C", Offset = "0x1A9A83C", Length = "0x24")]
		[Token(Token = "0x600003F")]
		private void SetUnchecked(uint index) { }

		[Address(RVA = "0x1A9A814", Offset = "0x1A9A814", Length = "0xC")]
		[Token(Token = "0x600003D")]
		internal static bool ShouldBeProcessed(KeyCode keyCode) { }

		[Address(RVA = "0x1A9AB0C", Offset = "0x1A9AB0C", Length = "0x74")]
		[Token(Token = "0x6000045")]
		public virtual string ToString() { }

	}

	[Token(Token = "0x2000011")]
	internal enum Type
	{
		KeyPressed = 1,
		KeyRepeated = 2,
		KeyReleased = 3,
		State = 4,
	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000051")]
	public Type type; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x4000052")]
	public KeyCode keyCode; //Field offset: 0x4
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000053")]
	public ButtonsState buttonsState; //Field offset: 0x8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000054")]
	private DiscreteTime <timestamp>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000055")]
	private EventSource <eventSource>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x4000056")]
	private uint <playerId>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000057")]
	private EventModifiers <eventModifiers>k__BackingField; //Field offset: 0x40

	[Token(Token = "0x1700001F")]
	public override EventModifiers eventModifiers
	{
		[Address(RVA = "0x1A9A66C", Offset = "0x1A9A66C", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x600003A")]
		 get { } //Length: 8
		[Address(RVA = "0x1A9A674", Offset = "0x1A9A674", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600003B")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700001D")]
	public override EventSource eventSource
	{
		[Address(RVA = "0x1A9A654", Offset = "0x1A9A654", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x6000037")]
		 get { } //Length: 8
		[Address(RVA = "0x1A9A65C", Offset = "0x1A9A65C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000038")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700001E")]
	public uint playerId
	{
		[Address(RVA = "0x1A9A664", Offset = "0x1A9A664", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000039")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700001C")]
	public DiscreteTime timestamp
	{
		[Address(RVA = "0x1A9A64C", Offset = "0x1A9A64C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000036")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1A9A66C", Offset = "0x1A9A66C", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x600003A")]
	public override EventModifiers get_eventModifiers() { }

	[Address(RVA = "0x1A9A654", Offset = "0x1A9A654", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x6000037")]
	public override EventSource get_eventSource() { }

	[Address(RVA = "0x1A9A674", Offset = "0x1A9A674", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600003B")]
	public void set_eventModifiers(EventModifiers value) { }

	[Address(RVA = "0x1A9A65C", Offset = "0x1A9A65C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000038")]
	public void set_eventSource(EventSource value) { }

	[Address(RVA = "0x1A9A664", Offset = "0x1A9A664", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000039")]
	public void set_playerId(uint value) { }

	[Address(RVA = "0x1A9A64C", Offset = "0x1A9A64C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000036")]
	public void set_timestamp(DiscreteTime value) { }

	[Address(RVA = "0x1A9A67C", Offset = "0x1A9A67C", Length = "0x198")]
	[Token(Token = "0x600003C")]
	public virtual string ToString() { }

}

