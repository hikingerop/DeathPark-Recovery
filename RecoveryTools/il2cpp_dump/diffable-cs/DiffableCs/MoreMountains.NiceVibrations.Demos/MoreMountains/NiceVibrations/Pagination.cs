namespace MoreMountains.NiceVibrations;

[Token(Token = "0x200002C")]
public class Pagination : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000162")]
	public GameObject PaginationDotPrefab; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000163")]
	public Color ActiveColor; //Field offset: 0x28
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000164")]
	public Color InactiveColor; //Field offset: 0x38
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000165")]
	protected List<Image> _images; //Field offset: 0x48

	[Address(RVA = "0x11223A0", Offset = "0x11223A0", Length = "0x8")]
	[Token(Token = "0x60000E6")]
	public Pagination() { }

	[Address(RVA = "0x1121E80", Offset = "0x1121E80", Length = "0x440")]
	[Token(Token = "0x60000E4")]
	public override void InitializePagination(int numberOfPages) { }

	[Address(RVA = "0x11222C0", Offset = "0x11222C0", Length = "0xE0")]
	[Token(Token = "0x60000E5")]
	public override void SetCurrentPage(int numberOfPages, int currentPage) { }

}

