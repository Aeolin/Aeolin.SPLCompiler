using SPLCompiler.Lib.Parser.SyntaxTree;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace SPLCompiler.Lib.Parser.SLRParser
{
	public abstract record Action(IReadOnlyList<Symbol> Symbols);
	public record GotoAction(int NextState, IReadOnlyList<Symbol> Symbols) : Action(Symbols)
	{
		public GotoAction(int nextState, params Symbol[] symbols) : this(nextState, (IReadOnlyList<Symbol>)symbols)
		{
			NextState = nextState;
		}
	}

	public record ShiftAction(int NextState, IReadOnlyList<Symbol> Symbols) : Action(Symbols)
	{
		public ShiftAction(int nextState, params Symbol[] symbols) : this(nextState, (IReadOnlyList<Symbol>)symbols)
		{
			NextState = nextState;
		}
	}
	public record ReduceAction(IReadOnlyList<Symbol> Symbols, Func<IEnumerable<TokenOrNode>, Node> ReduceFunction) : Action(Symbols)
	{
		public ReduceAction(Func<IEnumerable<TokenOrNode>, Node> reduceFunction, params Symbol[] symbols) : this(symbols, reduceFunction)
		{
			ReduceFunction = reduceFunction;
		}
	}

	public record ActionList(IReadOnlyList<Action> Actions)
	{

		public ActionList(params Action[] actions) : this((IReadOnlyList<Action>)actions)
		{
		}

		public bool TryGetMatchingAction(IEnumerable<TokenOrNode> stack, [NotNullWhen(true)] out Action? action)
		{
			for (int i = 0; i < Actions.Count; i++)
			{
				action = Actions[i];
				if (action.Symbols.Zip(stack.Take(action.Symbols.Count)).All(pair => pair.First.Equals(pair.Second)))
					return true;
			}

			action = null;
			return false;
		}

		public static implicit operator ActionList(Action action) => new ActionList(new[] { action });
		public static implicit operator ActionList(List<Action> actions) => new ActionList(actions.ToArray());
	}

	public class SymbolTable : Dictionary<int, ActionList>
	{
		public int InitialState { get; init; }

		public SymbolTable(int initialState)
		{
			InitialState = initialState;
		}

		public bool TryGetNextAction(int currentState, IEnumerable<TokenOrNode> stack, [NotNullWhen(true)] out Action? action)
		{
			if (TryGetValue(currentState, out var actionList))
				return actionList.TryGetMatchingAction(stack, out action);

			action = null;
			return false;
		}
	}
}
