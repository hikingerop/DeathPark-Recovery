namespace UnityEngine.UIElements;

[Token(Token = "0x20004D7")]
public sealed class VectorImage : ScriptableObject
{
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	[Token(Token = "0x4000FD9")]
	internal int version; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	[Token(Token = "0x4000FDA")]
	internal Texture2D atlas; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	[Token(Token = "0x4000FDB")]
	internal VectorImageVertex[] vertices; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	[Token(Token = "0x4000FDC")]
	internal UInt16[] indices; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	[Token(Token = "0x4000FDD")]
	internal GradientSettings[] settings; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	[Token(Token = "0x4000FDE")]
	internal Vector2 size; //Field offset: 0x40

	[Token(Token = "0x1700095B")]
	public float height
	{
		[Address(RVA = "0x1BB9C48", Offset = "0x1BB9C48", Length = "0x8")]
		[Token(Token = "0x6002368")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700095A")]
	public float width
	{
		[Address(RVA = "0x1BB9C40", Offset = "0x1BB9C40", Length = "0x8")]
		[Token(Token = "0x6002367")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1BB9C50", Offset = "0x1BB9C50", Length = "0x64")]
	[Token(Token = "0x6002369")]
	public VectorImage() { }

	[Address(RVA = "0x1BB9C48", Offset = "0x1BB9C48", Length = "0x8")]
	[Token(Token = "0x6002368")]
	public float get_height() { }

	[Address(RVA = "0x1BB9C40", Offset = "0x1BB9C40", Length = "0x8")]
	[Token(Token = "0x6002367")]
	public float get_width() { }

}

