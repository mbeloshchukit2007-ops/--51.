using System;
using System.Collections.Generic;

namespace SyncArrayPartitioner.Core
{
    /// <summary>
    /// Забезпечує потокобезпечний розподіл елементів вихідного масиву
    /// на списки парних та непарних чисел.
    /// </summary>
    public sealed class ArrayDistributor
    {
        private readonly int[] _source;
        private readonly List<int> _evenTarget;
        private readonly List<int> _oddTarget;

        private int _nextIndex;

        private readonly object _indexGate = new();
        private readonly object _evenGate  = new();
        private readonly object _oddGate   = new();

        public int ProcessedCount => _nextIndex;

        public ArrayDistributor(int[] source, List<int> evenTarget, List<int> oddTarget)
        {
            _source     = source     ?? throw new ArgumentNullException(nameof(source));
            _evenTarget = evenTarget ?? throw new ArgumentNullException(nameof(evenTarget));
            _oddTarget  = oddTarget  ?? throw new ArgumentNullException(nameof(oddTarget));
        }

        /// <summary>
        /// Робочий цикл одного потоку: бере наступний елемент,
        /// визначає парність і додає у відповідний список під блокуванням.
        /// </summary>
        public void RunWorker()
        {
            while (TryTakeNext(out int value))
            {
                if ((value & 1) == 0)
                {
                    lock (_evenGate)
                    {
                        _evenTarget.Add(value);
                    }
                }
                else
                {
                    lock (_oddGate)
                    {
                        _oddTarget.Add(value);
                    }
                }
            }
        }

        private bool TryTakeNext(out int value)
        {
            lock (_indexGate)
            {
                if (_nextIndex >= _source.Length)
                {
                    value = 0;
                    return false;
                }

                value = _source[_nextIndex];
                _nextIndex++;
                return true;
            }
        }
    }
}
