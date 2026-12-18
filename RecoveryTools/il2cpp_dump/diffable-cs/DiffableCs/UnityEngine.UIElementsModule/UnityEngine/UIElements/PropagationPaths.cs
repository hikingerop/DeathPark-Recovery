namespace UnityEngine.UIElements;

[Token(Token = "0x200023A")]
internal class PropagationPaths : IDisposable
{
	[CompilerGenerated]
	[Token(Token = "0x200023B")]
	private sealed class <>c
	{
		[Token(Token = "0x40008EA")]
		public static readonly <>c <>9; //Field offset: 0x0

		[Address(RVA = "0x1C92D24", Offset = "0x1C92D24", Length = "0x5C")]
		[Token(Token = "0x6000FB0")]
		private static <>c() { }

		[Address(RVA = "0x1C92D80", Offset = "0x1C92D80", Length = "0x8")]
		[Token(Token = "0x6000FB1")]
		public <>c() { }

		[Address(RVA = "0x1C92D88", Offset = "0x1C92D88", Length = "0x50")]
		[Token(Token = "0x6000FB2")]
		internal PropagationPaths <.cctor>b__8_0() { }

	}

	[Token(Token = "0x40008E7")]
	private static readonly ObjectPool<PropagationPaths> s_Pool; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40008E8")]
	public readonly List<VisualElement> trickleDownPath; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40008E9")]
	public readonly List<VisualElement> bubbleUpPath; //Field offset: 0x18

	[Address(RVA = "0x1C92C14", Offset = "0x1C92C14", Length = "0x110")]
	[Token(Token = "0x6000FAF")]
	private static PropagationPaths() { }

	[Address(RVA = "0x1C9286C", Offset = "0x1C9286C", Length = "0xA0")]
	[Token(Token = "0x6000FAC")]
	public PropagationPaths() { }

	[Address(RVA = "0x1C9290C", Offset = "0x1C9290C", Length = "0x1CC")]
	[NotNull]
	[Token(Token = "0x6000FAD")]
	public static PropagationPaths Build(VisualElement elem, EventBase evt, int eventCategories) { }

	[Address(RVA = "0x1C92AD8", Offset = "0x1C92AD8", Length = "0x13C")]
	[Token(Token = "0x6000FAE")]
	public override void Dispose() { }

}

