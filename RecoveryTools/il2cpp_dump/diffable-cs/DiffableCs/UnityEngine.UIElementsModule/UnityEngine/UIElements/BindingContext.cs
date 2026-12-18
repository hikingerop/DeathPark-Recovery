namespace UnityEngine.UIElements;

[IsReadOnly]
[Token(Token = "0x200001E")]
public struct BindingContext
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400003B")]
	private readonly VisualElement m_TargetElement; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x400003C")]
	private readonly BindingId m_BindingId; //Field offset: 0x8
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x400003D")]
	private readonly PropertyPath m_DataSourcePath; //Field offset: 0xA0
	[FieldOffset(Offset = "0x130")]
	[Token(Token = "0x400003E")]
	private readonly object m_DataSource; //Field offset: 0x130

	[Token(Token = "0x1700001E")]
	public BindingId bindingId
	{
		[Address(RVA = "0x1B22988", Offset = "0x1B22988", Length = "0x10")]
		[Token(Token = "0x6000089")]
		 get { } //Length: 16
	}

	[Token(Token = "0x17000020")]
	public object dataSource
	{
		[Address(RVA = "0x1B229A8", Offset = "0x1B229A8", Length = "0x8")]
		[Token(Token = "0x600008B")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700001F")]
	public PropertyPath dataSourcePath
	{
		[Address(RVA = "0x1B22998", Offset = "0x1B22998", Length = "0x10")]
		[Token(Token = "0x600008A")]
		 get { } //Length: 16
	}

	[Token(Token = "0x1700001D")]
	public VisualElement targetElement
	{
		[Address(RVA = "0x1B22980", Offset = "0x1B22980", Length = "0x8")]
		[Token(Token = "0x6000088")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1B229B0", Offset = "0x1B229B0", Length = "0x44")]
	[Token(Token = "0x600008C")]
	internal BindingContext(VisualElement targetElement, in BindingId bindingId, in PropertyPath resolvedDataSourcePath, object resolvedDataSource) { }

	[Address(RVA = "0x1B22988", Offset = "0x1B22988", Length = "0x10")]
	[Token(Token = "0x6000089")]
	public BindingId get_bindingId() { }

	[Address(RVA = "0x1B229A8", Offset = "0x1B229A8", Length = "0x8")]
	[Token(Token = "0x600008B")]
	public object get_dataSource() { }

	[Address(RVA = "0x1B22998", Offset = "0x1B22998", Length = "0x10")]
	[Token(Token = "0x600008A")]
	public PropertyPath get_dataSourcePath() { }

	[Address(RVA = "0x1B22980", Offset = "0x1B22980", Length = "0x8")]
	[Token(Token = "0x6000088")]
	public VisualElement get_targetElement() { }

}

