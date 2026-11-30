
using System;
using System.Text;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace JsonSrcGen
{
#nullable enable
    public class JsonConverter
    {
        [ThreadStatic]
        static JsonStringBuilder? Builder;

        [ThreadStatic]
        static JsonUtf8Builder? Utf8Builder;
        public ReadOnlySpan<char> ToJson(List<PairedLib.Rec> value)
        {

            var builder = Builder;
            if(builder == null)
            {
                builder = new JsonStringBuilder();
                Builder = builder;
            }
            builder.Clear();
            var list0 = value;
            if(list0 == null)
            {
                builder.Append("null");
            }
            else
            {
                builder.Append("[");
                for(int index = 0; index < value.Count-1; index++)
                {
                    if(list0[index] == null)
                    {
                        builder.Append("null");
                    }
                    else
                    {
                        ToJson(list0[index], builder);
                    }
                    builder.Append(",");
                }
                if(value.Count > 0)
                {
                    if(list0[value.Count-1] == null)
                    {
                        builder.Append("null");
                    }
                    else
                    {
                        ToJson(list0[value.Count-1], builder);
                    }
                }
                builder.Append("]");
            }
            return builder.AsSpan();
        }
        public ReadOnlySpan<byte> ToJsonUtf8(List<PairedLib.Rec> value)
        {

            var builder = Utf8Builder;
            if(builder == null)
            {
                builder = new JsonUtf8Builder();
                Utf8Builder = builder;
            }
            builder.Clear();
            var list1 = value;
            if(list1 == null)
            {
                builder.AppendUtf8Literal0();
            }
            else
            {
                builder.AppendUtf8Literal1();
                for(int index = 0; index < value.Count-1; index++)
                {
                    if(list1[index] == null)
                    {
                        builder.AppendUtf8Literal0();
                    }
                    else
                    {
                        ToJson(list1[index], builder);
                    }
                    builder.AppendUtf8Literal2();
                }
                if(value.Count > 0)
                {
                    if(list1[value.Count-1] == null)
                    {
                        builder.AppendUtf8Literal0();
                    }
                    else
                    {
                        ToJson(list1[value.Count-1], builder);
                    }
                }
                builder.AppendUtf8Literal3();
            }
            return builder.AsSpan();
        }
        public List<PairedLib.Rec?>? FromJson(List<PairedLib.Rec?>? value, ReadOnlySpan<char> json)
        {
            json = json.SkipWhitespaceTo('[', 'n', out char found0);
            if(found0 == 'n')
            {
                json = json.Slice(3);
                value = null;
            }
            else
            {
                if(value == null)
                {
                    value = new List<PairedLib.Rec?>();
                }
                else
                {
                    value.Clear();
                }
                while(true)
                {
                    if(json[0] == ']')
                    {
                        json = json.Slice(1);
                        break;
                    }
                    json = json.SkipWhitespace();
                    if(json[0] == 'n')
                    {
                        value.Add(null);
                        json = json.Slice(4);
                    }
                    else
                    {
                        var value2 = new PairedLib.Rec();
                        value.Add(value2);
                        json = FromJson(value2, json);
                    }
                    json = json.SkipWhitespace();
                    switch (json[0])
                    {
                        case ',':
                            json = json.Slice(1);
                            continue;
                        case ']':
                            json = json.Slice(1);
                            break;
                        default:
                            throw new InvalidJsonException($"Unexpected character while parsing list Expected ',' or ']' but got '{json[0]}'", json);
                    }
                    break;
                }
            }
            return value;
        }
        public List<PairedLib.Rec?>? FromJson(List<PairedLib.Rec?>? value, ReadOnlySpan<byte> json)
        {
            json = json.SkipWhitespaceTo('[', 'n', out char found3);
            if(found3 == 'n')
            {
                json = json.Slice(3);
                value = null;
            }
            else
            {
                if(value == null)
                {
                    value = new List<PairedLib.Rec?>();
                }
                else
                {
                    value.Clear();
                }
                while(true)
                {
                    if(json[0] == ']')
                    {
                        json = json.Slice(1);
                        break;
                    }
                    json = json.SkipWhitespace();
                    if(json[0] == 'n')
                    {
                        value.Add(null);
                        json = json.Slice(4);
                    }
                    else
                    {
                        var value5 = new PairedLib.Rec();
                        value.Add(value5);
                        json = FromJson(value5, json);
                    }
                    json = json.SkipWhitespace();
                    switch (json[0])
                    {
                        case (byte)',':
                            json = json.Slice(1);
                            continue;
                        case (byte)']':
                            json = json.Slice(1);
                            break;
                        default:
                            throw new InvalidJsonException($"Unexpected character while parsing list Expected ',' or ']' but got '{(byte)json[0]}'", Encoding.UTF8.GetString(json));
                    }
                    break;
                }
            }
            return value;
        }
        public ReadOnlySpan<char> ToJson(PairedLib.Rec value)
        {

            var builder = Builder;
            if(builder == null)
            {
                builder = new JsonStringBuilder();
                Builder = builder;
            }
            builder.Clear();
            ToJson(value, builder);
            return builder.AsSpan();
        }
        public void ToJson(PairedLib.Rec value, JsonStringBuilder builder)
        {
            builder.Append("{\"Amount\":");
            builder.Append(value.Amount);
            builder.Append(",\"Delta\":");
            builder.Append(value.Delta);
            builder.Append(",\"Id\":");
            builder.Append(value.Id);
            builder.Append(",\"Price\":");
            builder.Append(value.Price);
            builder.Append(",\"Ratio\":");
            builder.Append(value.Ratio);
            builder.Append(",\"Score\":");
            builder.Append(value.Score);
            builder.Append(",\"Tax\":");
            builder.Append(value.Tax);
            builder.Append(",\"Weight\":");
            builder.Append(value.Weight);
            builder.Append("}");
        }
        public ReadOnlySpan<byte> ToJsonUtf8(PairedLib.Rec value)
        {

            var builder = Utf8Builder;
            if(builder == null)
            {
                builder = new JsonUtf8Builder();
                Utf8Builder = builder;
            }
            builder.Clear();
            ToJson(value, builder);
            return builder.AsSpan();
        }
        public void ToJson(PairedLib.Rec value, JsonUtf8Builder builder)
        {
            builder.AppendUtf8Literal4();
            builder.Append(value.Amount);
            builder.AppendUtf8Literal5();
            builder.Append(value.Delta);
            builder.AppendUtf8Literal6();
            builder.Append(value.Id);
            builder.AppendUtf8Literal7();
            builder.Append(value.Price);
            builder.AppendUtf8Literal8();
            builder.Append(value.Ratio);
            builder.AppendUtf8Literal9();
            builder.Append(value.Score);
            builder.AppendUtf8Literal10();
            builder.Append(value.Tax);
            builder.AppendUtf8Literal11();
            builder.Append(value.Weight);
            builder.AppendUtf8Literal12();
        }
        public ReadOnlySpan<char> FromJson(PairedLib.Rec value, ReadOnlySpan<char> json)
        {
            json = json.SkipToOpenCurlyBracket();
            while(true)
            {
                int jsonIndex = 0;
                for (; jsonIndex < json.Length; jsonIndex++)
                {
                    switch (json[jsonIndex])
                    {
                        case '"':
                            jsonIndex++;
                            goto after;
                        case '}':
                            return json.Slice(jsonIndex + 1);
                        default:
                            continue;
                    }
                }
                throw new InvalidJsonException($"Unexpected character! expected '}}' or '\"' but got '{json[jsonIndex]}'", json);
                after:
                json = json.Slice(jsonIndex);
                var propertyName = json.ReadToQuote();
                json = json.Slice(propertyName.Length + 1);
                json = json.SkipToColon();
                switch(propertyName[0 % propertyName.Length] % 13)
                {
                    case 0:
                        if(!propertyName.EqualsString("Amount"))
                        {
                            json = json.SkipProperty();
                            break;
                        }
                        json = json.Read(out Decimal property6Value);
                        value.Amount = property6Value;
                        break;
                    case 2:
                        if(!propertyName.EqualsString("Price"))
                        {
                            json = json.SkipProperty();
                            break;
                        }
                        json = json.Read(out Double property7Value);
                        value.Price = property7Value;
                        break;
                    case 3:
                        if(!propertyName.EqualsString("Delta"))
                        {
                            json = json.SkipProperty();
                            break;
                        }
                        json = json.Read(out Double property8Value);
                        value.Delta = (Single)property8Value;
                        break;
                    case 4:
                        if(!propertyName.EqualsString("Ratio"))
                        {
                            json = json.SkipProperty();
                            break;
                        }
                        json = json.Read(out Double property9Value);
                        value.Ratio = property9Value;
                        break;
                    case 5:
                        if(!propertyName.EqualsString("Score"))
                        {
                            json = json.SkipProperty();
                            break;
                        }
                        json = json.Read(out Double property10Value);
                        value.Score = (Single)property10Value;
                        break;
                    case 6:
                        if(!propertyName.EqualsString("Tax"))
                        {
                            json = json.SkipProperty();
                            break;
                        }
                        json = json.Read(out Decimal property11Value);
                        value.Tax = property11Value;
                        break;
                    case 8:
                        if(!propertyName.EqualsString("Id"))
                        {
                            json = json.SkipProperty();
                            break;
                        }
                        json = json.Read(out Int32 property12Value);
                        value.Id = property12Value;
                        break;
                    case 9:
                        if(!propertyName.EqualsString("Weight"))
                        {
                            json = json.SkipProperty();
                            break;
                        }
                        json = json.Read(out Double property13Value);
                        value.Weight = property13Value;
                        break;
                    default:
                        json = json.SkipProperty();
                        break;
                }
            }
        }
        public ReadOnlySpan<byte> FromJson(PairedLib.Rec value, ReadOnlySpan<byte> json)
        {
            json = json.SkipToOpenCurlyBracket();
            while(true)
            {
                int jsonIndex = 0;
                for (; jsonIndex < json.Length; jsonIndex++)
                {
                    switch (json[jsonIndex])
                    {
                        case (byte)'"':
                            jsonIndex++;
                            goto after;
                        case (byte)'}':
                            return json.Slice(jsonIndex + 1);
                        default:
                            continue;
                    }
                }
                throw new InvalidJsonException($"Unexpected character! expected '}}' or '\"' but got '{(char)json[jsonIndex]}'", Encoding.UTF8.GetString(json));
                after:
                json = json.Slice(jsonIndex);
                var propertyName = json.ReadToQuote();
                json = json.Slice(propertyName.Length + 1);
                json = json.SkipToColon();
                switch(propertyName[0 % propertyName.Length] % 13)
                {
                    case 0:
                        if(!propertyName.MatchesUtf8Literal0())
                        {
                            json = json.SkipProperty();
                            break;
                        }
                        json = json.Read(out Decimal property14Value);
                        value.Amount = property14Value;
                        break;
                    case 2:
                        if(!propertyName.MatchesUtf8Literal1())
                        {
                            json = json.SkipProperty();
                            break;
                        }
                        json = json.Read(out Double property15Value);
                        value.Price = property15Value;
                        break;
                    case 3:
                        if(!propertyName.MatchesUtf8Literal2())
                        {
                            json = json.SkipProperty();
                            break;
                        }
                        json = json.Read(out Double property16Value);
                        value.Delta = (Single)property16Value;
                        break;
                    case 4:
                        if(!propertyName.MatchesUtf8Literal3())
                        {
                            json = json.SkipProperty();
                            break;
                        }
                        json = json.Read(out Double property17Value);
                        value.Ratio = property17Value;
                        break;
                    case 5:
                        if(!propertyName.MatchesUtf8Literal4())
                        {
                            json = json.SkipProperty();
                            break;
                        }
                        json = json.Read(out Double property18Value);
                        value.Score = (Single)property18Value;
                        break;
                    case 6:
                        if(!propertyName.MatchesUtf8Literal5())
                        {
                            json = json.SkipProperty();
                            break;
                        }
                        json = json.Read(out Decimal property19Value);
                        value.Tax = property19Value;
                        break;
                    case 8:
                        if(!propertyName.MatchesUtf8Literal6())
                        {
                            json = json.SkipProperty();
                            break;
                        }
                        json = json.Read(out Int32 property20Value);
                        value.Id = property20Value;
                        break;
                    case 9:
                        if(!propertyName.MatchesUtf8Literal7())
                        {
                            json = json.SkipProperty();
                            break;
                        }
                        json = json.Read(out Double property21Value);
                        value.Weight = property21Value;
                        break;
                    default:
                        json = json.SkipProperty();
                        break;
                }
            }
        }
    }
    internal static class JsonUtf8SpanMatchesExtensions
    {
        // Compares to Amount
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool MatchesUtf8Literal0(this ReadOnlySpan<byte> json)
        {
            if (json.Length != 6)
            {
                return false;
            }
            return json[0] == 65 && json[1] == 109 && json[2] == 111 && json[3] == 117 && json[4] == 110 && json[5] == 116;
        }
        // Compares to Price
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool MatchesUtf8Literal1(this ReadOnlySpan<byte> json)
        {
            if (json.Length != 5)
            {
                return false;
            }
            return json[0] == 80 && json[1] == 114 && json[2] == 105 && json[3] == 99 && json[4] == 101;
        }
        // Compares to Delta
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool MatchesUtf8Literal2(this ReadOnlySpan<byte> json)
        {
            if (json.Length != 5)
            {
                return false;
            }
            return json[0] == 68 && json[1] == 101 && json[2] == 108 && json[3] == 116 && json[4] == 97;
        }
        // Compares to Ratio
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool MatchesUtf8Literal3(this ReadOnlySpan<byte> json)
        {
            if (json.Length != 5)
            {
                return false;
            }
            return json[0] == 82 && json[1] == 97 && json[2] == 116 && json[3] == 105 && json[4] == 111;
        }
        // Compares to Score
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool MatchesUtf8Literal4(this ReadOnlySpan<byte> json)
        {
            if (json.Length != 5)
            {
                return false;
            }
            return json[0] == 83 && json[1] == 99 && json[2] == 111 && json[3] == 114 && json[4] == 101;
        }
        // Compares to Tax
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool MatchesUtf8Literal5(this ReadOnlySpan<byte> json)
        {
            if (json.Length != 3)
            {
                return false;
            }
            return json[0] == 84 && json[1] == 97 && json[2] == 120;
        }
        // Compares to Id
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool MatchesUtf8Literal6(this ReadOnlySpan<byte> json)
        {
            if (json.Length != 2)
            {
                return false;
            }
            return json[0] == 73 && json[1] == 100;
        }
        // Compares to Weight
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool MatchesUtf8Literal7(this ReadOnlySpan<byte> json)
        {
            if (json.Length != 6)
            {
                return false;
            }
            return json[0] == 87 && json[1] == 101 && json[2] == 105 && json[3] == 103 && json[4] == 104 && json[5] == 116;
        }
    }
    public partial class JsonUtf8Builder
    {
        // Copies UTF8 Literal for string null
        public IJsonBuilder AppendUtf8Literal0()
        {
            if (_index + 4 > _buffer.Length)
            {
                ResizeBuffer(4);
            }
            var span = _buffer.AsSpan(_index);
            { _ = span[3]; }
            span[0] = 110;
            span[1] = 117;
            span[2] = 108;
            span[3] = 108;
            _index += 4;
            return this;
        }
        // Copies UTF8 Literal for string [
        public IJsonBuilder AppendUtf8Literal1()
        {
            if (_index + 1 > _buffer.Length)
            {
                ResizeBuffer(1);
            }
            var span = _buffer.AsSpan(_index);
            { _ = span[0]; }
            span[0] = 91;
            _index += 1;
            return this;
        }
        // Copies UTF8 Literal for string ,
        public IJsonBuilder AppendUtf8Literal2()
        {
            if (_index + 1 > _buffer.Length)
            {
                ResizeBuffer(1);
            }
            var span = _buffer.AsSpan(_index);
            { _ = span[0]; }
            span[0] = 44;
            _index += 1;
            return this;
        }
        // Copies UTF8 Literal for string ]
        public IJsonBuilder AppendUtf8Literal3()
        {
            if (_index + 1 > _buffer.Length)
            {
                ResizeBuffer(1);
            }
            var span = _buffer.AsSpan(_index);
            { _ = span[0]; }
            span[0] = 93;
            _index += 1;
            return this;
        }
        // Copies UTF8 Literal for string {"Amount":
        public IJsonBuilder AppendUtf8Literal4()
        {
            if (_index + 10 > _buffer.Length)
            {
                ResizeBuffer(10);
            }
            var span = _buffer.AsSpan(_index);
            { _ = span[9]; }
            span[0] = 123;
            span[1] = 34;
            span[2] = 65;
            span[3] = 109;
            span[4] = 111;
            span[5] = 117;
            span[6] = 110;
            span[7] = 116;
            span[8] = 34;
            span[9] = 58;
            _index += 10;
            return this;
        }
        // Copies UTF8 Literal for string ,"Delta":
        public IJsonBuilder AppendUtf8Literal5()
        {
            if (_index + 9 > _buffer.Length)
            {
                ResizeBuffer(9);
            }
            var span = _buffer.AsSpan(_index);
            { _ = span[8]; }
            span[0] = 44;
            span[1] = 34;
            span[2] = 68;
            span[3] = 101;
            span[4] = 108;
            span[5] = 116;
            span[6] = 97;
            span[7] = 34;
            span[8] = 58;
            _index += 9;
            return this;
        }
        // Copies UTF8 Literal for string ,"Id":
        public IJsonBuilder AppendUtf8Literal6()
        {
            if (_index + 6 > _buffer.Length)
            {
                ResizeBuffer(6);
            }
            var span = _buffer.AsSpan(_index);
            { _ = span[5]; }
            span[0] = 44;
            span[1] = 34;
            span[2] = 73;
            span[3] = 100;
            span[4] = 34;
            span[5] = 58;
            _index += 6;
            return this;
        }
        // Copies UTF8 Literal for string ,"Price":
        public IJsonBuilder AppendUtf8Literal7()
        {
            if (_index + 9 > _buffer.Length)
            {
                ResizeBuffer(9);
            }
            var span = _buffer.AsSpan(_index);
            { _ = span[8]; }
            span[0] = 44;
            span[1] = 34;
            span[2] = 80;
            span[3] = 114;
            span[4] = 105;
            span[5] = 99;
            span[6] = 101;
            span[7] = 34;
            span[8] = 58;
            _index += 9;
            return this;
        }
        // Copies UTF8 Literal for string ,"Ratio":
        public IJsonBuilder AppendUtf8Literal8()
        {
            if (_index + 9 > _buffer.Length)
            {
                ResizeBuffer(9);
            }
            var span = _buffer.AsSpan(_index);
            { _ = span[8]; }
            span[0] = 44;
            span[1] = 34;
            span[2] = 82;
            span[3] = 97;
            span[4] = 116;
            span[5] = 105;
            span[6] = 111;
            span[7] = 34;
            span[8] = 58;
            _index += 9;
            return this;
        }
        // Copies UTF8 Literal for string ,"Score":
        public IJsonBuilder AppendUtf8Literal9()
        {
            if (_index + 9 > _buffer.Length)
            {
                ResizeBuffer(9);
            }
            var span = _buffer.AsSpan(_index);
            { _ = span[8]; }
            span[0] = 44;
            span[1] = 34;
            span[2] = 83;
            span[3] = 99;
            span[4] = 111;
            span[5] = 114;
            span[6] = 101;
            span[7] = 34;
            span[8] = 58;
            _index += 9;
            return this;
        }
        // Copies UTF8 Literal for string ,"Tax":
        public IJsonBuilder AppendUtf8Literal10()
        {
            if (_index + 7 > _buffer.Length)
            {
                ResizeBuffer(7);
            }
            var span = _buffer.AsSpan(_index);
            { _ = span[6]; }
            span[0] = 44;
            span[1] = 34;
            span[2] = 84;
            span[3] = 97;
            span[4] = 120;
            span[5] = 34;
            span[6] = 58;
            _index += 7;
            return this;
        }
        // Copies UTF8 Literal for string ,"Weight":
        public IJsonBuilder AppendUtf8Literal11()
        {
            if (_index + 10 > _buffer.Length)
            {
                ResizeBuffer(10);
            }
            var span = _buffer.AsSpan(_index);
            { _ = span[9]; }
            span[0] = 44;
            span[1] = 34;
            span[2] = 87;
            span[3] = 101;
            span[4] = 105;
            span[5] = 103;
            span[6] = 104;
            span[7] = 116;
            span[8] = 34;
            span[9] = 58;
            _index += 10;
            return this;
        }
        // Copies UTF8 Literal for string }
        public IJsonBuilder AppendUtf8Literal12()
        {
            if (_index + 1 > _buffer.Length)
            {
                ResizeBuffer(1);
            }
            var span = _buffer.AsSpan(_index);
            { _ = span[0]; }
            span[0] = 125;
            _index += 1;
            return this;
        }
    }
}
#nullable restore
