namespace Newtonsoft.Json.Linq;

[Token(Token = "0x20000EC")]
public class JsonLoadSettings
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000350")]
	private CommentHandling _commentHandling; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000351")]
	private LineInfoHandling _lineInfoHandling; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000352")]
	private DuplicatePropertyNameHandling _duplicatePropertyNameHandling; //Field offset: 0x18

	[Token(Token = "0x1700013B")]
	public CommentHandling CommentHandling
	{
		[Address(RVA = "0x137BB88", Offset = "0x137BB88", Length = "0x8")]
		[Token(Token = "0x600071A")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700013D")]
	public DuplicatePropertyNameHandling DuplicatePropertyNameHandling
	{
		[Address(RVA = "0x137BB98", Offset = "0x137BB98", Length = "0x8")]
		[Token(Token = "0x600071C")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700013C")]
	public LineInfoHandling LineInfoHandling
	{
		[Address(RVA = "0x137BB90", Offset = "0x137BB90", Length = "0x8")]
		[Token(Token = "0x600071B")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x137BB88", Offset = "0x137BB88", Length = "0x8")]
	[Token(Token = "0x600071A")]
	public CommentHandling get_CommentHandling() { }

	[Address(RVA = "0x137BB98", Offset = "0x137BB98", Length = "0x8")]
	[Token(Token = "0x600071C")]
	public DuplicatePropertyNameHandling get_DuplicatePropertyNameHandling() { }

	[Address(RVA = "0x137BB90", Offset = "0x137BB90", Length = "0x8")]
	[Token(Token = "0x600071B")]
	public LineInfoHandling get_LineInfoHandling() { }

}

