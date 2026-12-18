namespace UnityEngine.UI;

[Token(Token = "0x2000072")]
public static class StencilMaterial
{
	[Token(Token = "0x2000073")]
	private class MatEntry
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400023E")]
		public Material baseMat; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400023F")]
		public Material customMat; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000240")]
		public int count; //Field offset: 0x20
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000241")]
		public int stencilId; //Field offset: 0x24
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000242")]
		public StencilOp operation; //Field offset: 0x28
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000243")]
		public CompareFunction compareFunction; //Field offset: 0x2C
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000244")]
		public int readMask; //Field offset: 0x30
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000245")]
		public int writeMask; //Field offset: 0x34
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000246")]
		public bool useAlphaClip; //Field offset: 0x38
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4000247")]
		public ColorWriteMask colorMask; //Field offset: 0x3C

		[Address(RVA = "0x1CF9470", Offset = "0x1CF9470", Length = "0x10")]
		[Token(Token = "0x60004A6")]
		public MatEntry() { }

	}

	[Token(Token = "0x400023D")]
	private static List<MatEntry> m_List; //Field offset: 0x0

	[Address(RVA = "0x1CF97A0", Offset = "0x1CF97A0", Length = "0x8C")]
	[Token(Token = "0x60004A5")]
	private static StencilMaterial() { }

	[Address(RVA = "0x1CF8A70", Offset = "0x1CF8A70", Length = "0x8")]
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[Obsolete("Use Material.Add instead.", True)]
	[Token(Token = "0x600049F")]
	public static Material Add(Material baseMat, int stencilID) { }

	[Address(RVA = "0x1CF8A78", Offset = "0x1CF8A78", Length = "0x8C")]
	[Token(Token = "0x60004A0")]
	public static Material Add(Material baseMat, int stencilID, StencilOp operation, CompareFunction compareFunction, ColorWriteMask colorWriteMask) { }

	[Address(RVA = "0x1CF8B04", Offset = "0x1CF8B04", Length = "0x8C4")]
	[Token(Token = "0x60004A2")]
	public static Material Add(Material baseMat, int stencilID, StencilOp operation, CompareFunction compareFunction, ColorWriteMask colorWriteMask, int readMask, int writeMask) { }

	[Address(RVA = "0x1CF9630", Offset = "0x1CF9630", Length = "0x170")]
	[Token(Token = "0x60004A4")]
	public static void ClearAll() { }

	[Address(RVA = "0x1CF93C8", Offset = "0x1CF93C8", Length = "0xA8")]
	[Token(Token = "0x60004A1")]
	private static void LogWarningWhenNotInBatchmode(string warning, object context) { }

	[Address(RVA = "0x1CF9480", Offset = "0x1CF9480", Length = "0x1B0")]
	[Token(Token = "0x60004A3")]
	public static void Remove(Material customMat) { }

}

