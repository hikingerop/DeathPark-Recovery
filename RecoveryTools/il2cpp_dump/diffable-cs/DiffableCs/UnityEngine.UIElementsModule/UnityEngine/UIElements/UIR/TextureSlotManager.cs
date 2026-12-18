namespace UnityEngine.UIElements.UIR;

[Token(Token = "0x2000560")]
internal class TextureSlotManager
{
	[Token(Token = "0x40012D4")]
	internal static readonly int k_SlotCount; //Field offset: 0x0
	[Token(Token = "0x40012D5")]
	internal static readonly int k_SlotSize; //Field offset: 0x4
	[Token(Token = "0x40012D6")]
	internal static readonly Int32[] slotIds; //Field offset: 0x8
	[Token(Token = "0x40012D7")]
	internal static readonly int textureTableId; //Field offset: 0x10
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40012D8")]
	private TextureId[] m_Textures; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40012D9")]
	private Int32[] m_Tickets; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40012DA")]
	private int m_CurrentTicket; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x40012DB")]
	private int m_FirstUsedTicket; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40012DC")]
	private Vector4[] m_GpuTextures; //Field offset: 0x28
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40012DD")]
	private int <FreeSlots>k__BackingField; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40012DE")]
	internal TextureRegistry textureRegistry; //Field offset: 0x38

	[Token(Token = "0x170009B7")]
	public private int FreeSlots
	{
		[Address(RVA = "0x1BE39BC", Offset = "0x1BE39BC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600263D")]
		 get { } //Length: 8
		[Address(RVA = "0x1BE39C4", Offset = "0x1BE39C4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600263E")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x1BE32EC", Offset = "0x1BE32EC", Length = "0x154")]
	[Token(Token = "0x6002637")]
	private static TextureSlotManager() { }

	[Address(RVA = "0x1BE3440", Offset = "0x1BE3440", Length = "0x178")]
	[Token(Token = "0x6002638")]
	public TextureSlotManager() { }

	[Address(RVA = "0x1BE3A94", Offset = "0x1BE3A94", Length = "0x288")]
	[Token(Token = "0x6002640")]
	public void Bind(TextureId id, float sdfScale, float sharpness, int slot, MaterialPropertyBlock mat, CommandList commandList = null) { }

	[Address(RVA = "0x1BE39CC", Offset = "0x1BE39CC", Length = "0xC8")]
	[Token(Token = "0x600263F")]
	public int FindOldestSlot() { }

	[Address(RVA = "0x1BE39BC", Offset = "0x1BE39BC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600263D")]
	public int get_FreeSlots() { }

	[Address(RVA = "0x1BE386C", Offset = "0x1BE386C", Length = "0xF8")]
	[Token(Token = "0x600263B")]
	public int IndexOf(TextureId id) { }

	[Address(RVA = "0x1BE3964", Offset = "0x1BE3964", Length = "0x58")]
	[Token(Token = "0x600263C")]
	public void MarkUsed(int slotIndex) { }

	[Address(RVA = "0x1BE35B8", Offset = "0x1BE35B8", Length = "0x120")]
	[Token(Token = "0x6002639")]
	public void Reset() { }

	[Address(RVA = "0x1BE39C4", Offset = "0x1BE39C4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600263E")]
	private void set_FreeSlots(int value) { }

	[Address(RVA = "0x1BE36D8", Offset = "0x1BE36D8", Length = "0x128")]
	[Token(Token = "0x6002641")]
	public void SetGpuData(int slotIndex, TextureId id, int textureWidth, int textureHeight, float sdfScale, float sharpness) { }

	[Address(RVA = "0x1BE3800", Offset = "0x1BE3800", Length = "0x6C")]
	[Token(Token = "0x600263A")]
	public void StartNewBatch() { }

}

