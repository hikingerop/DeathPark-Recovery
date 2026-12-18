namespace UnityEngine.UI;

[DisallowMultipleComponent]
[ExecuteAlways]
[RequireComponent(typeof(RectTransform))]
[Token(Token = "0x200004E")]
public abstract class LayoutGroup : UIBehaviour, ILayoutElement, ILayoutGroup, ILayoutController
{
	[CompilerGenerated]
	[Token(Token = "0x200004F")]
	private sealed class <DelayedSetDirty>d__57 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000182")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000183")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000184")]
		public RectTransform rectTransform; //Field offset: 0x20

		[Token(Token = "0x170000D2")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0x1CE8120", Offset = "0x1CE8120", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x60002FF")]
			private get { } //Length: 8
		}

		[Token(Token = "0x170000D3")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0x1CE8160", Offset = "0x1CE8160", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000301")]
			private get { } //Length: 8
		}

		[Address(RVA = "0x1CE8068", Offset = "0x1CE8068", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x60002FC")]
		public <DelayedSetDirty>d__57(int <>1__state) { }

		[Address(RVA = "0x1CE8094", Offset = "0x1CE8094", Length = "0x8C")]
		[Token(Token = "0x60002FE")]
		private override bool MoveNext() { }

		[Address(RVA = "0x1CE8120", Offset = "0x1CE8120", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x60002FF")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0x1CE8160", Offset = "0x1CE8160", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000301")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0x1CE8128", Offset = "0x1CE8128", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x6000300")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0x1CE8090", Offset = "0x1CE8090", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x60002FD")]
		private override void System.IDisposable.Dispose() { }

	}

	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	[Token(Token = "0x400017A")]
	protected RectOffset m_Padding; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	[Token(Token = "0x400017B")]
	protected TextAnchor m_ChildAlignment; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400017C")]
	private RectTransform m_Rect; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400017D")]
	protected DrivenRectTransformTracker m_Tracker; //Field offset: 0x38
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x400017E")]
	private Vector2 m_TotalMinSize; //Field offset: 0x3C
	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x400017F")]
	private Vector2 m_TotalPreferredSize; //Field offset: 0x44
	[FieldOffset(Offset = "0x4C")]
	[Token(Token = "0x4000180")]
	private Vector2 m_TotalFlexibleSize; //Field offset: 0x4C
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000181")]
	private List<RectTransform> m_RectChildren; //Field offset: 0x58

	[Token(Token = "0x170000C7")]
	public TextAnchor childAlignment
	{
		[Address(RVA = "0x1CE7B40", Offset = "0x1CE7B40", Length = "0x8")]
		[Token(Token = "0x60002D8")]
		 get { } //Length: 8
		[Address(RVA = "0x1CE7B48", Offset = "0x1CE7B48", Length = "0x64")]
		[Token(Token = "0x60002D9")]
		 set { } //Length: 100
	}

	[Token(Token = "0x170000CF")]
	public override float flexibleHeight
	{
		[Address(RVA = "0x1CE7BDC", Offset = "0x1CE7BDC", Length = "0x8")]
		[Token(Token = "0x60002E3")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170000CC")]
	public override float flexibleWidth
	{
		[Address(RVA = "0x1CE7BC4", Offset = "0x1CE7BC4", Length = "0x8")]
		[Token(Token = "0x60002E0")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170000D1")]
	private bool isRootLayoutGroup
	{
		[Address(RVA = "0x1CE7E3C", Offset = "0x1CE7E3C", Length = "0x12C")]
		[Token(Token = "0x60002F5")]
		private get { } //Length: 300
	}

	[Token(Token = "0x170000D0")]
	public override int layoutPriority
	{
		[Address(RVA = "0x1CE7BE4", Offset = "0x1CE7BE4", Length = "0x8")]
		[Token(Token = "0x60002E4")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170000CD")]
	public override float minHeight
	{
		[Address(RVA = "0x1CE7BCC", Offset = "0x1CE7BCC", Length = "0x8")]
		[Token(Token = "0x60002E1")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170000CA")]
	public override float minWidth
	{
		[Address(RVA = "0x1CE7BB4", Offset = "0x1CE7BB4", Length = "0x8")]
		[Token(Token = "0x60002DE")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170000C6")]
	public RectOffset padding
	{
		[Address(RVA = "0x1CE7ADC", Offset = "0x1CE7ADC", Length = "0x8")]
		[Token(Token = "0x60002D6")]
		 get { } //Length: 8
		[Address(RVA = "0x1CE7AE4", Offset = "0x1CE7AE4", Length = "0x5C")]
		[Token(Token = "0x60002D7")]
		 set { } //Length: 92
	}

	[Token(Token = "0x170000CE")]
	public override float preferredHeight
	{
		[Address(RVA = "0x1CE7BD4", Offset = "0x1CE7BD4", Length = "0x8")]
		[Token(Token = "0x60002E2")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170000CB")]
	public override float preferredWidth
	{
		[Address(RVA = "0x1CE7BBC", Offset = "0x1CE7BBC", Length = "0x8")]
		[Token(Token = "0x60002DF")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170000C9")]
	protected List<RectTransform> rectChildren
	{
		[Address(RVA = "0x1CE7BAC", Offset = "0x1CE7BAC", Length = "0x8")]
		[Token(Token = "0x60002DB")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170000C8")]
	protected RectTransform rectTransform
	{
		[Address(RVA = "0x1CE5824", Offset = "0x1CE5824", Length = "0xA4")]
		[Token(Token = "0x60002DA")]
		 get { } //Length: 164
	}

	[Address(RVA = "0x1CE4F04", Offset = "0x1CE4F04", Length = "0x124")]
	[Token(Token = "0x60002E7")]
	protected LayoutGroup() { }

	[Address(RVA = "0x1CE51E8", Offset = "0x1CE51E8", Length = "0x3AC")]
	[Token(Token = "0x60002DC")]
	public override void CalculateLayoutInputHorizontal() { }

	[Token(Token = "0x60002DD")]
	public abstract void CalculateLayoutInputVertical() { }

	[Address(RVA = "0x1CE8008", Offset = "0x1CE8008", Length = "0x60")]
	[IteratorStateMachine(typeof(<DelayedSetDirty>d__57))]
	[Token(Token = "0x60002FB")]
	private IEnumerator DelayedSetDirty(RectTransform rectTransform) { }

	[Address(RVA = "0x1CE7B40", Offset = "0x1CE7B40", Length = "0x8")]
	[Token(Token = "0x60002D8")]
	public TextAnchor get_childAlignment() { }

	[Address(RVA = "0x1CE7BDC", Offset = "0x1CE7BDC", Length = "0x8")]
	[Token(Token = "0x60002E3")]
	public override float get_flexibleHeight() { }

	[Address(RVA = "0x1CE7BC4", Offset = "0x1CE7BC4", Length = "0x8")]
	[Token(Token = "0x60002E0")]
	public override float get_flexibleWidth() { }

	[Address(RVA = "0x1CE7E3C", Offset = "0x1CE7E3C", Length = "0x12C")]
	[Token(Token = "0x60002F5")]
	private bool get_isRootLayoutGroup() { }

	[Address(RVA = "0x1CE7BE4", Offset = "0x1CE7BE4", Length = "0x8")]
	[Token(Token = "0x60002E4")]
	public override int get_layoutPriority() { }

	[Address(RVA = "0x1CE7BCC", Offset = "0x1CE7BCC", Length = "0x8")]
	[Token(Token = "0x60002E1")]
	public override float get_minHeight() { }

	[Address(RVA = "0x1CE7BB4", Offset = "0x1CE7BB4", Length = "0x8")]
	[Token(Token = "0x60002DE")]
	public override float get_minWidth() { }

	[Address(RVA = "0x1CE7ADC", Offset = "0x1CE7ADC", Length = "0x8")]
	[Token(Token = "0x60002D6")]
	public RectOffset get_padding() { }

	[Address(RVA = "0x1CE7BD4", Offset = "0x1CE7BD4", Length = "0x8")]
	[Token(Token = "0x60002E2")]
	public override float get_preferredHeight() { }

	[Address(RVA = "0x1CE7BBC", Offset = "0x1CE7BBC", Length = "0x8")]
	[Token(Token = "0x60002DF")]
	public override float get_preferredWidth() { }

	[Address(RVA = "0x1CE7BAC", Offset = "0x1CE7BAC", Length = "0x8")]
	[Token(Token = "0x60002DB")]
	protected List<RectTransform> get_rectChildren() { }

	[Address(RVA = "0x1CE5824", Offset = "0x1CE5824", Length = "0xA4")]
	[Token(Token = "0x60002DA")]
	protected RectTransform get_rectTransform() { }

	[Address(RVA = "0x1CE7028", Offset = "0x1CE7028", Length = "0x38")]
	[Token(Token = "0x60002EF")]
	protected float GetAlignmentOnAxis(int axis) { }

	[Address(RVA = "0x1CE6038", Offset = "0x1CE6038", Length = "0x150")]
	[Token(Token = "0x60002EE")]
	protected float GetStartOffset(int axis, float requiredSpaceWithoutPadding) { }

	[Address(RVA = "0x1CE7530", Offset = "0x1CE7530", Length = "0x6C")]
	[Token(Token = "0x60002ED")]
	protected float GetTotalFlexibleSize(int axis) { }

	[Address(RVA = "0x1CE759C", Offset = "0x1CE759C", Length = "0x6C")]
	[Token(Token = "0x60002EB")]
	protected float GetTotalMinSize(int axis) { }

	[Address(RVA = "0x1CE74C4", Offset = "0x1CE74C4", Length = "0x6C")]
	[Token(Token = "0x60002EC")]
	protected float GetTotalPreferredSize(int axis) { }

	[Address(RVA = "0x1CE7F9C", Offset = "0x1CE7F9C", Length = "0x6C")]
	[Token(Token = "0x60002F8")]
	protected override void OnChildRectTransformDimensionsChange() { }

	[Address(RVA = "0x1CE7D90", Offset = "0x1CE7D90", Length = "0x4")]
	[Token(Token = "0x60002EA")]
	protected virtual void OnDidApplyAnimationProperties() { }

	[Address(RVA = "0x1CE7CF8", Offset = "0x1CE7CF8", Length = "0x98")]
	[Token(Token = "0x60002E9")]
	protected virtual void OnDisable() { }

	[Address(RVA = "0x1CE7BEC", Offset = "0x1CE7BEC", Length = "0x38")]
	[Token(Token = "0x60002E8")]
	protected virtual void OnEnable() { }

	[Address(RVA = "0x1CE7F68", Offset = "0x1CE7F68", Length = "0x30")]
	[Token(Token = "0x60002F6")]
	protected virtual void OnRectTransformDimensionsChange() { }

	[Address(RVA = "0x1CE7F98", Offset = "0x1CE7F98", Length = "0x4")]
	[Token(Token = "0x60002F7")]
	protected override void OnTransformChildrenChanged() { }

	[Address(RVA = "0x1CE7B48", Offset = "0x1CE7B48", Length = "0x64")]
	[Token(Token = "0x60002D9")]
	public void set_childAlignment(TextAnchor value) { }

	[Address(RVA = "0x1CE7AE4", Offset = "0x1CE7AE4", Length = "0x5C")]
	[Token(Token = "0x60002D7")]
	public void set_padding(RectOffset value) { }

	[Address(RVA = "0x1CE7D94", Offset = "0x1CE7D94", Length = "0xA8")]
	[Token(Token = "0x60002F1")]
	protected void SetChildAlongAxis(RectTransform rect, int axis, float pos) { }

	[Address(RVA = "0x1CE6188", Offset = "0x1CE6188", Length = "0xB0")]
	[Token(Token = "0x60002F3")]
	protected void SetChildAlongAxis(RectTransform rect, int axis, float pos, float size) { }

	[Address(RVA = "0x1CE7060", Offset = "0x1CE7060", Length = "0x240")]
	[Token(Token = "0x60002F4")]
	protected void SetChildAlongAxisWithScale(RectTransform rect, int axis, float pos, float size, float scaleFactor) { }

	[Address(RVA = "0x1CE72A0", Offset = "0x1CE72A0", Length = "0x224")]
	[Token(Token = "0x60002F2")]
	protected void SetChildAlongAxisWithScale(RectTransform rect, int axis, float pos, float scaleFactor) { }

	[Address(RVA = "0x1CE7C24", Offset = "0x1CE7C24", Length = "0xD4")]
	[Token(Token = "0x60002FA")]
	protected void SetDirty() { }

	[Token(Token = "0x60002E5")]
	public abstract void SetLayoutHorizontal() { }

	[Address(RVA = "0x1CE5594", Offset = "0x1CE5594", Length = "0x7C")]
	[Token(Token = "0x60002F0")]
	protected void SetLayoutInputForAxis(float totalMin, float totalPreferred, float totalFlexible, int axis) { }

	[Token(Token = "0x60002E6")]
	public abstract void SetLayoutVertical() { }

	[Address(RVA = "0xF2CFCC", Offset = "0xF2CFCC", Length = "0x22C")]
	[Token(Token = "0x60002F9")]
	protected void SetProperty(ref T currentValue, T newValue) { }

}

