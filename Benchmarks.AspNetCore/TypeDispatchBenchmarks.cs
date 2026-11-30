using System;
using System.Collections.Concurrent;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using BenchmarkDotNet.Attributes;

namespace Benchmarks.AspNetCore
{
    public enum Position { First, Last, Miss }

    public abstract class Fmt { public abstract bool CanRead(Type t); }
    public sealed class Fmt<T> : Fmt { public override bool CanRead(Type t) => t == typeof(T); }

    public abstract class TypeDispatchBase
    {
        [Params(Position.First, Position.Last, Position.Miss)]
        public Position Pos;
        protected Type Key;
        protected Dictionary<Type, int> Dict;
        protected FrozenDictionary<Type, int> Frozen;
        protected ConcurrentDictionary<Type, int> Conc;
        protected Fmt[] Fmts;
        protected abstract int N { get; }

        [GlobalSetup]
        public void Setup()
        {
            var types = DummyTypes.All.Take(N).ToArray();
            Key = Pos == Position.First ? types[0] : Pos == Position.Last ? types[N - 1] : typeof(DMissing);
            Dict = new Dictionary<Type, int>();
            for (int i = 0; i < types.Length; i++) Dict[types[i]] = i;
            Frozen = Dict.ToFrozenDictionary();
            Conc = new ConcurrentDictionary<Type, int>(Dict);
            Fmts = types.Select(t => (Fmt)Activator.CreateInstance(typeof(Fmt<>).MakeGenericType(t))).ToArray();
        }

        [Benchmark] public int Dictionary() => Dict.TryGetValue(Key, out var i) ? i : -1;
        [Benchmark] public int FrozenDictionary() => Frozen.TryGetValue(Key, out var i) ? i : -1;
        [Benchmark] public int ConcurrentDictionary() => Conc.TryGetValue(Key, out var i) ? i : -1;
        [Benchmark] public int PerTypeFormatterScan()
        {
            var t = Key; var f = Fmts;
            for (int i = 0; i < f.Length; i++) if (f[i].CanRead(t)) return i;
            return -1;
        }
    }

    [MediumRunJob]
    public class TypeDispatchN01 : TypeDispatchBase
    {
        protected override int N => 1;
        [Benchmark(Baseline = true)]
        public int IfChain()
        {
            var t = Key;
            if (t == typeof(D0)) return 0;
            return -1;
        }
    }

    [MediumRunJob]
    public class TypeDispatchN04 : TypeDispatchBase
    {
        protected override int N => 4;
        [Benchmark(Baseline = true)]
        public int IfChain()
        {
            var t = Key;
            if (t == typeof(D0)) return 0;
            if (t == typeof(D1)) return 1;
            if (t == typeof(D2)) return 2;
            if (t == typeof(D3)) return 3;
            return -1;
        }
    }

    [MediumRunJob]
    public class TypeDispatchN08 : TypeDispatchBase
    {
        protected override int N => 8;
        [Benchmark(Baseline = true)]
        public int IfChain()
        {
            var t = Key;
            if (t == typeof(D0)) return 0;
            if (t == typeof(D1)) return 1;
            if (t == typeof(D2)) return 2;
            if (t == typeof(D3)) return 3;
            if (t == typeof(D4)) return 4;
            if (t == typeof(D5)) return 5;
            if (t == typeof(D6)) return 6;
            if (t == typeof(D7)) return 7;
            return -1;
        }
    }

    [MediumRunJob]
    public class TypeDispatchN16 : TypeDispatchBase
    {
        protected override int N => 16;
        [Benchmark(Baseline = true)]
        public int IfChain()
        {
            var t = Key;
            if (t == typeof(D0)) return 0;
            if (t == typeof(D1)) return 1;
            if (t == typeof(D2)) return 2;
            if (t == typeof(D3)) return 3;
            if (t == typeof(D4)) return 4;
            if (t == typeof(D5)) return 5;
            if (t == typeof(D6)) return 6;
            if (t == typeof(D7)) return 7;
            if (t == typeof(D8)) return 8;
            if (t == typeof(D9)) return 9;
            if (t == typeof(D10)) return 10;
            if (t == typeof(D11)) return 11;
            if (t == typeof(D12)) return 12;
            if (t == typeof(D13)) return 13;
            if (t == typeof(D14)) return 14;
            if (t == typeof(D15)) return 15;
            return -1;
        }
    }

    [MediumRunJob]
    public class TypeDispatchN32 : TypeDispatchBase
    {
        protected override int N => 32;
        [Benchmark(Baseline = true)]
        public int IfChain()
        {
            var t = Key;
            if (t == typeof(D0)) return 0;
            if (t == typeof(D1)) return 1;
            if (t == typeof(D2)) return 2;
            if (t == typeof(D3)) return 3;
            if (t == typeof(D4)) return 4;
            if (t == typeof(D5)) return 5;
            if (t == typeof(D6)) return 6;
            if (t == typeof(D7)) return 7;
            if (t == typeof(D8)) return 8;
            if (t == typeof(D9)) return 9;
            if (t == typeof(D10)) return 10;
            if (t == typeof(D11)) return 11;
            if (t == typeof(D12)) return 12;
            if (t == typeof(D13)) return 13;
            if (t == typeof(D14)) return 14;
            if (t == typeof(D15)) return 15;
            if (t == typeof(D16)) return 16;
            if (t == typeof(D17)) return 17;
            if (t == typeof(D18)) return 18;
            if (t == typeof(D19)) return 19;
            if (t == typeof(D20)) return 20;
            if (t == typeof(D21)) return 21;
            if (t == typeof(D22)) return 22;
            if (t == typeof(D23)) return 23;
            if (t == typeof(D24)) return 24;
            if (t == typeof(D25)) return 25;
            if (t == typeof(D26)) return 26;
            if (t == typeof(D27)) return 27;
            if (t == typeof(D28)) return 28;
            if (t == typeof(D29)) return 29;
            if (t == typeof(D30)) return 30;
            if (t == typeof(D31)) return 31;
            return -1;
        }
    }

    [MediumRunJob]
    public class TypeDispatchN64 : TypeDispatchBase
    {
        protected override int N => 64;
        [Benchmark(Baseline = true)]
        public int IfChain()
        {
            var t = Key;
            if (t == typeof(D0)) return 0;
            if (t == typeof(D1)) return 1;
            if (t == typeof(D2)) return 2;
            if (t == typeof(D3)) return 3;
            if (t == typeof(D4)) return 4;
            if (t == typeof(D5)) return 5;
            if (t == typeof(D6)) return 6;
            if (t == typeof(D7)) return 7;
            if (t == typeof(D8)) return 8;
            if (t == typeof(D9)) return 9;
            if (t == typeof(D10)) return 10;
            if (t == typeof(D11)) return 11;
            if (t == typeof(D12)) return 12;
            if (t == typeof(D13)) return 13;
            if (t == typeof(D14)) return 14;
            if (t == typeof(D15)) return 15;
            if (t == typeof(D16)) return 16;
            if (t == typeof(D17)) return 17;
            if (t == typeof(D18)) return 18;
            if (t == typeof(D19)) return 19;
            if (t == typeof(D20)) return 20;
            if (t == typeof(D21)) return 21;
            if (t == typeof(D22)) return 22;
            if (t == typeof(D23)) return 23;
            if (t == typeof(D24)) return 24;
            if (t == typeof(D25)) return 25;
            if (t == typeof(D26)) return 26;
            if (t == typeof(D27)) return 27;
            if (t == typeof(D28)) return 28;
            if (t == typeof(D29)) return 29;
            if (t == typeof(D30)) return 30;
            if (t == typeof(D31)) return 31;
            if (t == typeof(D32)) return 32;
            if (t == typeof(D33)) return 33;
            if (t == typeof(D34)) return 34;
            if (t == typeof(D35)) return 35;
            if (t == typeof(D36)) return 36;
            if (t == typeof(D37)) return 37;
            if (t == typeof(D38)) return 38;
            if (t == typeof(D39)) return 39;
            if (t == typeof(D40)) return 40;
            if (t == typeof(D41)) return 41;
            if (t == typeof(D42)) return 42;
            if (t == typeof(D43)) return 43;
            if (t == typeof(D44)) return 44;
            if (t == typeof(D45)) return 45;
            if (t == typeof(D46)) return 46;
            if (t == typeof(D47)) return 47;
            if (t == typeof(D48)) return 48;
            if (t == typeof(D49)) return 49;
            if (t == typeof(D50)) return 50;
            if (t == typeof(D51)) return 51;
            if (t == typeof(D52)) return 52;
            if (t == typeof(D53)) return 53;
            if (t == typeof(D54)) return 54;
            if (t == typeof(D55)) return 55;
            if (t == typeof(D56)) return 56;
            if (t == typeof(D57)) return 57;
            if (t == typeof(D58)) return 58;
            if (t == typeof(D59)) return 59;
            if (t == typeof(D60)) return 60;
            if (t == typeof(D61)) return 61;
            if (t == typeof(D62)) return 62;
            if (t == typeof(D63)) return 63;
            return -1;
        }
    }
}
