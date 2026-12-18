namespace UnityEngine.Rendering.UI;

[Token(Token = "0x20002B7")]
internal class DebugUIHandlerPersistentCanvas : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x20002B8")]
	private sealed class <>c__DisplayClass3_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000C6D")]
		public Value widget; //Field offset: 0x10

		[Address(RVA = "0x1993AF0", Offset = "0x1993AF0", Length = "0x8")]
		[Token(Token = "0x60012BE")]
		public <>c__DisplayClass3_0() { }

		[Address(RVA = "0x19941E0", Offset = "0x19941E0", Length = "0x20")]
		[Token(Token = "0x60012BF")]
		internal bool <Toggle>b__0(DebugUIHandlerValue x) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x20002B9")]
	private sealed class <>c__DisplayClass5_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000C6E")]
		public ValueTuple widget; //Field offset: 0x10

		[Address(RVA = "0x1993E68", Offset = "0x1993E68", Length = "0x8")]
		[Token(Token = "0x60012C0")]
		public <>c__DisplayClass5_0() { }

		[Address(RVA = "0x1994200", Offset = "0x1994200", Length = "0x10")]
		[Token(Token = "0x60012C1")]
		internal bool <Toggle>b__0(ValueTuple x) { }

	}

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000C69")]
	public RectTransform panel; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000C6A")]
	public RectTransform valuePrefab; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000C6B")]
	private List<DebugUIHandlerValue> m_Items; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000C6C")]
	private List<ValueTuple> m_ValueTupleWidgets; //Field offset: 0x38

	[Address(RVA = "0x199411C", Offset = "0x199411C", Length = "0xC4")]
	[Token(Token = "0x60012BD")]
	public DebugUIHandlerPersistentCanvas() { }

	[Address(RVA = "0x1993EC0", Offset = "0x1993EC0", Length = "0x25C")]
	[Token(Token = "0x60012BC")]
	internal void Clear() { }

	[Address(RVA = "0x1993E70", Offset = "0x1993E70", Length = "0x50")]
	[Token(Token = "0x60012BB")]
	internal bool IsEmpty() { }

	[Address(RVA = "0x1993860", Offset = "0x1993860", Length = "0x290")]
	[Token(Token = "0x60012B9")]
	internal void Toggle(Value widget, string displayName = null) { }

	[Address(RVA = "0x1993AF8", Offset = "0x1993AF8", Length = "0x370")]
	[Token(Token = "0x60012BA")]
	internal void Toggle(ValueTuple widget, Nullable<Int32> forceTupleIndex = null) { }

}

