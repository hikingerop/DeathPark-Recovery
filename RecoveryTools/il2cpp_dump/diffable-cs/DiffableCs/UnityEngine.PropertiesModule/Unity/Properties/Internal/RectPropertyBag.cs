namespace Unity.Properties.Internal;

[Token(Token = "0x2000088")]
internal class RectPropertyBag : ContainerPropertyBag<Rect>
{
	[Token(Token = "0x200008C")]
	private class HeightProperty : Property<Rect, Single>
	{

		[Token(Token = "0x1700007C")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1AC1C00", Offset = "0x1AC1C00", Length = "0x8")]
			[Token(Token = "0x60002DC")]
			 get { } //Length: 8
		}

		[Token(Token = "0x1700007B")]
		public virtual string Name
		{
			[Address(RVA = "0x1AC1BC0", Offset = "0x1AC1BC0", Length = "0x40")]
			[Token(Token = "0x60002DB")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1AC1A70", Offset = "0x1AC1A70", Length = "0x48")]
		[Token(Token = "0x60002DF")]
		public HeightProperty() { }

		[Address(RVA = "0x1AC1C00", Offset = "0x1AC1C00", Length = "0x8")]
		[Token(Token = "0x60002DC")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1AC1BC0", Offset = "0x1AC1BC0", Length = "0x40")]
		[Token(Token = "0x60002DB")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1AC1C08", Offset = "0x1AC1C08", Length = "0x8")]
		[Token(Token = "0x60002DD")]
		public virtual float GetValue(ref Rect container) { }

		[Address(RVA = "0x1AC1C10", Offset = "0x1AC1C10", Length = "0x8")]
		[Token(Token = "0x60002DE")]
		public virtual void SetValue(ref Rect container, float value) { }

	}

	[Token(Token = "0x200008B")]
	private class WidthProperty : Property<Rect, Single>
	{

		[Token(Token = "0x1700007A")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1AC1BA8", Offset = "0x1AC1BA8", Length = "0x8")]
			[Token(Token = "0x60002D7")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000079")]
		public virtual string Name
		{
			[Address(RVA = "0x1AC1B68", Offset = "0x1AC1B68", Length = "0x40")]
			[Token(Token = "0x60002D6")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1AC1A28", Offset = "0x1AC1A28", Length = "0x48")]
		[Token(Token = "0x60002DA")]
		public WidthProperty() { }

		[Address(RVA = "0x1AC1BA8", Offset = "0x1AC1BA8", Length = "0x8")]
		[Token(Token = "0x60002D7")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1AC1B68", Offset = "0x1AC1B68", Length = "0x40")]
		[Token(Token = "0x60002D6")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1AC1BB0", Offset = "0x1AC1BB0", Length = "0x8")]
		[Token(Token = "0x60002D8")]
		public virtual float GetValue(ref Rect container) { }

		[Address(RVA = "0x1AC1BB8", Offset = "0x1AC1BB8", Length = "0x8")]
		[Token(Token = "0x60002D9")]
		public virtual void SetValue(ref Rect container, float value) { }

	}

	[Token(Token = "0x2000089")]
	private class XProperty : Property<Rect, Single>
	{

		[Token(Token = "0x17000076")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1AC1AF8", Offset = "0x1AC1AF8", Length = "0x8")]
			[Token(Token = "0x60002CD")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000075")]
		public virtual string Name
		{
			[Address(RVA = "0x1AC1AB8", Offset = "0x1AC1AB8", Length = "0x40")]
			[Token(Token = "0x60002CC")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1AC1998", Offset = "0x1AC1998", Length = "0x48")]
		[Token(Token = "0x60002D0")]
		public XProperty() { }

		[Address(RVA = "0x1AC1AF8", Offset = "0x1AC1AF8", Length = "0x8")]
		[Token(Token = "0x60002CD")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1AC1AB8", Offset = "0x1AC1AB8", Length = "0x40")]
		[Token(Token = "0x60002CC")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1AC1B00", Offset = "0x1AC1B00", Length = "0x8")]
		[Token(Token = "0x60002CE")]
		public virtual float GetValue(ref Rect container) { }

		[Address(RVA = "0x1AC1B08", Offset = "0x1AC1B08", Length = "0x8")]
		[Token(Token = "0x60002CF")]
		public virtual void SetValue(ref Rect container, float value) { }

	}

	[Token(Token = "0x200008A")]
	private class YProperty : Property<Rect, Single>
	{

		[Token(Token = "0x17000078")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1AC1B50", Offset = "0x1AC1B50", Length = "0x8")]
			[Token(Token = "0x60002D2")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000077")]
		public virtual string Name
		{
			[Address(RVA = "0x1AC1B10", Offset = "0x1AC1B10", Length = "0x40")]
			[Token(Token = "0x60002D1")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1AC19E0", Offset = "0x1AC19E0", Length = "0x48")]
		[Token(Token = "0x60002D5")]
		public YProperty() { }

		[Address(RVA = "0x1AC1B50", Offset = "0x1AC1B50", Length = "0x8")]
		[Token(Token = "0x60002D2")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1AC1B10", Offset = "0x1AC1B10", Length = "0x40")]
		[Token(Token = "0x60002D1")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1AC1B58", Offset = "0x1AC1B58", Length = "0x8")]
		[Token(Token = "0x60002D3")]
		public virtual float GetValue(ref Rect container) { }

		[Address(RVA = "0x1AC1B60", Offset = "0x1AC1B60", Length = "0x8")]
		[Token(Token = "0x60002D4")]
		public virtual void SetValue(ref Rect container, float value) { }

	}


	[Address(RVA = "0x1AC0840", Offset = "0x1AC0840", Length = "0x168")]
	[Token(Token = "0x60002CB")]
	public RectPropertyBag() { }

}

