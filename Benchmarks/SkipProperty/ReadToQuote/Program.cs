using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;

// Isolated cost of ReadToQuote on short property names. Each variant is inlined (AggressiveInlining, as in the generated
// deserializers) into a driver loop that reads every name of a 5-property object (Id, Extra, Name, Price, Active; the names
// of Benchmarks/SkipProperty) 64 times and sums the lengths. Code placement alone moves one copy of such a tiny loop by
// +-25%, so every variant gets 4 separately compiled copies of the driver and a variant's time is the mean of its copies.
// One process times short batches of all copies in a shuffled order per round; the per-round ratio to Master (mean of its
// 4 copies) cancels drift. MasterCopy is master's code again in 4 more copies: its ratio is the A/A floor.
//
//   dotnet run -c Release --project Benchmarks/SkipProperty/ReadToQuote -- [--rounds 41] [--batch-ms 10] [--seed 1] [--affinity 4095]
namespace ReadToQuoteBench
{

    // ---------------- char ----------------
    // master (2a6a74c)
    static class CharMaster
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ReadOnlySpan<char> ReadToQuote(ReadOnlySpan<char> json)
        {
            for (int index = 0; index < json.Length; index++)
            {
                if (json[index] == '\"')
                {
                    return json.Slice(0, index);
                }
            }
            throw new InvalidOperationException("Unexpected end of json while looking for '\"'");
        }
    }

    // master again, a separate copy: the A/A floor
    static class CharMasterCopy
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ReadOnlySpan<char> ReadToQuote(ReadOnlySpan<char> json)
        {
            for (int index = 0; index < json.Length; index++)
            {
                if (json[index] == '\"')
                {
                    return json.Slice(0, index);
                }
            }
            throw new InvalidOperationException("Unexpected end of json while looking for '\"'");
        }
    }

    // PR head 81ca18a
    static class CharHead
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ReadOnlySpan<char> ReadToQuote(ReadOnlySpan<char> json)
        {
            for (int index = 0; index < json.Length; index++)
            {
                if (json[index] == '\"' && (index == 0 || json[index - 1] != '\\' || !IsEscapedQuote(json, index)))
                {
                    return json.Slice(0, index);
                }
            }
            throw new InvalidOperationException("Unexpected end of json while looking for '\"'");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        static bool IsEscapedQuote(ReadOnlySpan<char> json, int quoteIndex)
        {
            int start = quoteIndex - 1;
            while (start > 0 && json[start - 1] == '\\')
            {
                start--;
            }
            return ((quoteIndex - start) & 1) == 1;
        }
    }

    // Shared slow path for the candidates: json[quoteIndex - 1] is a backslash. Returns the name up to the first quote at or
    // after quoteIndex that is preceded by an even run of backslashes.
    static class CharSlow
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static ReadOnlySpan<char> ReadToUnescapedQuote(ReadOnlySpan<char> json, int quoteIndex)
        {
            for (int index = quoteIndex; index < json.Length; index++)
            {
                if (json[index] == '\"')
                {
                    int start = index;
                    while (start > 0 && json[start - 1] == '\\')
                    {
                        start--;
                    }
                    if (((index - start) & 1) == 0)
                    {
                        return json.Slice(0, index);
                    }
                }
            }
            throw new InvalidOperationException("Unexpected end of json while looking for '\"'");
        }
    }

    // candidate 1 (adopted in JsonSrcGen.Inputs): master's loop; when the quote is found, one test of the unit before it (index != 0 first)
    static class CharCand1
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ReadOnlySpan<char> ReadToQuote(ReadOnlySpan<char> json)
        {
            for (int index = 0; index < json.Length; index++)
            {
                if (json[index] == '\"')
                {
                    if (index != 0 && json[index - 1] == '\\')
                    {
                        return CharSlow.ReadToUnescapedQuote(json, index);
                    }
                    return json.Slice(0, index);
                }
            }
            throw new InvalidOperationException("Unexpected end of json while looking for '\"'");
        }
    }

    // candidate 2: master's loop to find the quote, the backslash test after the loop with one unsigned compare
    // ((uint)(index - 1) < (uint)json.Length covers index != 0 and the bounds check)
    static class CharCand2
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ReadOnlySpan<char> ReadToQuote(ReadOnlySpan<char> json)
        {
            int index = 0;
            for (; index < json.Length; index++)
            {
                if (json[index] == '\"')
                {
                    goto found;
                }
            }
            throw new InvalidOperationException("Unexpected end of json while looking for '\"'");
        found:
            int before = index - 1;
            if ((uint)before < (uint)json.Length && json[before] == '\\')
            {
                return CharSlow.ReadToUnescapedQuote(json, index);
            }
            return json.Slice(0, index);
        }
    }

    // candidate 3: like candidate 1, but the slice is taken first and the test reads its last unit
    static class CharCand3
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ReadOnlySpan<char> ReadToQuote(ReadOnlySpan<char> json)
        {
            for (int index = 0; index < json.Length; index++)
            {
                if (json[index] == '\"')
                {
                    var name = json.Slice(0, index);
                    if (!name.IsEmpty && name[name.Length - 1] == '\\')
                    {
                        return CharSlow.ReadToUnescapedQuote(json, index);
                    }
                    return name;
                }
            }
            throw new InvalidOperationException("Unexpected end of json while looking for '\"'");
        }
    }


    // ---------------- byte ----------------
    // master (2a6a74c)
    static class Utf8Master
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ReadOnlySpan<byte> ReadToQuote(ReadOnlySpan<byte> json)
        {
            for (int index = 0; index < json.Length; index++)
            {
                if (json[index] == '\"')
                {
                    return json.Slice(0, index);
                }
            }
            throw new InvalidOperationException("Unexpected end of json while looking for '\"'");
        }
    }

    // master again, a separate copy: the A/A floor
    static class Utf8MasterCopy
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ReadOnlySpan<byte> ReadToQuote(ReadOnlySpan<byte> json)
        {
            for (int index = 0; index < json.Length; index++)
            {
                if (json[index] == '\"')
                {
                    return json.Slice(0, index);
                }
            }
            throw new InvalidOperationException("Unexpected end of json while looking for '\"'");
        }
    }

    // PR head 81ca18a
    static class Utf8Head
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ReadOnlySpan<byte> ReadToQuote(ReadOnlySpan<byte> json)
        {
            for (int index = 0; index < json.Length; index++)
            {
                if (json[index] == '\"' && (index == 0 || json[index - 1] != '\\' || !IsEscapedQuote(json, index)))
                {
                    return json.Slice(0, index);
                }
            }
            throw new InvalidOperationException("Unexpected end of json while looking for '\"'");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        static bool IsEscapedQuote(ReadOnlySpan<byte> json, int quoteIndex)
        {
            int start = quoteIndex - 1;
            while (start > 0 && json[start - 1] == '\\')
            {
                start--;
            }
            return ((quoteIndex - start) & 1) == 1;
        }
    }

    // Shared slow path for the candidates: json[quoteIndex - 1] is a backslash. Returns the name up to the first quote at or
    // after quoteIndex that is preceded by an even run of backslashes.
    static class Utf8Slow
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static ReadOnlySpan<byte> ReadToUnescapedQuote(ReadOnlySpan<byte> json, int quoteIndex)
        {
            for (int index = quoteIndex; index < json.Length; index++)
            {
                if (json[index] == '\"')
                {
                    int start = index;
                    while (start > 0 && json[start - 1] == '\\')
                    {
                        start--;
                    }
                    if (((index - start) & 1) == 0)
                    {
                        return json.Slice(0, index);
                    }
                }
            }
            throw new InvalidOperationException("Unexpected end of json while looking for '\"'");
        }
    }

    // candidate 1 (adopted in JsonSrcGen.Inputs): master's loop; when the quote is found, one test of the unit before it (index != 0 first)
    static class Utf8Cand1
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ReadOnlySpan<byte> ReadToQuote(ReadOnlySpan<byte> json)
        {
            for (int index = 0; index < json.Length; index++)
            {
                if (json[index] == '\"')
                {
                    if (index != 0 && json[index - 1] == '\\')
                    {
                        return Utf8Slow.ReadToUnescapedQuote(json, index);
                    }
                    return json.Slice(0, index);
                }
            }
            throw new InvalidOperationException("Unexpected end of json while looking for '\"'");
        }
    }

    // candidate 2: master's loop to find the quote, the backslash test after the loop with one unsigned compare
    // ((uint)(index - 1) < (uint)json.Length covers index != 0 and the bounds check)
    static class Utf8Cand2
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ReadOnlySpan<byte> ReadToQuote(ReadOnlySpan<byte> json)
        {
            int index = 0;
            for (; index < json.Length; index++)
            {
                if (json[index] == '\"')
                {
                    goto found;
                }
            }
            throw new InvalidOperationException("Unexpected end of json while looking for '\"'");
        found:
            int before = index - 1;
            if ((uint)before < (uint)json.Length && json[before] == '\\')
            {
                return Utf8Slow.ReadToUnescapedQuote(json, index);
            }
            return json.Slice(0, index);
        }
    }

    // candidate 3: like candidate 1, but the slice is taken first and the test reads its last unit
    static class Utf8Cand3
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ReadOnlySpan<byte> ReadToQuote(ReadOnlySpan<byte> json)
        {
            for (int index = 0; index < json.Length; index++)
            {
                if (json[index] == '\"')
                {
                    var name = json.Slice(0, index);
                    if (!name.IsEmpty && name[name.Length - 1] == '\\')
                    {
                        return Utf8Slow.ReadToUnescapedQuote(json, index);
                    }
                    return name;
                }
            }
            throw new InvalidOperationException("Unexpected end of json while looking for '\"'");
        }
    }


    public static class Program
    {
        // Positions are right after the opening quote of each name, as in the generated object loop
        static readonly string Json = "{\"Id\":0,\"Extra\":12345,\"Name\":\"Item-0 sample\",\"Price\":0.5,\"Active\":true}";
        static int[] Starts;
        static char[] Chars;
        static byte[] Bytes;
        const int Repeat = 64; // names per op = 5 * Repeat
        const int Copies = 4;

        [MethodImpl(MethodImplOptions.NoInlining)]
        static int CharMasterOp0()
        {
            ReadOnlySpan<char> json = Chars;
            var starts = Starts;
            int sum = 0;
            for (int r = 0; r < Repeat; r++)
            {
                for (int i = 0; i < starts.Length; i++)
                {
                    sum += CharMaster.ReadToQuote(json.Slice(starts[i])).Length;
                }
            }
            return sum;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        static int CharMasterOp1()
        {
            ReadOnlySpan<char> json = Chars;
            var starts = Starts;
            int sum = 0;
            for (int r = 0; r < Repeat; r++)
            {
                for (int i = 0; i < starts.Length; i++)
                {
                    sum += CharMaster.ReadToQuote(json.Slice(starts[i])).Length;
                }
            }
            return sum;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        static int CharMasterOp2()
        {
            ReadOnlySpan<char> json = Chars;
            var starts = Starts;
            int sum = 0;
            for (int r = 0; r < Repeat; r++)
            {
                for (int i = 0; i < starts.Length; i++)
                {
                    sum += CharMaster.ReadToQuote(json.Slice(starts[i])).Length;
                }
            }
            return sum;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        static int CharMasterOp3()
        {
            ReadOnlySpan<char> json = Chars;
            var starts = Starts;
            int sum = 0;
            for (int r = 0; r < Repeat; r++)
            {
                for (int i = 0; i < starts.Length; i++)
                {
                    sum += CharMaster.ReadToQuote(json.Slice(starts[i])).Length;
                }
            }
            return sum;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        static int CharMasterCopyOp0()
        {
            ReadOnlySpan<char> json = Chars;
            var starts = Starts;
            int sum = 0;
            for (int r = 0; r < Repeat; r++)
            {
                for (int i = 0; i < starts.Length; i++)
                {
                    sum += CharMasterCopy.ReadToQuote(json.Slice(starts[i])).Length;
                }
            }
            return sum;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        static int CharMasterCopyOp1()
        {
            ReadOnlySpan<char> json = Chars;
            var starts = Starts;
            int sum = 0;
            for (int r = 0; r < Repeat; r++)
            {
                for (int i = 0; i < starts.Length; i++)
                {
                    sum += CharMasterCopy.ReadToQuote(json.Slice(starts[i])).Length;
                }
            }
            return sum;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        static int CharMasterCopyOp2()
        {
            ReadOnlySpan<char> json = Chars;
            var starts = Starts;
            int sum = 0;
            for (int r = 0; r < Repeat; r++)
            {
                for (int i = 0; i < starts.Length; i++)
                {
                    sum += CharMasterCopy.ReadToQuote(json.Slice(starts[i])).Length;
                }
            }
            return sum;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        static int CharMasterCopyOp3()
        {
            ReadOnlySpan<char> json = Chars;
            var starts = Starts;
            int sum = 0;
            for (int r = 0; r < Repeat; r++)
            {
                for (int i = 0; i < starts.Length; i++)
                {
                    sum += CharMasterCopy.ReadToQuote(json.Slice(starts[i])).Length;
                }
            }
            return sum;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        static int CharHeadOp0()
        {
            ReadOnlySpan<char> json = Chars;
            var starts = Starts;
            int sum = 0;
            for (int r = 0; r < Repeat; r++)
            {
                for (int i = 0; i < starts.Length; i++)
                {
                    sum += CharHead.ReadToQuote(json.Slice(starts[i])).Length;
                }
            }
            return sum;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        static int CharHeadOp1()
        {
            ReadOnlySpan<char> json = Chars;
            var starts = Starts;
            int sum = 0;
            for (int r = 0; r < Repeat; r++)
            {
                for (int i = 0; i < starts.Length; i++)
                {
                    sum += CharHead.ReadToQuote(json.Slice(starts[i])).Length;
                }
            }
            return sum;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        static int CharHeadOp2()
        {
            ReadOnlySpan<char> json = Chars;
            var starts = Starts;
            int sum = 0;
            for (int r = 0; r < Repeat; r++)
            {
                for (int i = 0; i < starts.Length; i++)
                {
                    sum += CharHead.ReadToQuote(json.Slice(starts[i])).Length;
                }
            }
            return sum;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        static int CharHeadOp3()
        {
            ReadOnlySpan<char> json = Chars;
            var starts = Starts;
            int sum = 0;
            for (int r = 0; r < Repeat; r++)
            {
                for (int i = 0; i < starts.Length; i++)
                {
                    sum += CharHead.ReadToQuote(json.Slice(starts[i])).Length;
                }
            }
            return sum;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        static int CharCand1Op0()
        {
            ReadOnlySpan<char> json = Chars;
            var starts = Starts;
            int sum = 0;
            for (int r = 0; r < Repeat; r++)
            {
                for (int i = 0; i < starts.Length; i++)
                {
                    sum += CharCand1.ReadToQuote(json.Slice(starts[i])).Length;
                }
            }
            return sum;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        static int CharCand1Op1()
        {
            ReadOnlySpan<char> json = Chars;
            var starts = Starts;
            int sum = 0;
            for (int r = 0; r < Repeat; r++)
            {
                for (int i = 0; i < starts.Length; i++)
                {
                    sum += CharCand1.ReadToQuote(json.Slice(starts[i])).Length;
                }
            }
            return sum;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        static int CharCand1Op2()
        {
            ReadOnlySpan<char> json = Chars;
            var starts = Starts;
            int sum = 0;
            for (int r = 0; r < Repeat; r++)
            {
                for (int i = 0; i < starts.Length; i++)
                {
                    sum += CharCand1.ReadToQuote(json.Slice(starts[i])).Length;
                }
            }
            return sum;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        static int CharCand1Op3()
        {
            ReadOnlySpan<char> json = Chars;
            var starts = Starts;
            int sum = 0;
            for (int r = 0; r < Repeat; r++)
            {
                for (int i = 0; i < starts.Length; i++)
                {
                    sum += CharCand1.ReadToQuote(json.Slice(starts[i])).Length;
                }
            }
            return sum;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        static int CharCand2Op0()
        {
            ReadOnlySpan<char> json = Chars;
            var starts = Starts;
            int sum = 0;
            for (int r = 0; r < Repeat; r++)
            {
                for (int i = 0; i < starts.Length; i++)
                {
                    sum += CharCand2.ReadToQuote(json.Slice(starts[i])).Length;
                }
            }
            return sum;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        static int CharCand2Op1()
        {
            ReadOnlySpan<char> json = Chars;
            var starts = Starts;
            int sum = 0;
            for (int r = 0; r < Repeat; r++)
            {
                for (int i = 0; i < starts.Length; i++)
                {
                    sum += CharCand2.ReadToQuote(json.Slice(starts[i])).Length;
                }
            }
            return sum;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        static int CharCand2Op2()
        {
            ReadOnlySpan<char> json = Chars;
            var starts = Starts;
            int sum = 0;
            for (int r = 0; r < Repeat; r++)
            {
                for (int i = 0; i < starts.Length; i++)
                {
                    sum += CharCand2.ReadToQuote(json.Slice(starts[i])).Length;
                }
            }
            return sum;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        static int CharCand2Op3()
        {
            ReadOnlySpan<char> json = Chars;
            var starts = Starts;
            int sum = 0;
            for (int r = 0; r < Repeat; r++)
            {
                for (int i = 0; i < starts.Length; i++)
                {
                    sum += CharCand2.ReadToQuote(json.Slice(starts[i])).Length;
                }
            }
            return sum;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        static int CharCand3Op0()
        {
            ReadOnlySpan<char> json = Chars;
            var starts = Starts;
            int sum = 0;
            for (int r = 0; r < Repeat; r++)
            {
                for (int i = 0; i < starts.Length; i++)
                {
                    sum += CharCand3.ReadToQuote(json.Slice(starts[i])).Length;
                }
            }
            return sum;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        static int CharCand3Op1()
        {
            ReadOnlySpan<char> json = Chars;
            var starts = Starts;
            int sum = 0;
            for (int r = 0; r < Repeat; r++)
            {
                for (int i = 0; i < starts.Length; i++)
                {
                    sum += CharCand3.ReadToQuote(json.Slice(starts[i])).Length;
                }
            }
            return sum;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        static int CharCand3Op2()
        {
            ReadOnlySpan<char> json = Chars;
            var starts = Starts;
            int sum = 0;
            for (int r = 0; r < Repeat; r++)
            {
                for (int i = 0; i < starts.Length; i++)
                {
                    sum += CharCand3.ReadToQuote(json.Slice(starts[i])).Length;
                }
            }
            return sum;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        static int CharCand3Op3()
        {
            ReadOnlySpan<char> json = Chars;
            var starts = Starts;
            int sum = 0;
            for (int r = 0; r < Repeat; r++)
            {
                for (int i = 0; i < starts.Length; i++)
                {
                    sum += CharCand3.ReadToQuote(json.Slice(starts[i])).Length;
                }
            }
            return sum;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        static int Utf8MasterOp0()
        {
            ReadOnlySpan<byte> json = Bytes;
            var starts = Starts;
            int sum = 0;
            for (int r = 0; r < Repeat; r++)
            {
                for (int i = 0; i < starts.Length; i++)
                {
                    sum += Utf8Master.ReadToQuote(json.Slice(starts[i])).Length;
                }
            }
            return sum;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        static int Utf8MasterOp1()
        {
            ReadOnlySpan<byte> json = Bytes;
            var starts = Starts;
            int sum = 0;
            for (int r = 0; r < Repeat; r++)
            {
                for (int i = 0; i < starts.Length; i++)
                {
                    sum += Utf8Master.ReadToQuote(json.Slice(starts[i])).Length;
                }
            }
            return sum;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        static int Utf8MasterOp2()
        {
            ReadOnlySpan<byte> json = Bytes;
            var starts = Starts;
            int sum = 0;
            for (int r = 0; r < Repeat; r++)
            {
                for (int i = 0; i < starts.Length; i++)
                {
                    sum += Utf8Master.ReadToQuote(json.Slice(starts[i])).Length;
                }
            }
            return sum;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        static int Utf8MasterOp3()
        {
            ReadOnlySpan<byte> json = Bytes;
            var starts = Starts;
            int sum = 0;
            for (int r = 0; r < Repeat; r++)
            {
                for (int i = 0; i < starts.Length; i++)
                {
                    sum += Utf8Master.ReadToQuote(json.Slice(starts[i])).Length;
                }
            }
            return sum;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        static int Utf8MasterCopyOp0()
        {
            ReadOnlySpan<byte> json = Bytes;
            var starts = Starts;
            int sum = 0;
            for (int r = 0; r < Repeat; r++)
            {
                for (int i = 0; i < starts.Length; i++)
                {
                    sum += Utf8MasterCopy.ReadToQuote(json.Slice(starts[i])).Length;
                }
            }
            return sum;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        static int Utf8MasterCopyOp1()
        {
            ReadOnlySpan<byte> json = Bytes;
            var starts = Starts;
            int sum = 0;
            for (int r = 0; r < Repeat; r++)
            {
                for (int i = 0; i < starts.Length; i++)
                {
                    sum += Utf8MasterCopy.ReadToQuote(json.Slice(starts[i])).Length;
                }
            }
            return sum;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        static int Utf8MasterCopyOp2()
        {
            ReadOnlySpan<byte> json = Bytes;
            var starts = Starts;
            int sum = 0;
            for (int r = 0; r < Repeat; r++)
            {
                for (int i = 0; i < starts.Length; i++)
                {
                    sum += Utf8MasterCopy.ReadToQuote(json.Slice(starts[i])).Length;
                }
            }
            return sum;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        static int Utf8MasterCopyOp3()
        {
            ReadOnlySpan<byte> json = Bytes;
            var starts = Starts;
            int sum = 0;
            for (int r = 0; r < Repeat; r++)
            {
                for (int i = 0; i < starts.Length; i++)
                {
                    sum += Utf8MasterCopy.ReadToQuote(json.Slice(starts[i])).Length;
                }
            }
            return sum;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        static int Utf8HeadOp0()
        {
            ReadOnlySpan<byte> json = Bytes;
            var starts = Starts;
            int sum = 0;
            for (int r = 0; r < Repeat; r++)
            {
                for (int i = 0; i < starts.Length; i++)
                {
                    sum += Utf8Head.ReadToQuote(json.Slice(starts[i])).Length;
                }
            }
            return sum;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        static int Utf8HeadOp1()
        {
            ReadOnlySpan<byte> json = Bytes;
            var starts = Starts;
            int sum = 0;
            for (int r = 0; r < Repeat; r++)
            {
                for (int i = 0; i < starts.Length; i++)
                {
                    sum += Utf8Head.ReadToQuote(json.Slice(starts[i])).Length;
                }
            }
            return sum;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        static int Utf8HeadOp2()
        {
            ReadOnlySpan<byte> json = Bytes;
            var starts = Starts;
            int sum = 0;
            for (int r = 0; r < Repeat; r++)
            {
                for (int i = 0; i < starts.Length; i++)
                {
                    sum += Utf8Head.ReadToQuote(json.Slice(starts[i])).Length;
                }
            }
            return sum;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        static int Utf8HeadOp3()
        {
            ReadOnlySpan<byte> json = Bytes;
            var starts = Starts;
            int sum = 0;
            for (int r = 0; r < Repeat; r++)
            {
                for (int i = 0; i < starts.Length; i++)
                {
                    sum += Utf8Head.ReadToQuote(json.Slice(starts[i])).Length;
                }
            }
            return sum;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        static int Utf8Cand1Op0()
        {
            ReadOnlySpan<byte> json = Bytes;
            var starts = Starts;
            int sum = 0;
            for (int r = 0; r < Repeat; r++)
            {
                for (int i = 0; i < starts.Length; i++)
                {
                    sum += Utf8Cand1.ReadToQuote(json.Slice(starts[i])).Length;
                }
            }
            return sum;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        static int Utf8Cand1Op1()
        {
            ReadOnlySpan<byte> json = Bytes;
            var starts = Starts;
            int sum = 0;
            for (int r = 0; r < Repeat; r++)
            {
                for (int i = 0; i < starts.Length; i++)
                {
                    sum += Utf8Cand1.ReadToQuote(json.Slice(starts[i])).Length;
                }
            }
            return sum;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        static int Utf8Cand1Op2()
        {
            ReadOnlySpan<byte> json = Bytes;
            var starts = Starts;
            int sum = 0;
            for (int r = 0; r < Repeat; r++)
            {
                for (int i = 0; i < starts.Length; i++)
                {
                    sum += Utf8Cand1.ReadToQuote(json.Slice(starts[i])).Length;
                }
            }
            return sum;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        static int Utf8Cand1Op3()
        {
            ReadOnlySpan<byte> json = Bytes;
            var starts = Starts;
            int sum = 0;
            for (int r = 0; r < Repeat; r++)
            {
                for (int i = 0; i < starts.Length; i++)
                {
                    sum += Utf8Cand1.ReadToQuote(json.Slice(starts[i])).Length;
                }
            }
            return sum;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        static int Utf8Cand2Op0()
        {
            ReadOnlySpan<byte> json = Bytes;
            var starts = Starts;
            int sum = 0;
            for (int r = 0; r < Repeat; r++)
            {
                for (int i = 0; i < starts.Length; i++)
                {
                    sum += Utf8Cand2.ReadToQuote(json.Slice(starts[i])).Length;
                }
            }
            return sum;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        static int Utf8Cand2Op1()
        {
            ReadOnlySpan<byte> json = Bytes;
            var starts = Starts;
            int sum = 0;
            for (int r = 0; r < Repeat; r++)
            {
                for (int i = 0; i < starts.Length; i++)
                {
                    sum += Utf8Cand2.ReadToQuote(json.Slice(starts[i])).Length;
                }
            }
            return sum;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        static int Utf8Cand2Op2()
        {
            ReadOnlySpan<byte> json = Bytes;
            var starts = Starts;
            int sum = 0;
            for (int r = 0; r < Repeat; r++)
            {
                for (int i = 0; i < starts.Length; i++)
                {
                    sum += Utf8Cand2.ReadToQuote(json.Slice(starts[i])).Length;
                }
            }
            return sum;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        static int Utf8Cand2Op3()
        {
            ReadOnlySpan<byte> json = Bytes;
            var starts = Starts;
            int sum = 0;
            for (int r = 0; r < Repeat; r++)
            {
                for (int i = 0; i < starts.Length; i++)
                {
                    sum += Utf8Cand2.ReadToQuote(json.Slice(starts[i])).Length;
                }
            }
            return sum;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        static int Utf8Cand3Op0()
        {
            ReadOnlySpan<byte> json = Bytes;
            var starts = Starts;
            int sum = 0;
            for (int r = 0; r < Repeat; r++)
            {
                for (int i = 0; i < starts.Length; i++)
                {
                    sum += Utf8Cand3.ReadToQuote(json.Slice(starts[i])).Length;
                }
            }
            return sum;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        static int Utf8Cand3Op1()
        {
            ReadOnlySpan<byte> json = Bytes;
            var starts = Starts;
            int sum = 0;
            for (int r = 0; r < Repeat; r++)
            {
                for (int i = 0; i < starts.Length; i++)
                {
                    sum += Utf8Cand3.ReadToQuote(json.Slice(starts[i])).Length;
                }
            }
            return sum;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        static int Utf8Cand3Op2()
        {
            ReadOnlySpan<byte> json = Bytes;
            var starts = Starts;
            int sum = 0;
            for (int r = 0; r < Repeat; r++)
            {
                for (int i = 0; i < starts.Length; i++)
                {
                    sum += Utf8Cand3.ReadToQuote(json.Slice(starts[i])).Length;
                }
            }
            return sum;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        static int Utf8Cand3Op3()
        {
            ReadOnlySpan<byte> json = Bytes;
            var starts = Starts;
            int sum = 0;
            for (int r = 0; r < Repeat; r++)
            {
                for (int i = 0; i < starts.Length; i++)
                {
                    sum += Utf8Cand3.ReadToQuote(json.Slice(starts[i])).Length;
                }
            }
            return sum;
        }

        public static void Main(string[] args)
        {
            int rounds = 41; double batchMs = 5; int seed = 1;
            for (int i = 0; i < args.Length; i++)
            {
                if (args[i] == "--rounds") rounds = int.Parse(args[++i]);
                else if (args[i] == "--batch-ms") batchMs = double.Parse(args[++i], System.Globalization.CultureInfo.InvariantCulture);
                else if (args[i] == "--seed") seed = int.Parse(args[++i]);
                else if (args[i] == "--affinity") Process.GetCurrentProcess().ProcessorAffinity = (IntPtr)long.Parse(args[++i]);
            }
            Process.GetCurrentProcess().PriorityClass = ProcessPriorityClass.High;
            Chars = Json.ToCharArray();
            Bytes = Encoding.UTF8.GetBytes(Json);
            var starts = new List<int>();
            for (int i = 0; i < Json.Length; i++) if (Json[i] == '"' && (Json[i - 1] == '{' || Json[i - 1] == ',')) starts.Add(i + 1);
            Starts = starts.ToArray();
            Console.WriteLine($"rounds={rounds} batch={batchMs} ms seed={seed} affinity=0x{(long)Process.GetCurrentProcess().ProcessorAffinity:X}, .NET {Environment.Version}, names/op={Starts.Length * Repeat}, copies/variant={Copies}");
            int namesPerOp = Starts.Length * Repeat;
            Run("char", namesPerOp, rounds, batchMs, seed, new[] {
                new Func<int>[] { CharMasterOp0, CharMasterOp1, CharMasterOp2, CharMasterOp3 },
                new Func<int>[] { CharMasterCopyOp0, CharMasterCopyOp1, CharMasterCopyOp2, CharMasterCopyOp3 },
                new Func<int>[] { CharHeadOp0, CharHeadOp1, CharHeadOp2, CharHeadOp3 },
                new Func<int>[] { CharCand1Op0, CharCand1Op1, CharCand1Op2, CharCand1Op3 },
                new Func<int>[] { CharCand2Op0, CharCand2Op1, CharCand2Op2, CharCand2Op3 },
                new Func<int>[] { CharCand3Op0, CharCand3Op1, CharCand3Op2, CharCand3Op3 } });
            Run("utf8", namesPerOp, rounds, batchMs, seed, new[] {
                new Func<int>[] { Utf8MasterOp0, Utf8MasterOp1, Utf8MasterOp2, Utf8MasterOp3 },
                new Func<int>[] { Utf8MasterCopyOp0, Utf8MasterCopyOp1, Utf8MasterCopyOp2, Utf8MasterCopyOp3 },
                new Func<int>[] { Utf8HeadOp0, Utf8HeadOp1, Utf8HeadOp2, Utf8HeadOp3 },
                new Func<int>[] { Utf8Cand1Op0, Utf8Cand1Op1, Utf8Cand1Op2, Utf8Cand1Op3 },
                new Func<int>[] { Utf8Cand2Op0, Utf8Cand2Op1, Utf8Cand2Op2, Utf8Cand2Op3 },
                new Func<int>[] { Utf8Cand3Op0, Utf8Cand3Op1, Utf8Cand3Op2, Utf8Cand3Op3 } });
        }

        static readonly string[] Names = { "Master", "MasterCopy", "Head", "Cand1", "Cand2", "Cand3" };
        static int sink;

        static double Time(Func<int> f, int ops)
        {
            long start = Stopwatch.GetTimestamp();
            int s = 0;
            for (int i = 0; i < ops; i++) s += f();
            long end = Stopwatch.GetTimestamp();
            sink += s;
            return (end - start) * 1e9 / Stopwatch.Frequency / ops;
        }

        static void Run(string encoding, int namesPerOp, int rounds, double batchMs, int seed, Func<int>[][] variants)
        {
            var all = variants.SelectMany((fs, v) => fs.Select(f => (v, f))).ToArray();
            int expected = all[0].f();
            foreach (var (v, f) in all) if (f() != expected) throw new Exception(Names[v] + " returns a different result");
            var random = new Random(seed);
            var order = Enumerable.Range(0, all.Length).OrderBy(_ => random.Next()).ToArray();
            for (int w = 0; w < 3; w++) foreach (int k in order) { var sw = Stopwatch.StartNew(); while (sw.ElapsedMilliseconds < 100) Time(all[k].f, 16); }
            int ops = 16;
            while (all.Max(a => Time(a.f, ops)) * ops < batchMs * 1e6 && ops < (1 << 26)) ops *= 2;
            var ratio = variants.Select(_ => new List<double>()).ToArray();
            var ns = variants.Select(_ => new List<double>()).ToArray();
            var copyRatio = variants.Select(fs => fs.Select(_ => new List<double>()).ToArray()).ToArray();
            for (int r = 0; r < rounds; r++)
            {
                var times = new double[all.Length];
                foreach (int k in Enumerable.Range(0, all.Length).OrderBy(_ => random.Next())) times[k] = Time(all[k].f, ops) / namesPerOp;
                var mean = new double[variants.Length];
                int idx = 0;
                for (int v = 0; v < variants.Length; v++) { for (int c = 0; c < variants[v].Length; c++) mean[v] += times[idx++]; mean[v] /= variants[v].Length; }
                idx = 0;
                for (int v = 0; v < variants.Length; v++)
                {
                    ns[v].Add(mean[v]); ratio[v].Add(mean[v] / mean[0]);
                    for (int c = 0; c < variants[v].Length; c++) copyRatio[v][c].Add(times[idx++] / mean[0]);
                }
            }
            for (int v = 0; v < variants.Length; v++)
            {
                ns[v].Sort(); ratio[v].Sort();
                foreach (var l in copyRatio[v]) l.Sort();
                string copies = string.Join(" ", copyRatio[v].Select(l => Q(l, 0.5).ToString("F3")));
                Console.WriteLine($"RESULT {encoding} {Names[v],-10} ns/name {Q(ns[v], 0.5):F3} ratio {Q(ratio[v], 0.5):F3} p25..p75 {Q(ratio[v], 0.25):F3}..{Q(ratio[v], 0.75):F3} min..max {ratio[v][0]:F3}..{ratio[v][rounds - 1]:F3} copies {copies}");
            }
        }

        static double Q(List<double> sorted, double q)
        {
            double pos = q * (sorted.Count - 1);
            int lo = (int)Math.Floor(pos), hi = (int)Math.Ceiling(pos);
            return sorted[lo] + (sorted[hi] - sorted[lo]) * (pos - lo);
        }
    }
}
