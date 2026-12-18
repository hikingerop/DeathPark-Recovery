namespace Unity.Properties.Internal;

[Token(Token = "0x2000070")]
internal class ColorPropertyBag : ContainerPropertyBag<Color>
{
	[Token(Token = "0x2000074")]
	private class AProperty : Property<Color, Single>
	{

		[Token(Token = "0x17000058")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1AC10C0", Offset = "0x1AC10C0", Length = "0x8")]
			[Token(Token = "0x600027C")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000057")]
		public virtual string Name
		{
			[Address(RVA = "0x1AC1080", Offset = "0x1AC1080", Length = "0x40")]
			[Token(Token = "0x600027B")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1AC0F30", Offset = "0x1AC0F30", Length = "0x48")]
		[Token(Token = "0x600027F")]
		public AProperty() { }

		[Address(RVA = "0x1AC10C0", Offset = "0x1AC10C0", Length = "0x8")]
		[Token(Token = "0x600027C")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1AC1080", Offset = "0x1AC1080", Length = "0x40")]
		[Token(Token = "0x600027B")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1AC10C8", Offset = "0x1AC10C8", Length = "0x8")]
		[Token(Token = "0x600027D")]
		public virtual float GetValue(ref Color container) { }

		[Address(RVA = "0x1AC10D0", Offset = "0x1AC10D0", Length = "0x8")]
		[Token(Token = "0x600027E")]
		public virtual void SetValue(ref Color container, float value) { }

	}

	[Token(Token = "0x2000073")]
	private class BProperty : Property<Color, Single>
	{

		[Token(Token = "0x17000056")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1AC1068", Offset = "0x1AC1068", Length = "0x8")]
			[Token(Token = "0x6000277")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000055")]
		public virtual string Name
		{
			[Address(RVA = "0x1AC1028", Offset = "0x1AC1028", Length = "0x40")]
			[Token(Token = "0x6000276")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1AC0EE8", Offset = "0x1AC0EE8", Length = "0x48")]
		[Token(Token = "0x600027A")]
		public BProperty() { }

		[Address(RVA = "0x1AC1068", Offset = "0x1AC1068", Length = "0x8")]
		[Token(Token = "0x6000277")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1AC1028", Offset = "0x1AC1028", Length = "0x40")]
		[Token(Token = "0x6000276")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1AC1070", Offset = "0x1AC1070", Length = "0x8")]
		[Token(Token = "0x6000278")]
		public virtual float GetValue(ref Color container) { }

		[Address(RVA = "0x1AC1078", Offset = "0x1AC1078", Length = "0x8")]
		[Token(Token = "0x6000279")]
		public virtual void SetValue(ref Color container, float value) { }

	}

	[Token(Token = "0x2000072")]
	private class GProperty : Property<Color, Single>
	{

		[Token(Token = "0x17000054")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1AC1010", Offset = "0x1AC1010", Length = "0x8")]
			[Token(Token = "0x6000272")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000053")]
		public virtual string Name
		{
			[Address(RVA = "0x1AC0FD0", Offset = "0x1AC0FD0", Length = "0x40")]
			[Token(Token = "0x6000271")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1AC0EA0", Offset = "0x1AC0EA0", Length = "0x48")]
		[Token(Token = "0x6000275")]
		public GProperty() { }

		[Address(RVA = "0x1AC1010", Offset = "0x1AC1010", Length = "0x8")]
		[Token(Token = "0x6000272")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1AC0FD0", Offset = "0x1AC0FD0", Length = "0x40")]
		[Token(Token = "0x6000271")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1AC1018", Offset = "0x1AC1018", Length = "0x8")]
		[Token(Token = "0x6000273")]
		public virtual float GetValue(ref Color container) { }

		[Address(RVA = "0x1AC1020", Offset = "0x1AC1020", Length = "0x8")]
		[Token(Token = "0x6000274")]
		public virtual void SetValue(ref Color container, float value) { }

	}

	[Token(Token = "0x2000071")]
	private class RProperty : Property<Color, Single>
	{

		[Token(Token = "0x17000052")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1AC0FB8", Offset = "0x1AC0FB8", Length = "0x8")]
			[Token(Token = "0x600026D")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000051")]
		public virtual string Name
		{
			[Address(RVA = "0x1AC0F78", Offset = "0x1AC0F78", Length = "0x40")]
			[Token(Token = "0x600026C")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1AC0E58", Offset = "0x1AC0E58", Length = "0x48")]
		[Token(Token = "0x6000270")]
		public RProperty() { }

		[Address(RVA = "0x1AC0FB8", Offset = "0x1AC0FB8", Length = "0x8")]
		[Token(Token = "0x600026D")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1AC0F78", Offset = "0x1AC0F78", Length = "0x40")]
		[Token(Token = "0x600026C")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1AC0FC0", Offset = "0x1AC0FC0", Length = "0x8")]
		[Token(Token = "0x600026E")]
		public virtual float GetValue(ref Color container) { }

		[Address(RVA = "0x1AC0FC8", Offset = "0x1AC0FC8", Length = "0x8")]
		[Token(Token = "0x600026F")]
		public virtual void SetValue(ref Color container, float value) { }

	}


	[Address(RVA = "0x1AC0138", Offset = "0x1AC0138", Length = "0x168")]
	[Token(Token = "0x600026B")]
	public ColorPropertyBag() { }

}

