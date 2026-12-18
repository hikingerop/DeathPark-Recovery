namespace UnityEngine.Timeline;

[Token(Token = "0x200000F")]
internal class AnimationPreviewUpdateCallback : ITimelineEvaluateCallback
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400002D")]
	private AnimationPlayableOutput m_Output; //Field offset: 0x10
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400002E")]
	private PlayableGraph m_Graph; //Field offset: 0x20
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400002F")]
	private List<IAnimationWindowPreview> m_PreviewComponents; //Field offset: 0x30

	[Address(RVA = "0x19A6880", Offset = "0x19A6880", Length = "0xD8")]
	[Token(Token = "0x6000045")]
	public AnimationPreviewUpdateCallback(AnimationPlayableOutput output) { }

	[Address(RVA = "0x19A6958", Offset = "0x19A6958", Length = "0x248")]
	[Token(Token = "0x6000046")]
	public override void Evaluate() { }

	[Address(RVA = "0x19A6BA0", Offset = "0x19A6BA0", Length = "0x12C")]
	[Token(Token = "0x6000047")]
	private void FetchPreviewComponents() { }

}

