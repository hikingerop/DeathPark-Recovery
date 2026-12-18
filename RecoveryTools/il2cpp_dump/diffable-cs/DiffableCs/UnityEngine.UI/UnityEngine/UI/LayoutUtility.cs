namespace UnityEngine.UI;

[Token(Token = "0x2000052")]
public static class LayoutUtility
{
	[CompilerGenerated]
	[Token(Token = "0x2000053")]
	private sealed class <>c
	{
		[Token(Token = "0x400018E")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x400018F")]
		public static Func<ILayoutElement, Single> <>9__3_0; //Field offset: 0x8
		[Token(Token = "0x4000190")]
		public static Func<ILayoutElement, Single> <>9__4_0; //Field offset: 0x10
		[Token(Token = "0x4000191")]
		public static Func<ILayoutElement, Single> <>9__4_1; //Field offset: 0x18
		[Token(Token = "0x4000192")]
		public static Func<ILayoutElement, Single> <>9__5_0; //Field offset: 0x20
		[Token(Token = "0x4000193")]
		public static Func<ILayoutElement, Single> <>9__6_0; //Field offset: 0x28
		[Token(Token = "0x4000194")]
		public static Func<ILayoutElement, Single> <>9__7_0; //Field offset: 0x30
		[Token(Token = "0x4000195")]
		public static Func<ILayoutElement, Single> <>9__7_1; //Field offset: 0x38
		[Token(Token = "0x4000196")]
		public static Func<ILayoutElement, Single> <>9__8_0; //Field offset: 0x40

		[Address(RVA = "0x1CEA3F0", Offset = "0x1CEA3F0", Length = "0x5C")]
		[Token(Token = "0x600032A")]
		private static <>c() { }

		[Address(RVA = "0x1CEA44C", Offset = "0x1CEA44C", Length = "0x8")]
		[Token(Token = "0x600032B")]
		public <>c() { }

		[Address(RVA = "0x1CEA8B4", Offset = "0x1CEA8B4", Length = "0xA0")]
		[Token(Token = "0x6000333")]
		internal float <GetFlexibleHeight>b__8_0(ILayoutElement e) { }

		[Address(RVA = "0x1CEA634", Offset = "0x1CEA634", Length = "0xA0")]
		[Token(Token = "0x600032F")]
		internal float <GetFlexibleWidth>b__5_0(ILayoutElement e) { }

		[Address(RVA = "0x1CEA6D4", Offset = "0x1CEA6D4", Length = "0xA0")]
		[Token(Token = "0x6000330")]
		internal float <GetMinHeight>b__6_0(ILayoutElement e) { }

		[Address(RVA = "0x1CEA454", Offset = "0x1CEA454", Length = "0xA0")]
		[Token(Token = "0x600032C")]
		internal float <GetMinWidth>b__3_0(ILayoutElement e) { }

		[Address(RVA = "0x1CEA774", Offset = "0x1CEA774", Length = "0xA0")]
		[Token(Token = "0x6000331")]
		internal float <GetPreferredHeight>b__7_0(ILayoutElement e) { }

		[Address(RVA = "0x1CEA814", Offset = "0x1CEA814", Length = "0xA0")]
		[Token(Token = "0x6000332")]
		internal float <GetPreferredHeight>b__7_1(ILayoutElement e) { }

		[Address(RVA = "0x1CEA4F4", Offset = "0x1CEA4F4", Length = "0xA0")]
		[Token(Token = "0x600032D")]
		internal float <GetPreferredWidth>b__4_0(ILayoutElement e) { }

		[Address(RVA = "0x1CEA594", Offset = "0x1CEA594", Length = "0xA0")]
		[Token(Token = "0x600032E")]
		internal float <GetPreferredWidth>b__4_1(ILayoutElement e) { }

	}


	[Address(RVA = "0x1CE9EFC", Offset = "0x1CE9EFC", Length = "0xE8")]
	[Token(Token = "0x6000327")]
	public static float GetFlexibleHeight(RectTransform rect) { }

	[Address(RVA = "0x1CE7608", Offset = "0x1CE7608", Length = "0xC")]
	[Token(Token = "0x6000321")]
	public static float GetFlexibleSize(RectTransform rect, int axis) { }

	[Address(RVA = "0x1CE9FE4", Offset = "0x1CE9FE4", Length = "0xE8")]
	[Token(Token = "0x6000324")]
	public static float GetFlexibleWidth(RectTransform rect) { }

	[Address(RVA = "0x1CEA0CC", Offset = "0x1CEA0CC", Length = "0x14")]
	[Token(Token = "0x6000328")]
	public static float GetLayoutProperty(RectTransform rect, Func<ILayoutElement, Single> property, float defaultValue) { }

	[Address(RVA = "0x1CEA0E0", Offset = "0x1CEA0E0", Length = "0x310")]
	[Token(Token = "0x6000329")]
	public static float GetLayoutProperty(RectTransform rect, Func<ILayoutElement, Single> property, float defaultValue, out ILayoutElement source) { }

	[Address(RVA = "0x1CE99FC", Offset = "0x1CE99FC", Length = "0xE8")]
	[Token(Token = "0x6000325")]
	public static float GetMinHeight(RectTransform rect) { }

	[Address(RVA = "0x1CE4BB0", Offset = "0x1CE4BB0", Length = "0xC")]
	[Token(Token = "0x600031F")]
	public static float GetMinSize(RectTransform rect, int axis) { }

	[Address(RVA = "0x1CE9AE4", Offset = "0x1CE9AE4", Length = "0xE8")]
	[Token(Token = "0x6000322")]
	public static float GetMinWidth(RectTransform rect) { }

	[Address(RVA = "0x1CE9BCC", Offset = "0x1CE9BCC", Length = "0x198")]
	[Token(Token = "0x6000326")]
	public static float GetPreferredHeight(RectTransform rect) { }

	[Address(RVA = "0x1CE4BBC", Offset = "0x1CE4BBC", Length = "0xC")]
	[Token(Token = "0x6000320")]
	public static float GetPreferredSize(RectTransform rect, int axis) { }

	[Address(RVA = "0x1CE9D64", Offset = "0x1CE9D64", Length = "0x198")]
	[Token(Token = "0x6000323")]
	public static float GetPreferredWidth(RectTransform rect) { }

}

