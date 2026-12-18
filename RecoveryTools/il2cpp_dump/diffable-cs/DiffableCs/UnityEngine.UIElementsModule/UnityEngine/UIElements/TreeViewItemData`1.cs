namespace UnityEngine.UIElements;

[IsReadOnly]
[Token(Token = "0x2000167")]
public struct TreeViewItemData
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400070D")]
	private readonly int <id>k__BackingField; //Field offset: 0x0
	[CreateProperty]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400070E")]
	private readonly T m_Data; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400070F")]
	private readonly IList<TreeViewItemData`1<T>> m_Children; //Field offset: 0x0

	[Token(Token = "0x170001DC")]
	public IEnumerable<TreeViewItemData`1<T>> children
	{
		[Address(RVA = "0x107611C", Offset = "0x107611C", Length = "0x48")]
		[Token(Token = "0x6000ADE")]
		 get { } //Length: 72
	}

	[Token(Token = "0x170001DB")]
	public T data
	{
		[Address(RVA = "0x1076090", Offset = "0x1076090", Length = "0x8C")]
		[Token(Token = "0x6000ADD")]
		 get { } //Length: 140
	}

	[Token(Token = "0x170001DA")]
	public int id
	{
		[Address(RVA = "0x107604C", Offset = "0x107604C", Length = "0x44")]
		[CompilerGenerated]
		[Token(Token = "0x6000ADC")]
		 get { } //Length: 68
	}

	[Address(RVA = "0x107611C", Offset = "0x107611C", Length = "0x48")]
	[Token(Token = "0x6000ADE")]
	public IEnumerable<TreeViewItemData`1<T>> get_children() { }

	[Address(RVA = "0x1076090", Offset = "0x1076090", Length = "0x8C")]
	[Token(Token = "0x6000ADD")]
	public T get_data() { }

	[Address(RVA = "0x107604C", Offset = "0x107604C", Length = "0x44")]
	[CompilerGenerated]
	[Token(Token = "0x6000ADC")]
	public int get_id() { }

}

