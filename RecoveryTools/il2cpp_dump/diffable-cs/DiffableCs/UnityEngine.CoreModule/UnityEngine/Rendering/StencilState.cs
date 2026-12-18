namespace UnityEngine.Rendering;

[Token(Token = "0x2000338")]
public struct StencilState : IEquatable<StencilState>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40009ED")]
	private byte m_Enabled; //Field offset: 0x0
	[FieldOffset(Offset = "0x1")]
	[Token(Token = "0x40009EE")]
	private byte m_ReadMask; //Field offset: 0x1
	[FieldOffset(Offset = "0x2")]
	[Token(Token = "0x40009EF")]
	private byte m_WriteMask; //Field offset: 0x2
	[FieldOffset(Offset = "0x3")]
	[Token(Token = "0x40009F0")]
	private byte m_Padding; //Field offset: 0x3
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x40009F1")]
	private byte m_CompareFunctionFront; //Field offset: 0x4
	[FieldOffset(Offset = "0x5")]
	[Token(Token = "0x40009F2")]
	private byte m_PassOperationFront; //Field offset: 0x5
	[FieldOffset(Offset = "0x6")]
	[Token(Token = "0x40009F3")]
	private byte m_FailOperationFront; //Field offset: 0x6
	[FieldOffset(Offset = "0x7")]
	[Token(Token = "0x40009F4")]
	private byte m_ZFailOperationFront; //Field offset: 0x7
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x40009F5")]
	private byte m_CompareFunctionBack; //Field offset: 0x8
	[FieldOffset(Offset = "0x9")]
	[Token(Token = "0x40009F6")]
	private byte m_PassOperationBack; //Field offset: 0x9
	[FieldOffset(Offset = "0xA")]
	[Token(Token = "0x40009F7")]
	private byte m_FailOperationBack; //Field offset: 0xA
	[FieldOffset(Offset = "0xB")]
	[Token(Token = "0x40009F8")]
	private byte m_ZFailOperationBack; //Field offset: 0xB

	[Token(Token = "0x170002D3")]
	public CompareFunction compareFunctionBack
	{
		[Address(RVA = "0x1A69718", Offset = "0x1A69718", Length = "0x8")]
		[Token(Token = "0x600123A")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170002CF")]
	public CompareFunction compareFunctionFront
	{
		[Address(RVA = "0x1A696F8", Offset = "0x1A696F8", Length = "0x8")]
		[Token(Token = "0x6001236")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170002CC")]
	public bool enabled
	{
		[Address(RVA = "0x1A6967C", Offset = "0x1A6967C", Length = "0x6C")]
		[Token(Token = "0x6001233")]
		 set { } //Length: 108
	}

	[Token(Token = "0x170002D5")]
	public StencilOp failOperationBack
	{
		[Address(RVA = "0x1A69728", Offset = "0x1A69728", Length = "0x8")]
		[Token(Token = "0x600123C")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170002D1")]
	public StencilOp failOperationFront
	{
		[Address(RVA = "0x1A69708", Offset = "0x1A69708", Length = "0x8")]
		[Token(Token = "0x6001238")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170002D4")]
	public StencilOp passOperationBack
	{
		[Address(RVA = "0x1A69720", Offset = "0x1A69720", Length = "0x8")]
		[Token(Token = "0x600123B")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170002D0")]
	public StencilOp passOperationFront
	{
		[Address(RVA = "0x1A69700", Offset = "0x1A69700", Length = "0x8")]
		[Token(Token = "0x6001237")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170002CD")]
	public byte readMask
	{
		[Address(RVA = "0x1A696E8", Offset = "0x1A696E8", Length = "0x8")]
		[Token(Token = "0x6001234")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170002CE")]
	public byte writeMask
	{
		[Address(RVA = "0x1A696F0", Offset = "0x1A696F0", Length = "0x8")]
		[Token(Token = "0x6001235")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170002D6")]
	public StencilOp zFailOperationBack
	{
		[Address(RVA = "0x1A69730", Offset = "0x1A69730", Length = "0x8")]
		[Token(Token = "0x600123D")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170002D2")]
	public StencilOp zFailOperationFront
	{
		[Address(RVA = "0x1A69710", Offset = "0x1A69710", Length = "0x8")]
		[Token(Token = "0x6001239")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1A66238", Offset = "0x1A66238", Length = "0xB0")]
	[Token(Token = "0x600123E")]
	public override bool Equals(StencilState other) { }

	[Address(RVA = "0x1A69738", Offset = "0x1A69738", Length = "0x80")]
	[Token(Token = "0x600123F")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1A66444", Offset = "0x1A66444", Length = "0xF0")]
	[Token(Token = "0x6001240")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1A69718", Offset = "0x1A69718", Length = "0x8")]
	[Token(Token = "0x600123A")]
	public void set_compareFunctionBack(CompareFunction value) { }

	[Address(RVA = "0x1A696F8", Offset = "0x1A696F8", Length = "0x8")]
	[Token(Token = "0x6001236")]
	public void set_compareFunctionFront(CompareFunction value) { }

	[Address(RVA = "0x1A6967C", Offset = "0x1A6967C", Length = "0x6C")]
	[Token(Token = "0x6001233")]
	public void set_enabled(bool value) { }

	[Address(RVA = "0x1A69728", Offset = "0x1A69728", Length = "0x8")]
	[Token(Token = "0x600123C")]
	public void set_failOperationBack(StencilOp value) { }

	[Address(RVA = "0x1A69708", Offset = "0x1A69708", Length = "0x8")]
	[Token(Token = "0x6001238")]
	public void set_failOperationFront(StencilOp value) { }

	[Address(RVA = "0x1A69720", Offset = "0x1A69720", Length = "0x8")]
	[Token(Token = "0x600123B")]
	public void set_passOperationBack(StencilOp value) { }

	[Address(RVA = "0x1A69700", Offset = "0x1A69700", Length = "0x8")]
	[Token(Token = "0x6001237")]
	public void set_passOperationFront(StencilOp value) { }

	[Address(RVA = "0x1A696E8", Offset = "0x1A696E8", Length = "0x8")]
	[Token(Token = "0x6001234")]
	public void set_readMask(byte value) { }

	[Address(RVA = "0x1A696F0", Offset = "0x1A696F0", Length = "0x8")]
	[Token(Token = "0x6001235")]
	public void set_writeMask(byte value) { }

	[Address(RVA = "0x1A69730", Offset = "0x1A69730", Length = "0x8")]
	[Token(Token = "0x600123D")]
	public void set_zFailOperationBack(StencilOp value) { }

	[Address(RVA = "0x1A69710", Offset = "0x1A69710", Length = "0x8")]
	[Token(Token = "0x6001239")]
	public void set_zFailOperationFront(StencilOp value) { }

}

