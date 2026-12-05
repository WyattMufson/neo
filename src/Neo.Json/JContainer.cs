// Copyright (C) 2015-2026 The Neo Project.
//
// JContainer.cs file belongs to the neo project and is free
// software distributed under the MIT software license, see the
// accompanying file LICENSE in the main directory of the
// repository or http://www.opensource.org/licenses/mit-license.php
// for more details.
//
// Redistribution and use in source and binary forms with or without
// modifications are permitted.

namespace Neo.Json
{
    public abstract class JContainer : JToken
    {
        public override JToken? this[int index] => Children[index];

        public abstract IReadOnlyList<JToken?> Children { get; }

        public int Count => Children.Count;

        public abstract void Clear();

        public void CopyTo(JToken?[] array, int arrayIndex)
        {
            ArgumentNullException.ThrowIfNull(array);
            ArgumentOutOfRangeException.ThrowIfNegative(arrayIndex);

            var children = Children;
            var count = children.Count;
            if (count > array.Length - arrayIndex)
                throw new ArgumentException("Destination array does not have enough space.", nameof(array));

            for (var i = 0; i < count; i++)
                array[arrayIndex + i] = children[i];
        }
    }
}
