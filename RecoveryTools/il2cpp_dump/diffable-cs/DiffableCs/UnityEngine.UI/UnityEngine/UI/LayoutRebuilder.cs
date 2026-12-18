namespace UnityEngine.UI;

[Token(Token = "0x2000050")]
public class LayoutRebuilder : ICanvasElement
{
	[CompilerGenerated]
	[Token(Token = "0x2000051")]
	private sealed class <>c
	{
		[Token(Token = "0x4000188")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x4000189")]
		public static Predicate<Component> <>9__10_0; //Field offset: 0x8
		[Token(Token = "0x400018A")]
		public static UnityAction<Component> <>9__12_0; //Field offset: 0x10
		[Token(Token = "0x400018B")]
		public static UnityAction<Component> <>9__12_1; //Field offset: 0x18
		[Token(Token = "0x400018C")]
		public static UnityAction<Component> <>9__12_2; //Field offset: 0x20
		[Token(Token = "0x400018D")]
		public static UnityAction<Component> <>9__12_3; //Field offset: 0x28

		[Address(RVA = "0x1CE95A8", Offset = "0x1CE95A8", Length = "0x5C")]
		[Token(Token = "0x6000316")]
		private static <>c() { }

		[Address(RVA = "0x1CE9604", Offset = "0x1CE9604", Length = "0x8")]
		[Token(Token = "0x6000317")]
		public <>c() { }

		[Address(RVA = "0x1CE960C", Offset = "0x1CE960C", Length = "0x54")]
		[Token(Token = "0x6000318")]
		internal LayoutRebuilder <.cctor>b__5_0() { }

		[Address(RVA = "0x1CE9660", Offset = "0x1CE9660", Length = "0x18")]
		[Token(Token = "0x6000319")]
		internal void <.cctor>b__5_1(LayoutRebuilder x) { }

		[Address(RVA = "0x1CE9704", Offset = "0x1CE9704", Length = "0xBC")]
		[Token(Token = "0x600031B")]
		internal void <Rebuild>b__12_0(Component e) { }

		[Address(RVA = "0x1CE97C0", Offset = "0x1CE97C0", Length = "0xBC")]
		[Token(Token = "0x600031C")]
		internal void <Rebuild>b__12_1(Component e) { }

		[Address(RVA = "0x1CE987C", Offset = "0x1CE987C", Length = "0xC0")]
		[Token(Token = "0x600031D")]
		internal void <Rebuild>b__12_2(Component e) { }

		[Address(RVA = "0x1CE993C", Offset = "0x1CE993C", Length = "0xC0")]
		[Token(Token = "0x600031E")]
		internal void <Rebuild>b__12_3(Component e) { }

		[Address(RVA = "0x1CE9678", Offset = "0x1CE9678", Length = "0x8C")]
		[Token(Token = "0x600031A")]
		internal bool <StripDisabledBehavioursFromList>b__10_0(Component e) { }

	}

	[Token(Token = "0x4000187")]
	private static ObjectPool<LayoutRebuilder> s_Rebuilders; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000185")]
	private RectTransform m_ToRebuild; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000186")]
	private int m_CachedHashFromTransform; //Field offset: 0x18

	[Token(Token = "0x170000D4")]
	public override Transform transform
	{
		[Address(RVA = "0x1CE83D8", Offset = "0x1CE83D8", Length = "0x8")]
		[Token(Token = "0x6000306")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1CE81A8", Offset = "0x1CE81A8", Length = "0x1DC")]
	[Token(Token = "0x6000304")]
	private static LayoutRebuilder() { }

	[Address(RVA = "0x1CE95A0", Offset = "0x1CE95A0", Length = "0x8")]
	[Token(Token = "0x6000315")]
	public LayoutRebuilder() { }

	[Address(RVA = "0x1CE819C", Offset = "0x1CE819C", Length = "0xC")]
	[Token(Token = "0x6000303")]
	private void Clear() { }

	[Address(RVA = "0x1CE94E4", Offset = "0x1CE94E4", Length = "0x50")]
	[Token(Token = "0x6000313")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1CE8538", Offset = "0x1CE8538", Length = "0x178")]
	[Token(Token = "0x6000309")]
	public static void ForceRebuildLayoutImmediate(RectTransform layoutRoot) { }

	[Address(RVA = "0x1CE83D8", Offset = "0x1CE83D8", Length = "0x8")]
	[Token(Token = "0x6000306")]
	public override Transform get_transform() { }

	[Address(RVA = "0x1CE94DC", Offset = "0x1CE94DC", Length = "0x8")]
	[Token(Token = "0x6000312")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1CE94D8", Offset = "0x1CE94D8", Length = "0x4")]
	[Token(Token = "0x6000311")]
	public override void GraphicUpdateComplete() { }

	[Address(RVA = "0x1CE8168", Offset = "0x1CE8168", Length = "0x34")]
	[Token(Token = "0x6000302")]
	private void Initialize(RectTransform controller) { }

	[Address(RVA = "0x1CE83E0", Offset = "0x1CE83E0", Length = "0x60")]
	[Token(Token = "0x6000307")]
	public override bool IsDestroyed() { }

	[Address(RVA = "0x1CE93BC", Offset = "0x1CE93BC", Length = "0x11C")]
	[Token(Token = "0x6000310")]
	public override void LayoutComplete() { }

	[Address(RVA = "0x1CE37E8", Offset = "0x1CE37E8", Length = "0x3D8")]
	[Token(Token = "0x600030D")]
	public static void MarkLayoutForRebuild(RectTransform rect) { }

	[Address(RVA = "0x1CE91D0", Offset = "0x1CE91D0", Length = "0x1EC")]
	[Token(Token = "0x600030F")]
	private static void MarkLayoutRootForRebuild(RectTransform controller) { }

	[Address(RVA = "0x1CE895C", Offset = "0x1CE895C", Length = "0x2C8")]
	[Token(Token = "0x600030C")]
	private void PerformLayoutCalculation(RectTransform rect, UnityAction<Component> action) { }

	[Address(RVA = "0x1CE8C24", Offset = "0x1CE8C24", Length = "0x3C4")]
	[Token(Token = "0x600030B")]
	private void PerformLayoutControl(RectTransform rect, UnityAction<Component> action) { }

	[Address(RVA = "0x1CE8384", Offset = "0x1CE8384", Length = "0x54")]
	[Token(Token = "0x6000305")]
	private static void ReapplyDrivenProperties(RectTransform driven) { }

	[Address(RVA = "0x1CE86B0", Offset = "0x1CE86B0", Length = "0x2AC")]
	[Token(Token = "0x600030A")]
	public override void Rebuild(CanvasUpdate executing) { }

	[Address(RVA = "0x1CE8440", Offset = "0x1CE8440", Length = "0xF8")]
	[Token(Token = "0x6000308")]
	private static void StripDisabledBehavioursFromList(List<Component> components) { }

	[Address(RVA = "0x1CE9534", Offset = "0x1CE9534", Length = "0x6C")]
	[Token(Token = "0x6000314")]
	public virtual string ToString() { }

	[Address(RVA = "0x1CE8FE8", Offset = "0x1CE8FE8", Length = "0x1E8")]
	[Token(Token = "0x600030E")]
	private static bool ValidController(RectTransform layoutRoot, List<Component> comps) { }

}

