namespace UnityEngine.Timeline;

[Token(Token = "0x2000008")]
internal class AnimationOutputWeightProcessor : ITimelineEvaluateCallback
{
	[Token(Token = "0x2000009")]
	private struct WeightInfo
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000013")]
		public Playable mixer; //Field offset: 0x0
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000014")]
		public Playable parentMixer; //Field offset: 0x10
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000015")]
		public int port; //Field offset: 0x20

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000010")]
	private AnimationPlayableOutput m_Output; //Field offset: 0x10
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000011")]
	private AnimationMotionXToDeltaPlayable m_MotionXPlayable; //Field offset: 0x20
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000012")]
	private readonly List<WeightInfo> m_Mixers; //Field offset: 0x30

	[Address(RVA = "0x19A528C", Offset = "0x19A528C", Length = "0xCC")]
	[Token(Token = "0x6000014")]
	public AnimationOutputWeightProcessor(AnimationPlayableOutput output) { }

	[Address(RVA = "0x19A5744", Offset = "0x19A5744", Length = "0x170")]
	[Token(Token = "0x6000017")]
	public override void Evaluate() { }

	[Address(RVA = "0x19A5358", Offset = "0x19A5358", Length = "0x150")]
	[Token(Token = "0x6000015")]
	private void FindMixers() { }

	[Address(RVA = "0x19A54A8", Offset = "0x19A54A8", Length = "0x29C")]
	[Token(Token = "0x6000016")]
	private void FindMixers(Playable parent, int port, Playable node) { }

}

