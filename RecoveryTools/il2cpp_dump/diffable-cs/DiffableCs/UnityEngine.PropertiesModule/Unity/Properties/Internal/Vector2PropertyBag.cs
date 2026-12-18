namespace Unity.Properties.Internal;

[Token(Token = "0x2000075")]
internal class Vector2PropertyBag : ContainerPropertyBag<Vector2>
{
	[Token(Token = "0x2000076")]
	private class XProperty : Property<Vector2, Single>
	{

		[Token(Token = "0x1700005A")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1AC11A8", Offset = "0x1AC11A8", Length = "0x8")]
			[Token(Token = "0x6000282")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000059")]
		public virtual string Name
		{
			[Address(RVA = "0x1AC1168", Offset = "0x1AC1168", Length = "0x40")]
			[Token(Token = "0x6000281")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1AC10D8", Offset = "0x1AC10D8", Length = "0x48")]
		[Token(Token = "0x6000285")]
		public XProperty() { }

		[Address(RVA = "0x1AC11A8", Offset = "0x1AC11A8", Length = "0x8")]
		[Token(Token = "0x6000282")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1AC1168", Offset = "0x1AC1168", Length = "0x40")]
		[Token(Token = "0x6000281")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1AC11B0", Offset = "0x1AC11B0", Length = "0x8")]
		[Token(Token = "0x6000283")]
		public virtual float GetValue(ref Vector2 container) { }

		[Address(RVA = "0x1AC11B8", Offset = "0x1AC11B8", Length = "0x8")]
		[Token(Token = "0x6000284")]
		public virtual void SetValue(ref Vector2 container, float value) { }

	}

	[Token(Token = "0x2000077")]
	private class YProperty : Property<Vector2, Single>
	{

		[Token(Token = "0x1700005C")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1AC1200", Offset = "0x1AC1200", Length = "0x8")]
			[Token(Token = "0x6000287")]
			 get { } //Length: 8
		}

		[Token(Token = "0x1700005B")]
		public virtual string Name
		{
			[Address(RVA = "0x1AC11C0", Offset = "0x1AC11C0", Length = "0x40")]
			[Token(Token = "0x6000286")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1AC1120", Offset = "0x1AC1120", Length = "0x48")]
		[Token(Token = "0x600028A")]
		public YProperty() { }

		[Address(RVA = "0x1AC1200", Offset = "0x1AC1200", Length = "0x8")]
		[Token(Token = "0x6000287")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1AC11C0", Offset = "0x1AC11C0", Length = "0x40")]
		[Token(Token = "0x6000286")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1AC1208", Offset = "0x1AC1208", Length = "0x8")]
		[Token(Token = "0x6000288")]
		public virtual float GetValue(ref Vector2 container) { }

		[Address(RVA = "0x1AC1210", Offset = "0x1AC1210", Length = "0x8")]
		[Token(Token = "0x6000289")]
		public virtual void SetValue(ref Vector2 container, float value) { }

	}


	[Address(RVA = "0x1AC02A0", Offset = "0x1AC02A0", Length = "0xF0")]
	[Token(Token = "0x6000280")]
	public Vector2PropertyBag() { }

}

