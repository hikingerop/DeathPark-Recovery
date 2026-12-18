namespace Unity.Properties.Internal;

[Token(Token = "0x200008D")]
internal class RectIntPropertyBag : ContainerPropertyBag<RectInt>
{
	[Token(Token = "0x2000091")]
	private class HeightProperty : Property<RectInt, Int32>
	{

		[Token(Token = "0x17000084")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1AC1E80", Offset = "0x1AC1E80", Length = "0x8")]
			[Token(Token = "0x60002F1")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000083")]
		public virtual string Name
		{
			[Address(RVA = "0x1AC1E40", Offset = "0x1AC1E40", Length = "0x40")]
			[Token(Token = "0x60002F0")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1AC1CF0", Offset = "0x1AC1CF0", Length = "0x48")]
		[Token(Token = "0x60002F4")]
		public HeightProperty() { }

		[Address(RVA = "0x1AC1E80", Offset = "0x1AC1E80", Length = "0x8")]
		[Token(Token = "0x60002F1")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1AC1E40", Offset = "0x1AC1E40", Length = "0x40")]
		[Token(Token = "0x60002F0")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1AC1E88", Offset = "0x1AC1E88", Length = "0x8")]
		[Token(Token = "0x60002F2")]
		public virtual int GetValue(ref RectInt container) { }

		[Address(RVA = "0x1AC1E90", Offset = "0x1AC1E90", Length = "0x8")]
		[Token(Token = "0x60002F3")]
		public virtual void SetValue(ref RectInt container, int value) { }

	}

	[Token(Token = "0x2000090")]
	private class WidthProperty : Property<RectInt, Int32>
	{

		[Token(Token = "0x17000082")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1AC1E28", Offset = "0x1AC1E28", Length = "0x8")]
			[Token(Token = "0x60002EC")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000081")]
		public virtual string Name
		{
			[Address(RVA = "0x1AC1DE8", Offset = "0x1AC1DE8", Length = "0x40")]
			[Token(Token = "0x60002EB")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1AC1CA8", Offset = "0x1AC1CA8", Length = "0x48")]
		[Token(Token = "0x60002EF")]
		public WidthProperty() { }

		[Address(RVA = "0x1AC1E28", Offset = "0x1AC1E28", Length = "0x8")]
		[Token(Token = "0x60002EC")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1AC1DE8", Offset = "0x1AC1DE8", Length = "0x40")]
		[Token(Token = "0x60002EB")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1AC1E30", Offset = "0x1AC1E30", Length = "0x8")]
		[Token(Token = "0x60002ED")]
		public virtual int GetValue(ref RectInt container) { }

		[Address(RVA = "0x1AC1E38", Offset = "0x1AC1E38", Length = "0x8")]
		[Token(Token = "0x60002EE")]
		public virtual void SetValue(ref RectInt container, int value) { }

	}

	[Token(Token = "0x200008E")]
	private class XProperty : Property<RectInt, Int32>
	{

		[Token(Token = "0x1700007E")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1AC1D78", Offset = "0x1AC1D78", Length = "0x8")]
			[Token(Token = "0x60002E2")]
			 get { } //Length: 8
		}

		[Token(Token = "0x1700007D")]
		public virtual string Name
		{
			[Address(RVA = "0x1AC1D38", Offset = "0x1AC1D38", Length = "0x40")]
			[Token(Token = "0x60002E1")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1AC1C18", Offset = "0x1AC1C18", Length = "0x48")]
		[Token(Token = "0x60002E5")]
		public XProperty() { }

		[Address(RVA = "0x1AC1D78", Offset = "0x1AC1D78", Length = "0x8")]
		[Token(Token = "0x60002E2")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1AC1D38", Offset = "0x1AC1D38", Length = "0x40")]
		[Token(Token = "0x60002E1")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1AC1D80", Offset = "0x1AC1D80", Length = "0x8")]
		[Token(Token = "0x60002E3")]
		public virtual int GetValue(ref RectInt container) { }

		[Address(RVA = "0x1AC1D88", Offset = "0x1AC1D88", Length = "0x8")]
		[Token(Token = "0x60002E4")]
		public virtual void SetValue(ref RectInt container, int value) { }

	}

	[Token(Token = "0x200008F")]
	private class YProperty : Property<RectInt, Int32>
	{

		[Token(Token = "0x17000080")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1AC1DD0", Offset = "0x1AC1DD0", Length = "0x8")]
			[Token(Token = "0x60002E7")]
			 get { } //Length: 8
		}

		[Token(Token = "0x1700007F")]
		public virtual string Name
		{
			[Address(RVA = "0x1AC1D90", Offset = "0x1AC1D90", Length = "0x40")]
			[Token(Token = "0x60002E6")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1AC1C60", Offset = "0x1AC1C60", Length = "0x48")]
		[Token(Token = "0x60002EA")]
		public YProperty() { }

		[Address(RVA = "0x1AC1DD0", Offset = "0x1AC1DD0", Length = "0x8")]
		[Token(Token = "0x60002E7")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1AC1D90", Offset = "0x1AC1D90", Length = "0x40")]
		[Token(Token = "0x60002E6")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1AC1DD8", Offset = "0x1AC1DD8", Length = "0x8")]
		[Token(Token = "0x60002E8")]
		public virtual int GetValue(ref RectInt container) { }

		[Address(RVA = "0x1AC1DE0", Offset = "0x1AC1DE0", Length = "0x8")]
		[Token(Token = "0x60002E9")]
		public virtual void SetValue(ref RectInt container, int value) { }

	}


	[Address(RVA = "0x1AC09A8", Offset = "0x1AC09A8", Length = "0x168")]
	[Token(Token = "0x60002E0")]
	public RectIntPropertyBag() { }

}

