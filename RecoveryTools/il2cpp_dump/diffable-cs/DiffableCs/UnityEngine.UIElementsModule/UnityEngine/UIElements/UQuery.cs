namespace UnityEngine.UIElements;

[Token(Token = "0x2000476")]
public static class UQuery
{
	[Token(Token = "0x200047C")]
	public class FirstQueryMatcher : SingleQueryMatcher
	{
		[Token(Token = "0x4000F08")]
		public static readonly FirstQueryMatcher Instance; //Field offset: 0x0

		[Address(RVA = "0x1BAA860", Offset = "0x1BAA860", Length = "0x5C")]
		[Token(Token = "0x60021EC")]
		private static FirstQueryMatcher() { }

		[Address(RVA = "0x1BAA858", Offset = "0x1BAA858", Length = "0x8")]
		[Token(Token = "0x60021EB")]
		public FirstQueryMatcher() { }

		[Address(RVA = "0x1BAA804", Offset = "0x1BAA804", Length = "0x54")]
		[Token(Token = "0x60021EA")]
		public virtual SingleQueryMatcher CreateNew() { }

		[Address(RVA = "0x1BAA7F0", Offset = "0x1BAA7F0", Length = "0x14")]
		[Token(Token = "0x60021E9")]
		protected virtual bool OnRuleMatchedElement(RuleMatcher matcher, VisualElement element) { }

	}

	[Token(Token = "0x2000478")]
	public class IsOfType : IVisualPredicateWrapper
	{
		[Token(Token = "0x4000F03")]
		public static IsOfType<T> s_Instance; //Field offset: 0x0

		[Address(RVA = "0x1001F10", Offset = "0x1001F10", Length = "0xD8")]
		[Token(Token = "0x60021D9")]
		private static IsOfType`1() { }

		[Address(RVA = "0x1001F08", Offset = "0x1001F08", Length = "0x8")]
		[Token(Token = "0x60021D8")]
		public IsOfType`1() { }

		[Address(RVA = "0x1001EC0", Offset = "0x1001EC0", Length = "0x48")]
		[Token(Token = "0x60021D7")]
		public override bool Predicate(object e) { }

	}

	[Token(Token = "0x2000477")]
	public interface IVisualPredicateWrapper
	{

		[Token(Token = "0x60021D6")]
		public bool Predicate(object e) { }

	}

	[Token(Token = "0x200047B")]
	public abstract class SingleQueryMatcher : UQueryMatcher
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000F07")]
		private VisualElement <match>k__BackingField; //Field offset: 0x18

		[Token(Token = "0x1700090C")]
		public VisualElement match
		{
			[Address(RVA = "0x1BAA7A0", Offset = "0x1BAA7A0", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x60021E3")]
			 get { } //Length: 8
			[Address(RVA = "0x1BAA7A8", Offset = "0x1BAA7A8", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x60021E4")]
			 set { } //Length: 8
		}

		[Address(RVA = "0x1BAA7E8", Offset = "0x1BAA7E8", Length = "0x8")]
		[Token(Token = "0x60021E8")]
		protected SingleQueryMatcher() { }

		[Token(Token = "0x60021E7")]
		public abstract SingleQueryMatcher CreateNew() { }

		[Address(RVA = "0x1BAA7A0", Offset = "0x1BAA7A0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60021E3")]
		public VisualElement get_match() { }

		[Address(RVA = "0x1BAA7D8", Offset = "0x1BAA7D8", Length = "0x10")]
		[Token(Token = "0x60021E6")]
		public bool IsInUse() { }

		[Address(RVA = "0x1BAA7B0", Offset = "0x1BAA7B0", Length = "0x28")]
		[Token(Token = "0x60021E5")]
		public virtual void Run(VisualElement root, List<RuleMatcher> matchers) { }

		[Address(RVA = "0x1BAA7A8", Offset = "0x1BAA7A8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60021E4")]
		public void set_match(VisualElement value) { }

	}

	[Token(Token = "0x2000479")]
	public abstract class UQueryMatcher : HierarchyTraversal
	{
		[CompilerGenerated]
		[Token(Token = "0x200047A")]
		private sealed class <>c
		{
			[Token(Token = "0x4000F05")]
			public static readonly <>c <>9; //Field offset: 0x0
			[Token(Token = "0x4000F06")]
			public static Action<VisualElement, MatchResultInfo> <>9__5_0; //Field offset: 0x8

			[Address(RVA = "0x1BAA738", Offset = "0x1BAA738", Length = "0x5C")]
			[Token(Token = "0x60021E0")]
			private static <>c() { }

			[Address(RVA = "0x1BAA794", Offset = "0x1BAA794", Length = "0x8")]
			[Token(Token = "0x60021E1")]
			public <>c() { }

			[Address(RVA = "0x1BAA79C", Offset = "0x1BAA79C", Length = "0x4")]
			[Token(Token = "0x60021E2")]
			internal void <TraverseRecursive>b__5_0(VisualElement e, MatchResultInfo i) { }

		}

		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000F04")]
		internal List<RuleMatcher> m_Matchers; //Field offset: 0x10

		[Address(RVA = "0x1BAA52C", Offset = "0x1BAA52C", Length = "0x8")]
		[Token(Token = "0x60021DA")]
		protected UQueryMatcher() { }

		[Address(RVA = "0x1BAA544", Offset = "0x1BAA544", Length = "0x4")]
		[Token(Token = "0x60021DD")]
		private static void NoProcessResult(VisualElement e, MatchResultInfo i) { }

		[Address(RVA = "0x1BAA53C", Offset = "0x1BAA53C", Length = "0x8")]
		[Token(Token = "0x60021DC")]
		protected override bool OnRuleMatchedElement(RuleMatcher matcher, VisualElement element) { }

		[Address(RVA = "0x1BAA724", Offset = "0x1BAA724", Length = "0x14")]
		[Token(Token = "0x60021DF")]
		public override void Run(VisualElement root, List<RuleMatcher> matchers) { }

		[Address(RVA = "0x1BAA534", Offset = "0x1BAA534", Length = "0x8")]
		[Token(Token = "0x60021DB")]
		public virtual void Traverse(VisualElement element) { }

		[Address(RVA = "0x1BAA548", Offset = "0x1BAA548", Length = "0x1DC")]
		[Token(Token = "0x60021DE")]
		public virtual void TraverseRecursive(VisualElement element, int depth) { }

	}


}

