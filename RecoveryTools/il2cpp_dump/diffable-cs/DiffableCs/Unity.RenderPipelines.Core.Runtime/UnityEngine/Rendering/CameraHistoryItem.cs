namespace UnityEngine.Rendering;

[Token(Token = "0x200001A")]
public abstract class CameraHistoryItem : ContextItem
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000077")]
	private BufferedRTHandleSystem m_owner; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000078")]
	private uint m_TypeId; //Field offset: 0x18

	[Token(Token = "0x17000026")]
	protected BufferedRTHandleSystem storage
	{
		[Address(RVA = "0x18DBAA8", Offset = "0x18DBAA8", Length = "0x8")]
		[Token(Token = "0x60000A4")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x18DBB5C", Offset = "0x18DBB5C", Length = "0x10")]
	[Token(Token = "0x60000AA")]
	protected CameraHistoryItem() { }

	[Address(RVA = "0x18DBAC0", Offset = "0x18DBAC0", Length = "0x4C")]
	[Token(Token = "0x60000A6")]
	protected RTHandle AllocHistoryFrameRT(int id, int count, ref RenderTextureDescriptor desc, string name = "") { }

	[Address(RVA = "0x18DBAA8", Offset = "0x18DBAA8", Length = "0x8")]
	[Token(Token = "0x60000A4")]
	protected BufferedRTHandleSystem get_storage() { }

	[Address(RVA = "0x18DBB0C", Offset = "0x18DBB0C", Length = "0x1C")]
	[Token(Token = "0x60000A9")]
	protected RTHandle GetCurrentFrameRT(int id) { }

	[Address(RVA = "0x18DBB40", Offset = "0x18DBB40", Length = "0x1C")]
	[Token(Token = "0x60000A8")]
	protected RTHandle GetPreviousFrameRT(int id) { }

	[Address(RVA = "0x18DBAB0", Offset = "0x18DBAB0", Length = "0x10")]
	[Token(Token = "0x60000A5")]
	protected int MakeId(uint index) { }

	[Address(RVA = "0x18DBA9C", Offset = "0x18DBA9C", Length = "0xC")]
	[Token(Token = "0x60000A3")]
	public override void OnCreate(BufferedRTHandleSystem owner, uint typeId) { }

	[Address(RVA = "0x18DBB28", Offset = "0x18DBB28", Length = "0x18")]
	[Token(Token = "0x60000A7")]
	protected void ReleaseHistoryFrameRT(int id) { }

}

