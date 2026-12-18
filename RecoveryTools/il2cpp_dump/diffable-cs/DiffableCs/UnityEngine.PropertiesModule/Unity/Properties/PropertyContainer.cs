namespace Unity.Properties;

[Token(Token = "0x2000004")]
public static class PropertyContainer
{
	[Token(Token = "0x2000005")]
	private class GetPropertyVisitor : PathVisitor
	{
		[CompilerGenerated]
		[Token(Token = "0x2000006")]
		private sealed class <>c
		{
			[Token(Token = "0x4000009")]
			public static readonly <>c <>9; //Field offset: 0x0

			[Address(RVA = "0x1AACEF8", Offset = "0x1AACEF8", Length = "0x5C")]
			[Token(Token = "0x600000D")]
			private static <>c() { }

			[Address(RVA = "0x1AACF54", Offset = "0x1AACF54", Length = "0x8")]
			[Token(Token = "0x600000E")]
			public <>c() { }

			[Address(RVA = "0x1AACF5C", Offset = "0x1AACF5C", Length = "0x54")]
			[Token(Token = "0x600000F")]
			internal GetPropertyVisitor <.cctor>b__5_0() { }

			[Address(RVA = "0x1AACFB0", Offset = "0x1AACFB0", Length = "0x20")]
			[Token(Token = "0x6000010")]
			internal void <.cctor>b__5_1(GetPropertyVisitor v) { }

		}

		[Token(Token = "0x4000007")]
		public static readonly ObjectPool<GetPropertyVisitor> Pool; //Field offset: 0x0
		[FieldOffset(Offset = "0xB8")]
		[Token(Token = "0x4000008")]
		public IProperty Property; //Field offset: 0xB8

		[Address(RVA = "0x1AACD70", Offset = "0x1AACD70", Length = "0x188")]
		[Token(Token = "0x600000C")]
		private static GetPropertyVisitor() { }

		[Address(RVA = "0x1AACD60", Offset = "0x1AACD60", Length = "0x8")]
		[Token(Token = "0x600000B")]
		public GetPropertyVisitor() { }

		[Address(RVA = "0x1AACD00", Offset = "0x1AACD00", Length = "0x34")]
		[Token(Token = "0x6000009")]
		public virtual void Reset() { }

		[Address(RVA = "0xF6255C", Offset = "0xF6255C", Length = "0x8")]
		[Token(Token = "0x600000A")]
		protected virtual void VisitPath(Property<TContainer, TValue> property, ref TContainer container, ref TValue value) { }

	}

	[Token(Token = "0x2000007")]
	private class GetValueVisitor : PathVisitor
	{
		[CompilerGenerated]
		[Token(Token = "0x2000008")]
		private sealed class <>c
		{
			[Token(Token = "0x400000C")]
			public static readonly <>c<TSrcValue> <>9; //Field offset: 0x0

			[Address(RVA = "0xF68454", Offset = "0xF68454", Length = "0xD8")]
			[Token(Token = "0x6000015")]
			private static <>c() { }

			[Address(RVA = "0xF6852C", Offset = "0xF6852C", Length = "0x8")]
			[Token(Token = "0x6000016")]
			public <>c() { }

			[Address(RVA = "0xF68534", Offset = "0xF68534", Length = "0x48")]
			[Token(Token = "0x6000017")]
			internal GetValueVisitor<TSrcValue> <.cctor>b__5_0() { }

			[Address(RVA = "0xF6857C", Offset = "0xF6857C", Length = "0x20")]
			[Token(Token = "0x6000018")]
			internal void <.cctor>b__5_1(GetValueVisitor<TSrcValue> v) { }

		}

		[Token(Token = "0x400000A")]
		public static readonly ObjectPool<GetValueVisitor`1<TSrcValue>> Pool; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400000B")]
		public TSrcValue Value; //Field offset: 0x0

		[Address(RVA = "0xFF3488", Offset = "0xFF3488", Length = "0x2DC")]
		[Token(Token = "0x6000014")]
		private static GetValueVisitor`1() { }

		[Address(RVA = "0xFF3480", Offset = "0xFF3480", Length = "0x8")]
		[Token(Token = "0x6000013")]
		public GetValueVisitor`1() { }

		[Address(RVA = "0xFF3414", Offset = "0xFF3414", Length = "0x6C")]
		[Token(Token = "0x6000011")]
		public virtual void Reset() { }

		[Address(RVA = "0xEEC8E4", Offset = "0xEEC8E4", Length = "0xA0")]
		[Token(Token = "0x6000012")]
		protected virtual void VisitPath(Property<TContainer, TValue> property, ref TContainer container, ref TValue value) { }

	}


	[Address(RVA = "0xF4A4A0", Offset = "0xF4A4A0", Length = "0x2BC")]
	[Token(Token = "0x6000002")]
	public static void Accept(IPropertyBagVisitor visitor, ref TContainer container, VisitParameters parameters = null) { }

	[Address(RVA = "0xF4A75C", Offset = "0xF4A75C", Length = "0x58")]
	[Token(Token = "0x6000003")]
	public static bool TryAccept(IPropertyBagVisitor visitor, ref TContainer container, VisitParameters parameters = null) { }

	[Address(RVA = "0xF4A7B4", Offset = "0xF4A7B4", Length = "0x66C")]
	[Token(Token = "0x6000004")]
	public static bool TryAccept(IPropertyBagVisitor visitor, ref TContainer container, out VisitReturnCode returnCode, VisitParameters parameters = null) { }

	[Address(RVA = "0xF4AE20", Offset = "0xF4AE20", Length = "0x60")]
	[Token(Token = "0x6000005")]
	public static bool TryGetProperty(ref TContainer container, in PropertyPath path, out IProperty property) { }

	[Address(RVA = "0xF4AE80", Offset = "0xF4AE80", Length = "0x184")]
	[Token(Token = "0x6000006")]
	public static bool TryGetProperty(ref TContainer container, in PropertyPath path, out IProperty property, out VisitReturnCode returnCode) { }

	[Address(RVA = "0xF4B004", Offset = "0xF4B004", Length = "0x88")]
	[Token(Token = "0x6000007")]
	public static bool TryGetValue(ref TContainer container, string name, out TValue value) { }

	[Address(RVA = "0xF4B08C", Offset = "0xF4B08C", Length = "0x208")]
	[Token(Token = "0x6000008")]
	public static bool TryGetValue(ref TContainer container, in PropertyPath path, out TValue value, out VisitReturnCode returnCode) { }

}

