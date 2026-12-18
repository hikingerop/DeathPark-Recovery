namespace UnityEngine.UIElements;

[Token(Token = "0x2000240")]
public struct StylePropertyNameCollection : IEnumerable<StylePropertyName>, IEnumerable
{
	[Token(Token = "0x2000241")]
	internal struct Enumerator : IEnumerator<StylePropertyName>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40008F0")]
		private Enumerator<StylePropertyName> m_Enumerator; //Field offset: 0x0

		[Token(Token = "0x170002E4")]
		public override StylePropertyName Current
		{
			[Address(RVA = "0x1C93468", Offset = "0x1C93468", Length = "0xC0")]
			[Token(Token = "0x6000FC8")]
			 get { } //Length: 192
		}

		[Token(Token = "0x170002E5")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0x1C93528", Offset = "0x1C93528", Length = "0x64")]
			[Token(Token = "0x6000FC9")]
			private get { } //Length: 100
		}

		[Address(RVA = "0x1C93354", Offset = "0x1C93354", Length = "0xC")]
		[Token(Token = "0x6000FC6")]
		internal Enumerator(Enumerator<StylePropertyName> enumerator) { }

		[Address(RVA = "0x1C93590", Offset = "0x1C93590", Length = "0x48")]
		[Token(Token = "0x6000FCB")]
		public override void Dispose() { }

		[Address(RVA = "0x1C93468", Offset = "0x1C93468", Length = "0xC0")]
		[Token(Token = "0x6000FC8")]
		public override StylePropertyName get_Current() { }

		[Address(RVA = "0x1C93420", Offset = "0x1C93420", Length = "0x48")]
		[Token(Token = "0x6000FC7")]
		public override bool MoveNext() { }

		[Address(RVA = "0x1C9358C", Offset = "0x1C9358C", Length = "0x4")]
		[Token(Token = "0x6000FCA")]
		public override void Reset() { }

		[Address(RVA = "0x1C93528", Offset = "0x1C93528", Length = "0x64")]
		[Token(Token = "0x6000FC9")]
		private override object System.Collections.IEnumerator.get_Current() { }

	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40008EF")]
	internal List<StylePropertyName> propertiesList; //Field offset: 0x0

	[Address(RVA = "0x1C932D8", Offset = "0x1C932D8", Length = "0x8")]
	[Token(Token = "0x6000FC2")]
	internal StylePropertyNameCollection(List<StylePropertyName> list) { }

	[Address(RVA = "0x1C932E0", Offset = "0x1C932E0", Length = "0x74")]
	[Token(Token = "0x6000FC3")]
	public Enumerator GetEnumerator() { }

	[Address(RVA = "0x1C93360", Offset = "0x1C93360", Length = "0x60")]
	[Token(Token = "0x6000FC4")]
	private override IEnumerator<StylePropertyName> System.Collections.Generic.IEnumerable<UnityEngine.UIElements.StylePropertyName>.GetEnumerator() { }

	[Address(RVA = "0x1C933C0", Offset = "0x1C933C0", Length = "0x60")]
	[Token(Token = "0x6000FC5")]
	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

