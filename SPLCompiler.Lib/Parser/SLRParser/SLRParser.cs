using SPLCompiler.Lib.Parser.SyntaxTree;
using System;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Text;

namespace SPLCompiler.Lib.Parser.SLRParser
{
	public class SLRParser
	{
		private readonly SymbolTable _symbolTable;
		public SLRParser(SymbolTable symbolTable)
		{
			_symbolTable = symbolTable;
		}

		public TokenOrNode Parse(IEnumerable<TokenOrNode> tokens)
		{
			var state = new SLRParserState(_symbolTable.InitialState, tokens);
			while(state.Length > 1)
			{
				if (_symbolTable.TryGetNextAction(state.State, state.GetRightSequence(), out var action) == false)
					throw new InvalidOperationException("Unexpected sequence of tokens or nodes. No action found for the current state and right sequence.");

				switch (action)
				{
					case ShiftAction shiftAction:
						state.Shift(shiftAction.NextState, shiftAction.Symbols.Count);
						break;
					case ReduceAction reduceAction:
						state.Reduce(_symbolTable.InitialState, reduceAction.ReduceFunction);
						break;
					case GotoAction goToAction:
						state.SetState(goToAction.NextState);
						break;
					default:
						throw new InvalidOperationException("Invalid action type. Expected ShiftAction or ReduceAction.");
				}
			}

			return state.GetResult();
		}
	}
}
