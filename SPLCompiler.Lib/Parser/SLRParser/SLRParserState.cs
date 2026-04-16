using SPLCompiler.Lib.Parser.SyntaxTree;
using System;
using System.Collections.Generic;
using System.Text;

namespace SPLCompiler.Lib.Parser.SLRParser
{
	public class SLRParserState
	{
		public int State { get; private set; }
		private readonly List<TokenOrNode> _queue;
		private int _index = 0;

		public SLRParserState(int state, IEnumerable<TokenOrNode> initialQueue)
		{
			State = state;
			_queue = initialQueue.ToList();
			_index = 0;
		}

		public int Length => _queue.Count;
		public TokenOrNode GetResult()
		{
			if(_queue.Count != 1)
				throw new InvalidOperationException("Tried to get result of a state with more than one item in the queue");
			
			return _queue[0];
		}

		public TokenOrNode Current => _queue[_index];

		public IEnumerable<TokenOrNode> GetRightSequence() => _queue.Skip(_index);

		public void Reduce(int nextState, Func<IEnumerable<TokenOrNode>, Node> reductionAction)
		{
			var leftSequence = _queue.Take(_index);
			var newNode = reductionAction(leftSequence);
			_queue.RemoveRange(0, _index);
			_queue.Insert(0, newNode);
			_index = nextState;
		}

		public void Shift(int nextState, int amount = 1)
		{
			if (_queue.Count < amount + _index)
			{
				_index += amount;
				State = nextState;
			}
			else
			{
				throw new InvalidOperationException("Tried to shift more than the queue has");
			}
		}

		internal void SetState(int nextState)
		{
			this.State = nextState;
		}
	}
}
