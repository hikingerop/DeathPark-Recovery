namespace Unity.Properties.Internal;

[Token(Token = "0x2000081")]
internal class Vector2IntPropertyBag : ContainerPropertyBag<Vector2Int>
{
	[Token(Token = "0x2000082")]
	private class XProperty : Property<Vector2Int, Int32>
	{

		[Token(Token = "0x1700006C")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1AC1748", Offset = "0x1AC1748", Length = "0x8")]
			[Token(Token = "0x60002B2")]
			 get { } //Length: 8
		}

		[Token(Token = "0x1700006B")]
		public virtual string Name
		{
			[Address(RVA = "0x1AC1708", Offset = "0x1AC1708", Length = "0x40")]
			[Token(Token = "0x60002B1")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1AC1678", Offset = "0x1AC1678", Length = "0x48")]
		[Token(Token = "0x60002B5")]
		public XProperty() { }

		[Address(RVA = "0x1AC1748", Offset = "0x1AC1748", Length = "0x8")]
		[Token(Token = "0x60002B2")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1AC1708", Offset = "0x1AC1708", Length = "0x40")]
		[Token(Token = "0x60002B1")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1AC1750", Offset = "0x1AC1750", Length = "0x8")]
		[Token(Token = "0x60002B3")]
		public virtual int GetValue(ref Vector2Int container) { }

		[Address(RVA = "0x1AC1758", Offset = "0x1AC1758", Length = "0x8")]
		[Token(Token = "0x60002B4")]
		public virtual void SetValue(ref Vector2Int container, int value) { }

	}

	[Token(Token = "0x2000083")]
	private class YProperty : Property<Vector2Int, Int32>
	{

		[Token(Token = "0x1700006E")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1AC17A0", Offset = "0x1AC17A0", Length = "0x8")]
			[Token(Token = "0x60002B7")]
			 get { } //Length: 8
		}

		[Token(Token = "0x1700006D")]
		public virtual string Name
		{
			[Address(RVA = "0x1AC1760", Offset = "0x1AC1760", Length = "0x40")]
			[Token(Token = "0x60002B6")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1AC16C0", Offset = "0x1AC16C0", Length = "0x48")]
		[Token(Token = "0x60002BA")]
		public YProperty() { }

		[Address(RVA = "0x1AC17A0", Offset = "0x1AC17A0", Length = "0x8")]
		[Token(Token = "0x60002B7")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1AC1760", Offset = "0x1AC1760", Length = "0x40")]
		[Token(Token = "0x60002B6")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1AC17A8", Offset = "0x1AC17A8", Length = "0x8")]
		[Token(Token = "0x60002B8")]
		public virtual int GetValue(ref Vector2Int container) { }

		[Address(RVA = "0x1AC17B0", Offset = "0x1AC17B0", Length = "0x8")]
		[Token(Token = "0x60002B9")]
		public virtual void SetValue(ref Vector2Int container, int value) { }

	}


	[Address(RVA = "0x1AC0624", Offset = "0x1AC0624", Length = "0xF0")]
	[Token(Token = "0x60002B0")]
	public Vector2IntPropertyBag() { }

}

