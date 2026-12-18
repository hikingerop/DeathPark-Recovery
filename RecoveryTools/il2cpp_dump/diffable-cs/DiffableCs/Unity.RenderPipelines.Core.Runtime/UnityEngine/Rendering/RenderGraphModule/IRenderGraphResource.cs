namespace UnityEngine.Rendering.RenderGraphModule;

[Token(Token = "0x200026E")]
internal class IRenderGraphResource
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000AC2")]
	public bool imported; //Field offset: 0x10
	[FieldOffset(Offset = "0x11")]
	[Token(Token = "0x4000AC3")]
	public bool shared; //Field offset: 0x11
	[FieldOffset(Offset = "0x12")]
	[Token(Token = "0x4000AC4")]
	public bool sharedExplicitRelease; //Field offset: 0x12
	[FieldOffset(Offset = "0x13")]
	[Token(Token = "0x4000AC5")]
	public bool requestFallBack; //Field offset: 0x13
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000AC6")]
	public bool forceRelease; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000AC7")]
	public uint writeCount; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000AC8")]
	public uint readCount; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000AC9")]
	public int cachedHash; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000ACA")]
	public int transientPassIndex; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000ACB")]
	public int sharedResourceLastFrameUsed; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000ACC")]
	public int version; //Field offset: 0x2C

	[Address(RVA = "0x19787FC", Offset = "0x19787FC", Length = "0x8")]
	[Token(Token = "0x600113A")]
	public IRenderGraphResource() { }

	[Address(RVA = "0x19787D4", Offset = "0x19787D4", Length = "0x4")]
	[Token(Token = "0x6001132")]
	public override void CreateGraphicsResource() { }

	[Address(RVA = "0x19787D0", Offset = "0x19787D0", Length = "0x4")]
	[Token(Token = "0x6001131")]
	public override void CreatePooledGraphicsResource(bool forceResourceCreation) { }

	[Address(RVA = "0x19787F4", Offset = "0x19787F4", Length = "0x8")]
	[Token(Token = "0x6001139")]
	public override int GetDescHashCode() { }

	[Address(RVA = "0x1978734", Offset = "0x1978734", Length = "0x40")]
	[Token(Token = "0x600112B")]
	public override string GetName() { }

	[Address(RVA = "0x19787EC", Offset = "0x19787EC", Length = "0x8")]
	[Token(Token = "0x6001138")]
	public override int GetSortIndex() { }

	[Address(RVA = "0x197878C", Offset = "0x197878C", Length = "0x10")]
	[Token(Token = "0x600112E")]
	public override void IncrementReadCount() { }

	[Address(RVA = "0x197877C", Offset = "0x197877C", Length = "0x10")]
	[Token(Token = "0x600112D")]
	public override void IncrementWriteCount() { }

	[Address(RVA = "0x1978774", Offset = "0x1978774", Length = "0x8")]
	[Token(Token = "0x600112C")]
	public override bool IsCreated() { }

	[Address(RVA = "0x19787E4", Offset = "0x19787E4", Length = "0x4")]
	[Token(Token = "0x6001136")]
	public override void LogCreation(RenderGraphLogger logger) { }

	[Address(RVA = "0x19787E8", Offset = "0x19787E8", Length = "0x4")]
	[Token(Token = "0x6001137")]
	public override void LogRelease(RenderGraphLogger logger) { }

	[Address(RVA = "0x19787B0", Offset = "0x19787B0", Length = "0x20")]
	[Token(Token = "0x6001130")]
	public override bool NeedsFallBack() { }

	[Address(RVA = "0x197879C", Offset = "0x197879C", Length = "0x14")]
	[Token(Token = "0x600112F")]
	public override int NewVersion() { }

	[Address(RVA = "0x19787E0", Offset = "0x19787E0", Length = "0x4")]
	[Token(Token = "0x6001135")]
	public override void ReleaseGraphicsResource() { }

	[Address(RVA = "0x19787DC", Offset = "0x19787DC", Length = "0x4")]
	[Token(Token = "0x6001134")]
	public override void ReleasePooledGraphicsResource(int frameIndex) { }

	[Address(RVA = "0x1978714", Offset = "0x1978714", Length = "0x20")]
	[Token(Token = "0x600112A")]
	public override void Reset(IRenderGraphResourcePool _ = null) { }

	[Address(RVA = "0x19787D8", Offset = "0x19787D8", Length = "0x4")]
	[Token(Token = "0x6001133")]
	public override void UpdateGraphicsResource() { }

}

