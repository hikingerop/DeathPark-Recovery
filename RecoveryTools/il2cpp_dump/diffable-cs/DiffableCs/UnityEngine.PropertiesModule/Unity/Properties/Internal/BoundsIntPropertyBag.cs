namespace Unity.Properties.Internal;

[Token(Token = "0x2000095")]
internal class BoundsIntPropertyBag : ContainerPropertyBag<BoundsInt>
{
	[Token(Token = "0x2000096")]
	private class PositionProperty : Property<BoundsInt, Vector3Int>
	{

		[Token(Token = "0x1700008A")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1AC20B8", Offset = "0x1AC20B8", Length = "0x8")]
			[Token(Token = "0x6000302")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000089")]
		public virtual string Name
		{
			[Address(RVA = "0x1AC2078", Offset = "0x1AC2078", Length = "0x40")]
			[Token(Token = "0x6000301")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1AC1FE8", Offset = "0x1AC1FE8", Length = "0x48")]
		[Token(Token = "0x6000305")]
		public PositionProperty() { }

		[Address(RVA = "0x1AC20B8", Offset = "0x1AC20B8", Length = "0x8")]
		[Token(Token = "0x6000302")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1AC2078", Offset = "0x1AC2078", Length = "0x40")]
		[Token(Token = "0x6000301")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1AC20C0", Offset = "0x1AC20C0", Length = "0xC")]
		[Token(Token = "0x6000303")]
		public virtual Vector3Int GetValue(ref BoundsInt container) { }

		[Address(RVA = "0x1AC20CC", Offset = "0x1AC20CC", Length = "0xC")]
		[Token(Token = "0x6000304")]
		public virtual void SetValue(ref BoundsInt container, Vector3Int value) { }

	}

	[Token(Token = "0x2000097")]
	private class SizeProperty : Property<BoundsInt, Vector3Int>
	{

		[Token(Token = "0x1700008C")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1AC2118", Offset = "0x1AC2118", Length = "0x8")]
			[Token(Token = "0x6000307")]
			 get { } //Length: 8
		}

		[Token(Token = "0x1700008B")]
		public virtual string Name
		{
			[Address(RVA = "0x1AC20D8", Offset = "0x1AC20D8", Length = "0x40")]
			[Token(Token = "0x6000306")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1AC2030", Offset = "0x1AC2030", Length = "0x48")]
		[Token(Token = "0x600030A")]
		public SizeProperty() { }

		[Address(RVA = "0x1AC2118", Offset = "0x1AC2118", Length = "0x8")]
		[Token(Token = "0x6000307")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1AC20D8", Offset = "0x1AC20D8", Length = "0x40")]
		[Token(Token = "0x6000306")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1AC2120", Offset = "0x1AC2120", Length = "0xC")]
		[Token(Token = "0x6000308")]
		public virtual Vector3Int GetValue(ref BoundsInt container) { }

		[Address(RVA = "0x1AC212C", Offset = "0x1AC212C", Length = "0xC")]
		[Token(Token = "0x6000309")]
		public virtual void SetValue(ref BoundsInt container, Vector3Int value) { }

	}


	[Address(RVA = "0x1AC0C00", Offset = "0x1AC0C00", Length = "0xF0")]
	[Token(Token = "0x6000300")]
	public BoundsIntPropertyBag() { }

}

