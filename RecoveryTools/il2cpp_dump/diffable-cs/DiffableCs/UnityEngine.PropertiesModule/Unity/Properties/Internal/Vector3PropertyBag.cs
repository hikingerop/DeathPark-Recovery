namespace Unity.Properties.Internal;

[Token(Token = "0x2000078")]
internal class Vector3PropertyBag : ContainerPropertyBag<Vector3>
{
	[Token(Token = "0x2000079")]
	private class XProperty : Property<Vector3, Single>
	{

		[Token(Token = "0x1700005E")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1AC1330", Offset = "0x1AC1330", Length = "0x8")]
			[Token(Token = "0x600028D")]
			 get { } //Length: 8
		}

		[Token(Token = "0x1700005D")]
		public virtual string Name
		{
			[Address(RVA = "0x1AC12F0", Offset = "0x1AC12F0", Length = "0x40")]
			[Token(Token = "0x600028C")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1AC1218", Offset = "0x1AC1218", Length = "0x48")]
		[Token(Token = "0x6000290")]
		public XProperty() { }

		[Address(RVA = "0x1AC1330", Offset = "0x1AC1330", Length = "0x8")]
		[Token(Token = "0x600028D")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1AC12F0", Offset = "0x1AC12F0", Length = "0x40")]
		[Token(Token = "0x600028C")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1AC1338", Offset = "0x1AC1338", Length = "0x8")]
		[Token(Token = "0x600028E")]
		public virtual float GetValue(ref Vector3 container) { }

		[Address(RVA = "0x1AC1340", Offset = "0x1AC1340", Length = "0x8")]
		[Token(Token = "0x600028F")]
		public virtual void SetValue(ref Vector3 container, float value) { }

	}

	[Token(Token = "0x200007A")]
	private class YProperty : Property<Vector3, Single>
	{

		[Token(Token = "0x17000060")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1AC1388", Offset = "0x1AC1388", Length = "0x8")]
			[Token(Token = "0x6000292")]
			 get { } //Length: 8
		}

		[Token(Token = "0x1700005F")]
		public virtual string Name
		{
			[Address(RVA = "0x1AC1348", Offset = "0x1AC1348", Length = "0x40")]
			[Token(Token = "0x6000291")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1AC1260", Offset = "0x1AC1260", Length = "0x48")]
		[Token(Token = "0x6000295")]
		public YProperty() { }

		[Address(RVA = "0x1AC1388", Offset = "0x1AC1388", Length = "0x8")]
		[Token(Token = "0x6000292")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1AC1348", Offset = "0x1AC1348", Length = "0x40")]
		[Token(Token = "0x6000291")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1AC1390", Offset = "0x1AC1390", Length = "0x8")]
		[Token(Token = "0x6000293")]
		public virtual float GetValue(ref Vector3 container) { }

		[Address(RVA = "0x1AC1398", Offset = "0x1AC1398", Length = "0x8")]
		[Token(Token = "0x6000294")]
		public virtual void SetValue(ref Vector3 container, float value) { }

	}

	[Token(Token = "0x200007B")]
	private class ZProperty : Property<Vector3, Single>
	{

		[Token(Token = "0x17000062")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1AC13E0", Offset = "0x1AC13E0", Length = "0x8")]
			[Token(Token = "0x6000297")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000061")]
		public virtual string Name
		{
			[Address(RVA = "0x1AC13A0", Offset = "0x1AC13A0", Length = "0x40")]
			[Token(Token = "0x6000296")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1AC12A8", Offset = "0x1AC12A8", Length = "0x48")]
		[Token(Token = "0x600029A")]
		public ZProperty() { }

		[Address(RVA = "0x1AC13E0", Offset = "0x1AC13E0", Length = "0x8")]
		[Token(Token = "0x6000297")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1AC13A0", Offset = "0x1AC13A0", Length = "0x40")]
		[Token(Token = "0x6000296")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1AC13E8", Offset = "0x1AC13E8", Length = "0x8")]
		[Token(Token = "0x6000298")]
		public virtual float GetValue(ref Vector3 container) { }

		[Address(RVA = "0x1AC13F0", Offset = "0x1AC13F0", Length = "0x8")]
		[Token(Token = "0x6000299")]
		public virtual void SetValue(ref Vector3 container, float value) { }

	}


	[Address(RVA = "0x1AC0390", Offset = "0x1AC0390", Length = "0x12C")]
	[Token(Token = "0x600028B")]
	public Vector3PropertyBag() { }

}

