namespace Unity.Properties.Internal;

[Token(Token = "0x2000098")]
internal class SystemVersionPropertyBag : ContainerPropertyBag<Version>
{
	[Token(Token = "0x200009B")]
	private class BuildProperty : Property<Version, Int32>
	{

		[Token(Token = "0x17000092")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1AC24C0", Offset = "0x1AC24C0", Length = "0x8")]
			[Token(Token = "0x6000318")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000091")]
		public virtual string Name
		{
			[Address(RVA = "0x1AC2480", Offset = "0x1AC2480", Length = "0x40")]
			[Token(Token = "0x6000317")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1AC2278", Offset = "0x1AC2278", Length = "0xA0")]
		[Token(Token = "0x6000316")]
		public BuildProperty() { }

		[Address(RVA = "0x1AC24C0", Offset = "0x1AC24C0", Length = "0x8")]
		[Token(Token = "0x6000318")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1AC2480", Offset = "0x1AC2480", Length = "0x40")]
		[Token(Token = "0x6000317")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1AC24C8", Offset = "0x1AC24C8", Length = "0x18")]
		[Token(Token = "0x6000319")]
		public virtual int GetValue(ref Version container) { }

		[Address(RVA = "0x1AC24E0", Offset = "0x1AC24E0", Length = "0x4")]
		[Token(Token = "0x600031A")]
		public virtual void SetValue(ref Version container, int value) { }

	}

	[Token(Token = "0x2000099")]
	private class MajorProperty : Property<Version, Int32>
	{

		[Token(Token = "0x1700008E")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1AC23F8", Offset = "0x1AC23F8", Length = "0x8")]
			[Token(Token = "0x600030E")]
			 get { } //Length: 8
		}

		[Token(Token = "0x1700008D")]
		public virtual string Name
		{
			[Address(RVA = "0x1AC23B8", Offset = "0x1AC23B8", Length = "0x40")]
			[Token(Token = "0x600030D")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1AC2138", Offset = "0x1AC2138", Length = "0xA0")]
		[Token(Token = "0x600030C")]
		public MajorProperty() { }

		[Address(RVA = "0x1AC23F8", Offset = "0x1AC23F8", Length = "0x8")]
		[Token(Token = "0x600030E")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1AC23B8", Offset = "0x1AC23B8", Length = "0x40")]
		[Token(Token = "0x600030D")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1AC2400", Offset = "0x1AC2400", Length = "0x18")]
		[Token(Token = "0x600030F")]
		public virtual int GetValue(ref Version container) { }

		[Address(RVA = "0x1AC2418", Offset = "0x1AC2418", Length = "0x4")]
		[Token(Token = "0x6000310")]
		public virtual void SetValue(ref Version container, int value) { }

	}

	[Token(Token = "0x200009A")]
	private class MinorProperty : Property<Version, Int32>
	{

		[Token(Token = "0x17000090")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1AC245C", Offset = "0x1AC245C", Length = "0x8")]
			[Token(Token = "0x6000313")]
			 get { } //Length: 8
		}

		[Token(Token = "0x1700008F")]
		public virtual string Name
		{
			[Address(RVA = "0x1AC241C", Offset = "0x1AC241C", Length = "0x40")]
			[Token(Token = "0x6000312")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1AC21D8", Offset = "0x1AC21D8", Length = "0xA0")]
		[Token(Token = "0x6000311")]
		public MinorProperty() { }

		[Address(RVA = "0x1AC245C", Offset = "0x1AC245C", Length = "0x8")]
		[Token(Token = "0x6000313")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1AC241C", Offset = "0x1AC241C", Length = "0x40")]
		[Token(Token = "0x6000312")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1AC2464", Offset = "0x1AC2464", Length = "0x18")]
		[Token(Token = "0x6000314")]
		public virtual int GetValue(ref Version container) { }

		[Address(RVA = "0x1AC247C", Offset = "0x1AC247C", Length = "0x4")]
		[Token(Token = "0x6000315")]
		public virtual void SetValue(ref Version container, int value) { }

	}

	[Token(Token = "0x200009C")]
	private class RevisionProperty : Property<Version, Int32>
	{

		[Token(Token = "0x17000094")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1AC2524", Offset = "0x1AC2524", Length = "0x8")]
			[Token(Token = "0x600031D")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000093")]
		public virtual string Name
		{
			[Address(RVA = "0x1AC24E4", Offset = "0x1AC24E4", Length = "0x40")]
			[Token(Token = "0x600031C")]
			 get { } //Length: 64
		}

		[Address(RVA = "0x1AC2318", Offset = "0x1AC2318", Length = "0xA0")]
		[Token(Token = "0x600031B")]
		public RevisionProperty() { }

		[Address(RVA = "0x1AC2524", Offset = "0x1AC2524", Length = "0x8")]
		[Token(Token = "0x600031D")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1AC24E4", Offset = "0x1AC24E4", Length = "0x40")]
		[Token(Token = "0x600031C")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1AC252C", Offset = "0x1AC252C", Length = "0x18")]
		[Token(Token = "0x600031E")]
		public virtual int GetValue(ref Version container) { }

		[Address(RVA = "0x1AC2544", Offset = "0x1AC2544", Length = "0x4")]
		[Token(Token = "0x600031F")]
		public virtual void SetValue(ref Version container, int value) { }

	}


	[Address(RVA = "0x1AC0CF0", Offset = "0x1AC0CF0", Length = "0x168")]
	[Token(Token = "0x600030B")]
	public SystemVersionPropertyBag() { }

}

