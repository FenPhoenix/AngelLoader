using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;

namespace AL_Common;

public static partial class Common
{
    #region Classes

    // How many times have you thought, "Gee, I wish I could just reach in and grab that backing array from
    // that List, instead of taking the senseless performance hit of having it copied to a newly allocated
    // array all the time in a ToArray() call"? Hooray!
    /// <summary>
    /// Because this list exposes its internal array and also doesn't clear said array on <see cref="ClearFast"/>,
    /// it must be used with care.
    /// <para>
    /// -Only use this with value types. Reference types will be left hanging around in the array.
    /// </para>
    /// <para>
    /// -The internal array is there so you can get at it without incurring an allocation+copy.
    ///  It can very easily become desynced with the <see cref="ListFast{T}"/> if you modify it.
    /// </para>
    /// <para>
    /// -Only use the internal array in conjunction with the <see cref="Count"/> property.
    ///  Using the <see cref="ItemsArray"/>.Length value will get the array's actual length, when what you
    ///  wanted was the list's "virtual" length. This is the same as a normal List except with a normal List
    ///  the array is private so you can't have that problem.
    /// </para>
    /// </summary>
    /// <typeparam name="T"></typeparam>
    [PublicAPI]
    public sealed class ListFast<T> : IEnumerable<T>
    {
        private const int DefaultCapacity = 4;

        public T[] ItemsArray;

        /// <summary>
        /// Properties are slow. You can set this from outside if you know what you're doing.
        /// </summary>
        public int Count;

        /// <summary>
        /// No bounds checking, so use caution!
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        public T this[int index]
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => ItemsArray[index];
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            set => ItemsArray[index] = value;
        }

        public ListFast(int capacity)
        {
            ItemsArray = new T[capacity];
        }

        public int IndexOf(T item)
        {
            return Array.IndexOf(ItemsArray, item, 0, Count);
        }

        public void RemoveAt(int index)
        {
            if ((uint)index >= (uint)Count)
            {
                ThrowHelper.ArgumentOutOfRange(nameof(index), "Out of range");
            }
            Count--;
            if (index < Count)
            {
                Array.Copy(ItemsArray, index + 1, ItemsArray, index, Count - index);
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Sort(IComparer<T> comparer) => Array.Sort(ItemsArray, 0, Count, comparer);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Add(T item)
        {
            T[] array = ItemsArray;
            int size = Count;
            if ((uint)size < (uint)array.Length)
            {
                Count = size + 1;
                array[size] = item;
            }
            else
            {
                AddWithResize(item);
            }
        }

        // Non-inline from List.Add to improve its code quality as uncommon path
        [MethodImpl(MethodImplOptions.NoInlining)]
        private void AddWithResize(T item)
        {
            Debug.Assert(Count == ItemsArray.Length);
            int size = Count;
            Grow(size + 1);
            Count = size + 1;
            ItemsArray[size] = item;
        }

        internal void Grow(int capacity)
        {
            Capacity = GetNewCapacity(capacity);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private int GetNewCapacity(int capacity)
        {
            Debug.Assert(ItemsArray.Length < capacity);

            int newCapacity = ItemsArray.Length == 0 ? DefaultCapacity : 2 * ItemsArray.Length;

            // Allow the list to grow to maximum possible capacity (~2G elements) before encountering overflow.
            // Note that this check works even when _items.Length overflowed thanks to the (uint) cast
            if ((uint)newCapacity > MaxArrayLength) newCapacity = MaxArrayLength;

            // If the computed capacity is still less than specified, set to the original argument.
            // Capacities exceeding Array.MaxLength will be surfaced as OutOfMemoryException by Array.Resize.
            if (newCapacity < capacity) newCapacity = capacity;

            return newCapacity;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void AddRange(T[] items)
        {
            int length = items.Length;
            EnsureCapacity(Count + length);
            Array.Copy(items, 0, ItemsArray, Count, length);
            Count += length;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void AddRange(ListFast<T> items)
        {
            int length = items.Count;
            EnsureCapacity(Count + length);
            Array.Copy(items.ItemsArray, 0, ItemsArray, Count, length);
            Count += length;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void AddRange(ListFast<T> items, int count)
        {
            EnsureCapacity(Count + count);
            Array.Copy(items.ItemsArray, 0, ItemsArray, Count, count);
            Count += count;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void AddFast(T item) => ItemsArray[Count++] = item;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void ClearFullAndAdd(T[] items)
        {
            ClearFull();
            AddRange(items);
        }

        public void TrimExcess()
        {
            int threshold = (int)(((double)ItemsArray.Length) * 0.9);
            if (Count < threshold)
            {
                Capacity = Count;
            }
        }

        public void InsertAtZeroFast(T item)
        {
            Array.Copy(ItemsArray, 0, ItemsArray, 1, Count);
            ItemsArray[0] = item;
            Count++;
        }

        public T? Find(Predicate<T> match)
        {
            for (int i = 0; i < Count; i++)
            {
                if (match(ItemsArray[i]))
                {
                    return ItemsArray[i];
                }
            }

            return default;
        }

        public bool Contains(T item)
        {
            if (item == null)
            {
                for (int i = 0; i < Count; i++)
                {
                    if (ItemsArray[i] == null)
                    {
                        return true;
                    }
                }

                return false;
            }

            EqualityComparer<T> equalityComparer = EqualityComparer<T>.Default;
            for (int j = 0; j < Count; j++)
            {
                if (equalityComparer.Equals(ItemsArray[j], item))
                {
                    return true;
                }
            }

            return false;
        }

        /*
        Honestly, for fixed-size value types, doing an Array.Clear() is completely unnecessary. For reference
        types, you definitely want to clear it to get rid of all the references, but for ints or chars etc., all
        a clear does is set a bunch of fixed-width values to other fixed-width values. You don't save space and
        you don't get rid of loose references, all you do is waste an alarming amount of time.
        */
        /// <summary>
        /// Just sets <see cref="Count"/> to 0. Doesn't zero out the array or do anything else whatsoever.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void ClearFast() => Count = 0;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void ClearFull()
        {
            if (Count > 0)
            {
                Array.Clear(ItemsArray, 0, Count);
                Count = 0;
            }
        }

        public int Capacity
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => ItemsArray.Length;
            set
            {
                if (value == ItemsArray.Length) return;
                if (value > 0)
                {
                    T[] objArray = new T[value];
                    if (Count > 0) Array.Copy(ItemsArray, 0, objArray, 0, Count);
                    ItemsArray = objArray;
                    if (ItemsArray.Length < Count) Count = ItemsArray.Length;
                }
                else
                {
                    ItemsArray = Array.Empty<T>();
                    Count = 0;
                }
            }
        }

        public void CopyTo(T[] array)
        {
            CopyTo(array, 0);
        }

        public void CopyTo(T[] array, int arrayIndex)
        {
            Array.Copy(ItemsArray, 0, array, arrayIndex, Count);
        }

        public void HardReset(int capacity)
        {
            ClearFast();
            Capacity = capacity;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void SetRecycleState(int count, int maxEntriesBeforeCapacityReset = 25_000)
        {
            if (ItemsArray.Length > maxEntriesBeforeCapacityReset)
            {
                Capacity = 0;
            }

            Count = count;

            if (ItemsArray.Length < Count)
            {
                T[] objArray = new T[Count];
                if (Count > 0) Array.Copy(ItemsArray, 0, objArray, 0, ItemsArray.Length);
                ItemsArray = objArray;
                if (ItemsArray.Length < Count) Count = ItemsArray.Length;
            }
        }

        public void EnsureCapacity(int capacity)
        {
            if (ItemsArray.Length < capacity)
            {
                Grow(capacity);
            }
        }

        public ListFast<T> ClearedAndWithCapacityAtLeast(int capacity)
        {
            EnsureCapacity(capacity);
            ClearFast();
            return this;
        }

        public void ClearFastAndEnsureCapacity(int capacity)
        {
            EnsureCapacity(capacity);
            ClearFast();
        }

        private Enumerator? _enumerator;

        public IEnumerator<T> GetEnumerator()
        {
            if (_enumerator == null)
            {
                _enumerator = new Enumerator(this);
            }
            else
            {
                _enumerator.Reset();
            }

            return _enumerator;
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        public sealed class Enumerator : IEnumerator<T>
        {
            private readonly ListFast<T> _list;
            private int _index;
            private T _current;

            internal Enumerator(ListFast<T> list)
            {
                _list = list;
                _index = 0;
                _current = default!;
            }

            public void Dispose()
            {
            }

            public bool MoveNext()
            {
                ListFast<T> localList = _list;

                if ((uint)_index < (uint)localList.Count)
                {
                    _current = localList.ItemsArray[_index];
                    _index++;
                    return true;
                }
                return MoveNextRare();
            }

            private bool MoveNextRare()
            {
                _index = _list.Count + 1;
                _current = default!;
                return false;
            }

            public T Current => _current;

            object IEnumerator.Current
            {
                get
                {
                    if (_index == 0 || _index == _list.Count + 1)
                    {
                        ThrowHelper.ThrowInvalidOperationException(SR.InvalidOperation_EnumOpCantHappen);
                    }
                    return _current!;
                }
            }

            public void Reset()
            {
                _index = 0;
                _current = default!;
            }
        }
    }

    // Licensed to the .NET Foundation under one or more agreements.
    // The .NET Foundation licenses this file to you under the MIT license.

    public sealed class StackFast<T>
    {
        private T[] _array;
        public int Count;

        private const int DefaultCapacity = 4;

        public StackFast(int capacity) => _array = new T[capacity];

        /// <summary>
        /// Gets the total numbers of elements the internal data structure can hold without resizing.
        /// </summary>
        public int Capacity => _array.Length;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void ClearFast() => Count = 0;

        public T Peek()
        {
            int size = Count - 1;
            T[] array = _array;

            if ((uint)size >= (uint)array.Length)
            {
                ThrowForEmptyStack();
            }

            return array[size];
        }

        public bool TryPeek([MaybeNullWhen(false)] out T result)
        {
            int size = Count - 1;
            T[] array = _array;

            if ((uint)size >= (uint)array.Length)
            {
                result = default!;
                return false;
            }
            result = array[size];
            return true;
        }

        public T Pop()
        {
            int size = Count - 1;
            T[] array = _array;

            // if (_size == 0) is equivalent to if (size == -1), and this case
            // is covered with (uint)size, thus allowing bounds check elimination
            // https://github.com/dotnet/coreclr/pull/9773
            if ((uint)size >= (uint)array.Length)
            {
                ThrowForEmptyStack();
            }

            Count = size;
            T item = array[size];

            return item;
        }

        public bool TryPop([MaybeNullWhen(false)] out T result)
        {
            int size = Count - 1;
            T[] array = _array;

            if ((uint)size >= (uint)array.Length)
            {
                result = default!;
                return false;
            }

            Count = size;
            result = array[size];

            return true;
        }

        public void Push(T item)
        {
            int size = Count;
            T[] array = _array;

            if ((uint)size < (uint)array.Length)
            {
                array[size] = item;
                Count = size + 1;
            }
            else
            {
                PushWithResize(item);
            }
        }

        // Non-inline from Stack.Push to improve its code quality as uncommon path
        [MethodImpl(MethodImplOptions.NoInlining)]
        private void PushWithResize(T item)
        {
            Grow(Count + 1);
            _array[Count] = item;
            Count++;
        }

        /// <summary>
        /// Ensures that the capacity of this Stack is at least the specified <paramref name="capacity"/>.
        /// If the current capacity of the Stack is less than specified <paramref name="capacity"/>,
        /// the capacity is increased by continuously twice current capacity until it is at least the specified <paramref name="capacity"/>.
        /// </summary>
        /// <param name="capacity">The minimum capacity to ensure.</param>
        /// <returns>The new capacity of this stack.</returns>
        public int EnsureCapacity(int capacity)
        {
            if (_array.Length < capacity)
            {
                Grow(capacity);
            }

            return _array.Length;
        }

        private void Grow(int capacity)
        {
            int newCapacity = _array.Length == 0 ? DefaultCapacity : 2 * _array.Length;

            // Allow the list to grow to maximum possible capacity (~2G elements) before encountering overflow.
            // Note that this check works even when _items.Length overflowed thanks to the (uint) cast.
            if ((uint)newCapacity > MaxArrayLength) newCapacity = MaxArrayLength;

            // If computed capacity is still less than specified, set to the original argument.
            // Capacities exceeding Array.MaxLength will be surfaced as OutOfMemoryException by Array.Resize.
            if (newCapacity < capacity) newCapacity = capacity;

            Array.Resize(ref _array, newCapacity);
        }

        private static void ThrowForEmptyStack()
        {
            throw new InvalidOperationException(SR.InvalidOperation_EmptyStack);
        }
    }

    #endregion

    #region Methods

    #region Array initialization

    /// <summary>
    /// Returns an array of type <typeparamref name="T"/> with all elements initialized to non-null.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="length"></param>
    public static T[] InitializedArray<T>(int length) where T : new()
    {
        T[] ret = new T[length];
        for (int i = 0; i < length; i++)
        {
            ret[i] = new T();
        }
        return ret;
    }

    /// <summary>
    /// Returns an array of type <typeparamref name="T"/> with all elements initialized to <paramref name="value"/>.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="length"></param>
    /// <param name="value">The value to initialize all elements with.</param>
    public static T[] InitializedArray<T>(int length, T value) where T : new()
    {
        T[] ret = new T[length];
        for (int i = 0; i < length; i++)
        {
            ret[i] = value;
        }
        return ret;
    }

    /// <summary>
    /// Returns two arrays of type <typeparamref name="T1"/> and <typeparamref name="T2"/> respectively,
    /// with all elements initialized to non-null. Uses a single assignment loop for performance.
    /// </summary>
    /// <typeparam name="T1"></typeparam>
    /// <typeparam name="T2"></typeparam>
    /// <param name="length"></param>
    /// <param name="array1"></param>
    /// <param name="array2"></param>
    public static void InitializeArrays<T1, T2>(int length,
        out T1[] array1,
        out T2[] array2)
        where T1 : new()
        where T2 : new()
    {
        array1 = new T1[length];
        array2 = new T2[length];
        for (int i = 0; i < length; i++)
        {
            array1[i] = new T1();
            array2[i] = new T2();
        }
    }

    #endregion

    public static T[] CombineArrays<T>(params T[][] arrays)
    {
        int totalLen = 0;
        foreach (T[] array in arrays)
        {
            totalLen += array.Length;
        }

        T[] ret = new T[totalLen];

        int pos = 0;
        foreach (T[] array in arrays)
        {
            int arrayLen = array.Length;

            Array.Copy(array, 0, ret, pos, arrayLen);

            pos += arrayLen;
        }

        return ret;
    }

    /// <summary>
    /// Clears <paramref name="array"/> and returns it back.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="array">The array to clear.</param>
    /// <returns>A cleared version of <paramref name="array"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static T[] Cleared<T>(this T[] array)
    {
        Array.Clear(array, 0, array.Length);
        return array;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void Clear<T>(this T[] array) => Array.Clear(array, 0, array.Length);

    public static bool StartsWith(this byte[] first, byte[] second)
    {
        if (first.Length < second.Length) return false;

        for (int i = 0; i < second.Length; i++)
        {
            if (first[i] != second[i]) return false;
        }
        return true;
    }

    public static void AddRange_Small<T>(this List<T> list, List<T> items)
    {
        for (int i = 0; i < items.Count; i++)
        {
            list.Add(items[i]);
        }
    }

    public static void AddRange_Small<T>(this List<T> list, T[] items)
    {
        foreach (T item in items)
        {
            list.Add(item);
        }
    }

    #region Clear and add

    public static void ClearAndAdd_Single<T>(this List<T> list, T item)
    {
        list.Clear();
        list.Add(item);
    }

    public static void ClearAndAdd_Small<T>(this List<T> list, List<T> items)
    {
        list.Clear();
        for (int i = 0; i < items.Count; i++)
        {
            list.Add(items[i]);
        }
    }

    public static void ClearAndAdd_Small<T>(this List<T> list, T[] items)
    {
        list.Clear();
        foreach (T item in items)
        {
            list.Add(item);
        }
    }

    /// <summary>
    /// Uses AddRange(), which incurs an extra copy of the passed array for no conceivable reason.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="list"></param>
    /// <param name="items"></param>
    public static void ClearAndAdd_Large<T>(this List<T> list, T[] items)
    {
        list.Clear();
        /*
        @MEM(List.AddRange): This thing allocates a new array every time! WTF?!

        T[] array = new T[count];
        objs.CopyTo(array, 0);
        array.CopyTo((Array) this._items, index);

        @NET5(List.AddRange): They fixed this in .NET 7 at least.
        c.CopyTo(_items, index);
        */
        list.AddRange(items);
    }

    public static void ClearAndEnsureCapacity<T>(this List<T> list, int capacity)
    {
        list.Clear();
        if (list.Capacity < capacity) list.Capacity = capacity;
    }

    #endregion

    #region Dispose and clear

    public static void DisposeAll<T>(this T[] array) where T : IDisposable?
    {
        foreach (T item in array)
        {
            item?.Dispose();
        }
    }

    public static void DisposeRange<T>(this T[] array, int start, int end) where T : IDisposable?
    {
        for (int i = start; i < end; i++)
        {
            array[i]?.Dispose();
        }
    }

    #endregion

    public static HashSetI ToHashSetI(this IEnumerable<string> source) => new(source);

    public static HashSetPathI ToHashSetPathI(this IEnumerable<string> source) => new(source);

    /*
    We'd like to be able to say "GetAndAddIfNeeded(key, valueToAdd)", but then we'd have to pass an instantiated
    value with every call, defeating the purpose of a dictionary-as-cache. So the best we can do is to use this
    pattern:

    var value = dict.TryGetValue(key, out var result)
        ? result
        : dict.AddAndReturn(key, the_default_value);
    */
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static TValue AddAndReturn<TKey, TValue>(this Dictionary<TKey, TValue> dict, TKey key, TValue value) where TKey : notnull
    {
        dict[key] = value;
        return value;
    }

    #endregion

    /*
    We want to be able to assign items to an enum-specified index in an array, while also still receiving a
    compile-time error if the item count is not exactly as specified. This is the closest we can get short of
    writing a custom analyzer. It incurs two array allocations instead of one (the one you pass in and the one
    you get back), but the time cost is minimal (300µs first time, 0-to-a-rounding-error thereafter).
    We also take the minor ergonomics hit of requiring the user to cast the enum values to int in the passed
    array, to avoid having to generate a new function for every enum type (as Enum-constrained generic types
    can't be cast to numeric types in any kind of simple or performant manner). But we had to do that before
    anyway, so we're no worse off.
    */

    /// <summary>
    /// Call the function like this:<br/>
    /// <br/>
    /// string[] enumeratedStringArray = GetEnumeratedArray(new (int, string)[5]<br/>
    /// {<br/>
    ///     ((int)SomeEnum.One, "First"),<br/>
    ///     ((int)SomeEnum.Three, "Third"),<br/>
    ///     ((int)SomeEnum.Two, "Second"),<br/>
    ///     ((int)SomeEnum.Five, "Fifth"),<br/>
    ///     ((int)SomeEnum.Four, "Fourth"),<br/>
    /// });<br/>
    /// <br/>
    /// The resulting array, if printed, will be:<br/>
    /// First<br/>
    /// Second<br/>
    /// Third<br/>
    /// Fourth<br/>
    /// Fifth<br/>
    /// <br/>
    /// The indices can be specified in any order, but the returned array will always have its items in enum-indexed
    /// order. In this way, you will still get a compiler error if the item count doesn't match the specified count,
    /// but without having to set the values in implicit order in the array initializer. This allows changing
    /// the order of the enum fields without having to remember to change the order of the values in the array
    /// initializer.
    /// </summary>
    /// <typeparam name="TValue"></typeparam>
    /// <param name="inArray"></param>
    /// <returns></returns>
    public static TValue[] GetEnumeratedArray<TValue>((int, TValue)[] inArray)
    {
        TValue[] retArray = new TValue[inArray.Length];
        for (int i = 0; i < inArray.Length; i++)
        {
            (int key, TValue value) = inArray[i];
            retArray[key] = value;
        }
        return retArray;
    }
}
