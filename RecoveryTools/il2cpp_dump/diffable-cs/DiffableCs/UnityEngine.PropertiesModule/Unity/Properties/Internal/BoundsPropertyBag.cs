namespace Unity.Properties.Internal;

[Token(Token = "0x2000092")]
internal class BoundsPropertyBag : ContainerPropertyBag<Bounds>
{
	[Token(Token = "0x2000093")]
	private class CenterProperty : Property<Bounds, Vector3>
	{

		[Token(Token = "0x17000086")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1AC1F68", Offset = "0x1AC1F68", Length = "0x8")]
			[Token(Token = "0x60002F7")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000085")]
		public virtual string Name
		{
			[Address(RVA = "0x1AC1F28", Offset = "0x1AC1F28", Length = "0x40")]
			[Token(Token = "0x60002F6")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1AC1E98", Offset = "0x1AC1E98", Length = "0x48")]
		[Token(Token = "0x60002FA")]
		public CenterProperty() { }

		[Address(RVA = "0x1AC1F68", Offset = "0x1AC1F68", Length = "0x8")]
		[Token(Token = "0x60002F7")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1AC1F28", Offset = "0x1AC1F28", Length = "0x40")]
		[Token(Token = "0x60002F6")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1AC1F70", Offset = "0x1AC1F70", Length = "0xC")]
		[Token(Token = "0x60002F8")]
		public virtual Vector3 GetValue(ref Bounds container) { }

		[Address(RVA = "0x1AC1F7C", Offset = "0x1AC1F7C", Length = "0xC")]
		[Token(Token = "0x60002F9")]
		public virtual void SetValue(ref Bounds container, Vector3 value) { }

	}

	[Token(Token = "0x2000094")]
	private class ExtentsProperty : Property<Bounds, Vector3>
	{

		[Token(Token = "0x17000088")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1AC1FC8", Offset = "0x1AC1FC8", Length = "0x8")]
			[Token(Token = "0x60002FC")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000087")]
		public virtual string Name
		{
			[Address(RVA = "0x1AC1F88", Offset = "0x1AC1F88", Length = "0x40")]
			[Token(Token = "0x60002FB")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1AC1EE0", Offset = "0x1AC1EE0", Length = "0x48")]
		[Token(Token = "0x60002FF")]
		public ExtentsProperty() { }

		[Address(RVA = "0x1AC1FC8", Offset = "0x1AC1FC8", Length = "0x8")]
		[Token(Token = "0x60002FC")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1AC1F88", Offset = "0x1AC1F88", Length = "0x40")]
		[Token(Token = "0x60002FB")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1AC1FD0", Offset = "0x1AC1FD0", Length = "0xC")]
		[Token(Token = "0x60002FD")]
		public virtual Vector3 GetValue(ref Bounds container) { }

		[Address(RVA = "0x1AC1FDC", Offset = "0x1AC1FDC", Length = "0xC")]
		[Token(Token = "0x60002FE")]
		public virtual void SetValue(ref Bounds container, Vector3 value) { }

	}


	[Address(RVA = "0x1AC0B10", Offset = "0x1AC0B10", Length = "0xF0")]
	[Token(Token = "0x60002F5")]
	public BoundsPropertyBag() { }

}

