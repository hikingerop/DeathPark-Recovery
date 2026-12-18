namespace UnityEngine.ProBuilder.KdTree;

[DataContract]
[DefaultMember("Item")]
[Token(Token = "0x2000008")]
internal class KdTreeNode
{
	[DataMember]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000015")]
	public TKey[] Point; //Field offset: 0x0
	[DataMember]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000016")]
	public TValue Value; //Field offset: 0x0
	[DataMember]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000017")]
	public List<TValue> Duplicates; //Field offset: 0x0
	[DataMember]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000018")]
	internal KdTreeNode<TKey, TValue> LeftChild; //Field offset: 0x0
	[DataMember]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000019")]
	internal KdTreeNode<TKey, TValue> RightChild; //Field offset: 0x0

	[Token(Token = "0x17000007")]
	internal KdTreeNode<TKey, TValue> Item
	{
		[Address(RVA = "0x1002CC8", Offset = "0x1002CC8", Length = "0x38")]
		[Token(Token = "0x6000021")]
		internal get { } //Length: 56
		[Address(RVA = "0x1002D00", Offset = "0x1002D00", Length = "0x60")]
		[Token(Token = "0x6000022")]
		internal set { } //Length: 96
	}

	[Address(RVA = "0x1002BB8", Offset = "0x1002BB8", Length = "0x8")]
	[Token(Token = "0x600001F")]
	public KdTreeNode`2() { }

	[Address(RVA = "0x1002BC0", Offset = "0x1002BC0", Length = "0x108")]
	[Token(Token = "0x6000020")]
	public KdTreeNode`2(TKey[] point, TValue value) { }

	[Address(RVA = "0x1002D60", Offset = "0x1002D60", Length = "0x1D0")]
	[Token(Token = "0x6000023")]
	public void AddDuplicate(TValue value) { }

	[Address(RVA = "0x1002CC8", Offset = "0x1002CC8", Length = "0x38")]
	[Token(Token = "0x6000021")]
	internal KdTreeNode<TKey, TValue> get_Item(int compare) { }

	[Address(RVA = "0x1002D00", Offset = "0x1002D00", Length = "0x60")]
	[Token(Token = "0x6000022")]
	internal void set_Item(int compare, KdTreeNode<TKey, TValue> value) { }

	[Address(RVA = "0x1002F30", Offset = "0x1002F30", Length = "0x310")]
	[Token(Token = "0x6000024")]
	public virtual string ToString() { }

}

