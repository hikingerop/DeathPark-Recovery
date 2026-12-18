namespace UnityEngine.TextCore.Text;

[IsReadOnly]
[Token(Token = "0x200004C")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule", "UnityEngine.IMGUIModule", "UnityEditor.GraphToolsFoundationModule"})]
internal struct RenderedText : IEquatable<RenderedText>, IEquatable<String>
{
	[Token(Token = "0x200004D")]
	internal struct Enumerator
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40002DF")]
		private readonly RenderedText m_Source; //Field offset: 0x0
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40002E0")]
		private int m_Stage; //Field offset: 0x20
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40002E1")]
		private int m_StageIndex; //Field offset: 0x24
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40002E2")]
		private char m_Current; //Field offset: 0x28

		[Token(Token = "0x1700005D")]
		public char Current
		{
			[Address(RVA = "0x1AFC56C", Offset = "0x1AFC56C", Length = "0x8")]
			[Token(Token = "0x60001ED")]
			 get { } //Length: 8
		}

		[Address(RVA = "0x1AFC224", Offset = "0x1AFC224", Length = "0x14")]
		[Token(Token = "0x60001EE")]
		public Enumerator(in RenderedText source) { }

		[Address(RVA = "0x1AFC56C", Offset = "0x1AFC56C", Length = "0x8")]
		[Token(Token = "0x60001ED")]
		public char get_Current() { }

		[Address(RVA = "0x1AFC238", Offset = "0x1AFC238", Length = "0xE4")]
		[Token(Token = "0x60001EF")]
		public bool MoveNext() { }

	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40002D9")]
	public readonly string value; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x40002DA")]
	public readonly int valueStart; //Field offset: 0x8
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x40002DB")]
	public readonly int valueLength; //Field offset: 0xC
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40002DC")]
	public readonly string suffix; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40002DD")]
	public readonly char repeat; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x40002DE")]
	public readonly int repeatCount; //Field offset: 0x1C

	[Token(Token = "0x1700005C")]
	public int CharacterCount
	{
		[Address(RVA = "0x1AFC1EC", Offset = "0x1AFC1EC", Length = "0x20")]
		[Token(Token = "0x60001E6")]
		 get { } //Length: 32
	}

	[Address(RVA = "0x1AFABE8", Offset = "0x1AFABE8", Length = "0x1C")]
	[Token(Token = "0x60001E2")]
	public RenderedText(string value) { }

	[Address(RVA = "0x1AFC1B8", Offset = "0x1AFC1B8", Length = "0x1C")]
	[Token(Token = "0x60001E3")]
	public RenderedText(string value, string suffix) { }

	[Address(RVA = "0x1AFC110", Offset = "0x1AFC110", Length = "0xA8")]
	[Token(Token = "0x60001E4")]
	public RenderedText(string value, int start, int length, string suffix = null) { }

	[Address(RVA = "0x1AFC1D4", Offset = "0x1AFC1D4", Length = "0x18")]
	[Token(Token = "0x60001E5")]
	public RenderedText(char repeat, int repeatCount, string suffix = null) { }

	[Address(RVA = "0x1AFAAB4", Offset = "0x1AFAAB4", Length = "0xE8")]
	[Token(Token = "0x60001E8")]
	public string CreateString() { }

	[Address(RVA = "0x1AFAEA0", Offset = "0x1AFAEA0", Length = "0x8C")]
	[Token(Token = "0x60001E9")]
	public override bool Equals(RenderedText other) { }

	[Address(RVA = "0x1AFC31C", Offset = "0x1AFC31C", Length = "0xDC")]
	[Token(Token = "0x60001EA")]
	public override bool Equals(string other) { }

	[Address(RVA = "0x1AFC3F8", Offset = "0x1AFC3F8", Length = "0xB8")]
	[Token(Token = "0x60001EB")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1AFC1EC", Offset = "0x1AFC1EC", Length = "0x20")]
	[Token(Token = "0x60001E6")]
	public int get_CharacterCount() { }

	[Address(RVA = "0x1AFC20C", Offset = "0x1AFC20C", Length = "0x18")]
	[Token(Token = "0x60001E7")]
	public Enumerator GetEnumerator() { }

	[Address(RVA = "0x1AFC4B0", Offset = "0x1AFC4B0", Length = "0xBC")]
	[Token(Token = "0x60001EC")]
	public virtual int GetHashCode() { }

}

