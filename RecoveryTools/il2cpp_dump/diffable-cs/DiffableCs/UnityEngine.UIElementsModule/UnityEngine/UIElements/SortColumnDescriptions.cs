namespace UnityEngine.UIElements;

[DefaultMember("Item")]
[Token(Token = "0x2000121")]
[UxmlObject]
public class SortColumnDescriptions : ICollection<SortColumnDescription>, IEnumerable<SortColumnDescription>, IEnumerable
{
	[Obsolete("UxmlObjectFactory is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x2000123")]
	public class UxmlObjectFactory : UxmlObjectFactory<SortColumnDescriptions>
	{

		[Address(RVA = "0x1C4EBE4", Offset = "0x1C4EBE4", Length = "0x48")]
		[Token(Token = "0x600091F")]
		public UxmlObjectFactory() { }

	}

	[Obsolete("UxmlObjectFactory<T> is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x2000122")]
	public class UxmlObjectFactory : UxmlObjectFactory<T, UxmlObjectTraits`1<T>>
	{

		[Address(RVA = "0x10826D4", Offset = "0x10826D4", Length = "0x1C")]
		[Token(Token = "0x600091E")]
		public UxmlObjectFactory`1() { }

	}

	[Obsolete("UxmlObjectTraits<T> is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x2000124")]
	public class UxmlObjectTraits : UxmlObjectTraits<T>
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40005B2")]
		private readonly UxmlObjectListAttributeDescription<SortColumnDescription> m_SortColumnDescriptions; //Field offset: 0x0

		[Address(RVA = "0x1084378", Offset = "0x1084378", Length = "0x6C")]
		[Token(Token = "0x6000921")]
		public UxmlObjectTraits`1() { }

		[Address(RVA = "0x108416C", Offset = "0x108416C", Length = "0x20C")]
		[Token(Token = "0x6000920")]
		public virtual void Init(ref T obj, IUxmlAttributes bag, CreationContext cc) { }

	}

	[FieldOffset(Offset = "0x10")]
	[SerializeField]
	[Token(Token = "0x40005B0")]
	private readonly IList<SortColumnDescription> m_Descriptions; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40005B1")]
	private Action changed; //Field offset: 0x18

	[Token(Token = "0x14000023")]
	internal event Action changed
	{
		[Address(RVA = "0x1C4E354", Offset = "0x1C4E354", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x6000910")]
		internal add { } //Length: 156
		[Address(RVA = "0x1C4E3F0", Offset = "0x1C4E3F0", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x6000911")]
		internal remove { } //Length: 156
	}

	[Token(Token = "0x17000187")]
	public override int Count
	{
		[Address(RVA = "0x1C4EAA0", Offset = "0x1C4EAA0", Length = "0xA0")]
		[Token(Token = "0x600091A")]
		 get { } //Length: 160
	}

	[Token(Token = "0x17000188")]
	public override bool IsReadOnly
	{
		[Address(RVA = "0x1C4EB40", Offset = "0x1C4EB40", Length = "0xA4")]
		[Token(Token = "0x600091B")]
		 get { } //Length: 164
	}

	[Address(RVA = "0x1C4C630", Offset = "0x1C4C630", Length = "0x7C")]
	[Token(Token = "0x600091D")]
	public SortColumnDescriptions() { }

	[Address(RVA = "0x1C4E530", Offset = "0x1C4E530", Length = "0xB4")]
	[Token(Token = "0x6000914")]
	public override void Add(SortColumnDescription item) { }

	[Address(RVA = "0x1C4E354", Offset = "0x1C4E354", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x6000910")]
	internal void add_changed(Action value) { }

	[Address(RVA = "0x1C4C284", Offset = "0x1C4C284", Length = "0x140")]
	[Token(Token = "0x6000915")]
	public override void Clear() { }

	[Address(RVA = "0x1C4E91C", Offset = "0x1C4E91C", Length = "0xAC")]
	[Token(Token = "0x6000916")]
	public override bool Contains(SortColumnDescription item) { }

	[Address(RVA = "0x1C4E9C8", Offset = "0x1C4E9C8", Length = "0xBC")]
	[Token(Token = "0x6000917")]
	public override void CopyTo(SortColumnDescription[] array, int arrayIndex) { }

	[Address(RVA = "0x1C4EAA0", Offset = "0x1C4EAA0", Length = "0xA0")]
	[Token(Token = "0x600091A")]
	public override int get_Count() { }

	[Address(RVA = "0x1C4EB40", Offset = "0x1C4EB40", Length = "0xA4")]
	[Token(Token = "0x600091B")]
	public override bool get_IsReadOnly() { }

	[Address(RVA = "0x1C4E48C", Offset = "0x1C4E48C", Length = "0xA0")]
	[Token(Token = "0x6000912")]
	public override IEnumerator<SortColumnDescription> GetEnumerator() { }

	[Address(RVA = "0x1C4E5E4", Offset = "0x1C4E5E4", Length = "0x1BC")]
	[Token(Token = "0x600091C")]
	public void Insert(int index, SortColumnDescription desc) { }

	[Address(RVA = "0x1C4EA84", Offset = "0x1C4EA84", Length = "0x1C")]
	[Token(Token = "0x6000919")]
	private void OnDescriptionChanged(SortColumnDescription desc) { }

	[Address(RVA = "0x1C4E7A0", Offset = "0x1C4E7A0", Length = "0x17C")]
	[Token(Token = "0x6000918")]
	public override bool Remove(SortColumnDescription desc) { }

	[Address(RVA = "0x1C4E3F0", Offset = "0x1C4E3F0", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x6000911")]
	internal void remove_changed(Action value) { }

	[Address(RVA = "0x1C4E52C", Offset = "0x1C4E52C", Length = "0x4")]
	[Token(Token = "0x6000913")]
	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

