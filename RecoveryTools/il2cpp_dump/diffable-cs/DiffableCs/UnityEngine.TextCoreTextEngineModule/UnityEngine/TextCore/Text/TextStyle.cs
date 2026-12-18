namespace UnityEngine.TextCore.Text;

[Token(Token = "0x200003C")]
public class TextStyle
{
	[Token(Token = "0x400017B")]
	internal static TextStyle k_NormalStyle; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[SerializeField]
	[Token(Token = "0x400017C")]
	private string m_Name; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	[Token(Token = "0x400017D")]
	private int m_HashCode; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	[Token(Token = "0x400017E")]
	private string m_OpeningDefinition; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	[Token(Token = "0x400017F")]
	private string m_ClosingDefinition; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	[Token(Token = "0x4000180")]
	private UInt32[] m_OpeningTagArray; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	[Token(Token = "0x4000181")]
	private UInt32[] m_ClosingTagArray; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	[Token(Token = "0x4000182")]
	internal UInt32[] m_OpeningTagUnicodeArray; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	[Token(Token = "0x4000183")]
	internal UInt32[] m_ClosingTagUnicodeArray; //Field offset: 0x48

	[Token(Token = "0x1700004E")]
	public int hashCode
	{
		[Address(RVA = "0x1AF893C", Offset = "0x1AF893C", Length = "0x8")]
		[Token(Token = "0x6000195")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000050")]
	public UInt32[] styleClosingTagArray
	{
		[Address(RVA = "0x1AF894C", Offset = "0x1AF894C", Length = "0x8")]
		[Token(Token = "0x6000197")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700004F")]
	public UInt32[] styleOpeningTagArray
	{
		[Address(RVA = "0x1AF8944", Offset = "0x1AF8944", Length = "0x8")]
		[Token(Token = "0x6000196")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1AF8954", Offset = "0x1AF8954", Length = "0x50")]
	[Token(Token = "0x6000198")]
	internal TextStyle(string styleName, string styleOpeningDefinition, string styleClosingDefinition) { }

	[Address(RVA = "0x1AF893C", Offset = "0x1AF893C", Length = "0x8")]
	[Token(Token = "0x6000195")]
	public int get_hashCode() { }

	[Address(RVA = "0x1AF894C", Offset = "0x1AF894C", Length = "0x8")]
	[Token(Token = "0x6000197")]
	public UInt32[] get_styleClosingTagArray() { }

	[Address(RVA = "0x1AF8944", Offset = "0x1AF8944", Length = "0x8")]
	[Token(Token = "0x6000196")]
	public UInt32[] get_styleOpeningTagArray() { }

	[Address(RVA = "0x1AF89A4", Offset = "0x1AF89A4", Length = "0x1C8")]
	[Token(Token = "0x6000199")]
	public void RefreshStyle() { }

}

