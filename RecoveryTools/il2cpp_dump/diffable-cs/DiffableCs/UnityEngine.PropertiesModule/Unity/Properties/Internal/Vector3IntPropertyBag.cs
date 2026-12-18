namespace Unity.Properties.Internal;

[Token(Token = "0x2000084")]
internal class Vector3IntPropertyBag : ContainerPropertyBag<Vector3Int>
{
	[Token(Token = "0x2000085")]
	private class XProperty : Property<Vector3Int, Int32>
	{

		[Token(Token = "0x17000070")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1AC18D0", Offset = "0x1AC18D0", Length = "0x8")]
			[Token(Token = "0x60002BD")]
			 get { } //Length: 8
		}

		[Token(Token = "0x1700006F")]
		public virtual string Name
		{
			[Address(RVA = "0x1AC1890", Offset = "0x1AC1890", Length = "0x40")]
			[Token(Token = "0x60002BC")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1AC17B8", Offset = "0x1AC17B8", Length = "0x48")]
		[Token(Token = "0x60002C0")]
		public XProperty() { }

		[Address(RVA = "0x1AC18D0", Offset = "0x1AC18D0", Length = "0x8")]
		[Token(Token = "0x60002BD")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1AC1890", Offset = "0x1AC1890", Length = "0x40")]
		[Token(Token = "0x60002BC")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1AC18D8", Offset = "0x1AC18D8", Length = "0x8")]
		[Token(Token = "0x60002BE")]
		public virtual int GetValue(ref Vector3Int container) { }

		[Address(RVA = "0x1AC18E0", Offset = "0x1AC18E0", Length = "0x8")]
		[Token(Token = "0x60002BF")]
		public virtual void SetValue(ref Vector3Int container, int value) { }

	}

	[Token(Token = "0x2000086")]
	private class YProperty : Property<Vector3Int, Int32>
	{

		[Token(Token = "0x17000072")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1AC1928", Offset = "0x1AC1928", Length = "0x8")]
			[Token(Token = "0x60002C2")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000071")]
		public virtual string Name
		{
			[Address(RVA = "0x1AC18E8", Offset = "0x1AC18E8", Length = "0x40")]
			[Token(Token = "0x60002C1")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1AC1800", Offset = "0x1AC1800", Length = "0x48")]
		[Token(Token = "0x60002C5")]
		public YProperty() { }

		[Address(RVA = "0x1AC1928", Offset = "0x1AC1928", Length = "0x8")]
		[Token(Token = "0x60002C2")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1AC18E8", Offset = "0x1AC18E8", Length = "0x40")]
		[Token(Token = "0x60002C1")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1AC1930", Offset = "0x1AC1930", Length = "0x8")]
		[Token(Token = "0x60002C3")]
		public virtual int GetValue(ref Vector3Int container) { }

		[Address(RVA = "0x1AC1938", Offset = "0x1AC1938", Length = "0x8")]
		[Token(Token = "0x60002C4")]
		public virtual void SetValue(ref Vector3Int container, int value) { }

	}

	[Token(Token = "0x2000087")]
	private class ZProperty : Property<Vector3Int, Int32>
	{

		[Token(Token = "0x17000074")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1AC1980", Offset = "0x1AC1980", Length = "0x8")]
			[Token(Token = "0x60002C7")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000073")]
		public virtual string Name
		{
			[Address(RVA = "0x1AC1940", Offset = "0x1AC1940", Length = "0x40")]
			[Token(Token = "0x60002C6")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1AC1848", Offset = "0x1AC1848", Length = "0x48")]
		[Token(Token = "0x60002CA")]
		public ZProperty() { }

		[Address(RVA = "0x1AC1980", Offset = "0x1AC1980", Length = "0x8")]
		[Token(Token = "0x60002C7")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1AC1940", Offset = "0x1AC1940", Length = "0x40")]
		[Token(Token = "0x60002C6")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1AC1988", Offset = "0x1AC1988", Length = "0x8")]
		[Token(Token = "0x60002C8")]
		public virtual int GetValue(ref Vector3Int container) { }

		[Address(RVA = "0x1AC1990", Offset = "0x1AC1990", Length = "0x8")]
		[Token(Token = "0x60002C9")]
		public virtual void SetValue(ref Vector3Int container, int value) { }

	}


	[Address(RVA = "0x1AC0714", Offset = "0x1AC0714", Length = "0x12C")]
	[Token(Token = "0x60002BB")]
	public Vector3IntPropertyBag() { }

}

