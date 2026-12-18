namespace Unity.Hierarchy;

[NativeHeader("Modules/HierarchyCore/Public/HierarchyPropertyDescriptor.h")]
[Token(Token = "0x2000021")]
public struct HierarchyPropertyDescriptor
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000052")]
	private int m_Size; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x4000053")]
	private HierarchyPropertyStorageType m_Type; //Field offset: 0x4

	[Token(Token = "0x1700001D")]
	public int Size
	{
		[Address(RVA = "0x1A778FC", Offset = "0x1A778FC", Length = "0x8")]
		[Token(Token = "0x60000C2")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700001E")]
	public HierarchyPropertyStorageType Type
	{
		[Address(RVA = "0x1A77904", Offset = "0x1A77904", Length = "0x8")]
		[Token(Token = "0x60000C3")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1A778FC", Offset = "0x1A778FC", Length = "0x8")]
	[Token(Token = "0x60000C2")]
	public void set_Size(int value) { }

	[Address(RVA = "0x1A77904", Offset = "0x1A77904", Length = "0x8")]
	[Token(Token = "0x60000C3")]
	public void set_Type(HierarchyPropertyStorageType value) { }

}

