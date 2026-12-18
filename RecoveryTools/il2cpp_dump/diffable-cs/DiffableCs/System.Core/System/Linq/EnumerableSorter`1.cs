namespace System.Linq;

[Token(Token = "0x200003D")]
internal abstract class EnumerableSorter
{

	[Address(RVA = "0xFD56C4", Offset = "0xFD56C4", Length = "0x8")]
	[Token(Token = "0x600017A")]
	protected EnumerableSorter`1() { }

	[Token(Token = "0x6000177")]
	internal abstract int CompareKeys(int index1, int index2) { }

	[Token(Token = "0x6000176")]
	internal abstract void ComputeKeys(TElement[] elements, int count) { }

	[Address(RVA = "0xFD5510", Offset = "0xFD5510", Length = "0x1B4")]
	[Token(Token = "0x6000179")]
	private void QuickSort(Int32[] map, int left, int right) { }

	[Address(RVA = "0xFD5430", Offset = "0xFD5430", Length = "0xE0")]
	[Token(Token = "0x6000178")]
	internal Int32[] Sort(TElement[] elements, int count) { }

}

