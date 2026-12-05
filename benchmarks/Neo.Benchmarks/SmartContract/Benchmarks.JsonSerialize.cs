// Copyright (C) 2015-2026 The Neo Project.
//
// Benchmarks.JsonSerialize.cs file belongs to the neo project and is free
// software distributed under the MIT software license, see the
// accompanying file LICENSE in the main directory of the
// repository or http://www.opensource.org/licenses/mit-license.php
// for more details.
//
// Redistribution and use in source and binary forms with or without
// modifications are permitted.

using BenchmarkDotNet.Attributes;
using Neo.VM;
using Neo.VM.Types;
using Array = Neo.VM.Types.Array;

namespace Neo.SmartContract.Benchmark
{
    [MemoryDiagnoser]
    public class Benchmarks_JsonSerialize
    {
        private Array _records;

        [Params(1, 12)]
        public int RecordCount { get; set; }

        [GlobalSetup]
        public void Setup()
        {
            _records = new Array();
            for (var i = 0; i < RecordCount; i++)
            {
                _records.Add(new Map
                {
                    ["id"] = new Integer(42 + i),
                    ["label"] = (ByteString)"example",
                    ["active"] = StackItem.True
                });
            }
        }

        [Benchmark]
        public byte[] SerializeToByteArray()
        {
            return JsonSerializer.SerializeToByteArray(_records, ExecutionEngineLimits.Default.MaxItemSize);
        }
    }
}
