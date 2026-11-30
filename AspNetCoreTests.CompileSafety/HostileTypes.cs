// Global-namespace types whose names shadow the BCL / ASP.NET Core types used by the generated formatter.
// If the generated code binds any of these by simple name, this project fails to compile.
//
// NOT included (but would be the nastiest): Type, Encoding, Exception, Math, Array. The PRE-EXISTING generated JsonConverter and
// helper sources (JsonAttribute ctor params, InvalidJsonException, JsonStringBuilder, Encoding.UTF8 ...) already fail to
// compile in the presence of those, independent of the MVC formatters, so they cannot be tested in a [Json] assembly.
public class Task { }
public class List { }
public class Dictionary { }
public class ArrayPool { }
public class InputFormatterResult { }
public class HttpResponse { }
public class HttpContext { }
public class Encodings { }
public class Stream { }
public class Memory { }
public class Span { }
public class Convert { }
public class Activator { }
public class String2 { }
