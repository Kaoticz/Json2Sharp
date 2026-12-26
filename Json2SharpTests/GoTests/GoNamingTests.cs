using Json2SharpLib;

namespace Json2SharpTests.GoTests;

public sealed class GoNamingTests
{
    [Theory]
    [InlineData("name", "Name")]
    [InlineData("foo_bar", "FooBar")]
    [InlineData("foo-bar baz", "FooBarBaz")]
    [InlineData("fooBar", "FooBar")]
    [InlineData("FOO_BAR", "FooBar")]
    [InlineData("type", "Type")]
    [InlineData("_id", "ID")]
    [InlineData("$ref", "Ref")]
    // Initialisms
    [InlineData("id", "ID")]
    [InlineData("userID", "UserID")]
    [InlineData("userId", "UserID")]
    [InlineData("user_id", "UserID")]
    [InlineData("USER_ID", "UserID")]
    [InlineData("userID2", "UserID2")]
    [InlineData("idToken", "IDToken")]
    [InlineData("IDToken", "IDToken")]
    [InlineData("htmlUrl", "HTMLURL")]
    [InlineData("HTTPServer", "HTTPServer")]
    [InlineData("HttpsUrl", "HTTPSURL")]
    [InlineData("XMLHttpRequest", "XMLHTTPRequest")]
    [InlineData("utf8Text", "UTF8Text")]
    [InlineData("v2API", "V2API")]
    // Only whole words are initialisms
    [InlineData("identity", "Identity")]
    [InlineData("userIdentity", "UserIdentity")]
    [InlineData("guide", "Guide")]
    [InlineData("userIDs", "UserIDs")]
    [InlineData("paid", "Paid")]
    // Names that would not be exported
    [InlineData("1st", "X1st")]
    [InlineData("2024", "X2024")]
    [InlineData("日本", "X日本")]
    [InlineData("ßa", "Xßa")]
    [InlineData("été", "Été")]
    [InlineData("имя", "Имя")]
    // Characters that are not valid in identifiers
    [InlineData("cafe\u0301", "Café")]
    [InlineData("a\u0323\u0302\u20ddb", "Ậb")]
    [InlineData("\u2160a", "A")]
    [InlineData("a\u203fb", "AB")]
    [InlineData("a🚀b", "AB")]
    [InlineData("x²y", "XY")]
    // Names without usable characters
    [InlineData("", "Field")]
    [InlineData("_", "Field")]
    [InlineData("-", "Field")]
    [InlineData("!!", "Field")]
    internal void FieldNameTest(string key, string expectedName)
        => Assert.Equal(expectedName, Assert.Single(GoTestUtils.GetFields(GoTestUtils.ParseKeys(key))).Name);

    [Theory]
    [InlineData("UserID,UserID2", "user_id", "userId")]
    [InlineData("UserID,UserID2,UserID3", "user_id", "UserID2", "userID")]
    [InlineData("Field,Field2,Field3", "", "field", "!!")]
    [InlineData("X1,X12", "1", "x1")]
    [InlineData("A,A2", "a", "A")]
    internal void FieldClashTest(string expectedNames, params string[] keys)
    {
        var names = GoTestUtils.GetFields(GoTestUtils.ParseKeys(keys)).Select(x => x.Name).ToArray();

        Assert.Distinct(names);
        Assert.Equal(expectedNames.Split(','), names);
    }

    [Theory]
    [InlineData("""{"api_url":{"x":1},"userID":[{"y":1}],"ids":{"1":{"z":1}}}""", "Root{APIURL:APIURL,UserID:[]UserIDItem,Ids:map[string]IdsItem} APIURL{X:int} UserIDItem{Y:int} IdsItem{Z:int}")]
    [InlineData("""{"1st":{"x":1},"日本":[{"y":1}]}""", "Root{X1st:X1st,X日本:[]X日本Item} X1st{X:int} X日本Item{Y:int}")]
    [InlineData("""{"!!":{"x":1},"??":[{"y":1}]}""", "Root{Field:Type,Field2:[]Item} Type{X:int} Item{Y:int}")]
    // Reserved words are not a problem for exported names
    [InlineData("""{"string":{"x":1},"time":{"y":1},"main":{"z":1}}""", "Root{String:String,Time:Time,Main:Main} String{X:int} Time{Y:int} Main{Z:int}")]
    // Clashes
    [InlineData("""{"root":{"x":1}}""", "Root{Root:RootRoot} RootRoot{X:int}")]
    [InlineData("""{"a":{"id":{"x":1}},"b":{"ID":{"y":1}}}""", "Root{A:A,B:B} A{ID:ID} ID{X:int} B{ID:BID} BID{Y:int}")]
    [InlineData("""{"user_id":{"x":1},"userId":{"y":1}}""", "Root{UserID:UserID,UserID2:RootUserID} UserID{X:int} RootUserID{Y:int}")]
    internal void TypeNameTest(string input, string expectedTypes)
        => Assert.Equal(expectedTypes, GoTestUtils.Summarize(GoTestUtils.Parse(input)));

    [Theory]
    [InlineData("root", "RootFoo")]
    [InlineData("_root", "X_rootFoo")]
    [InlineData("日本", "X日本Foo")]
    internal void PrefixIsExportedTest(string rootName, string expectedName)
    {
        // The root is used exactly as given, but the names based on it must still be exported.
        var output = GoTestUtils.Parse("""{"foo":{"x":1},"Foo":{"y":1}}""", objectName: rootName);

        Assert.Contains($"type {rootName} struct {{", output);
        Assert.Contains($"type {expectedName} struct {{", output);
    }

    [Theory]
    [InlineData("userId", "Root{A:userId,B:RootuserId} userId{X:int} RootuserId{Y:int}")]
    [InlineData("string", "Root{A:Rootstring,B:Rootstring2} Rootstring{X:int} Rootstring2{Y:int}")]
    [InlineData("1st", "Root{A:_1st,B:Root_1st} _1st{X:int} Root_1st{Y:int}")]
    [InlineData("", "Root{A:Type,B:RootType} Type{X:int} RootType{Y:int}")]
    internal void CustomHandlerTest(string handlerResult, string expectedTypes)
        => Assert.Equal(expectedTypes, GoTestUtils.Summarize(GoTestUtils.Parse("""{"a":{"x":1},"b":{"y":1}}""", new() { TypeNameHandler = _ => handlerResult })));

    [Fact]
    internal void AllReservedNamesTest()
    {
        string[] names =
        [
            "break", "case", "chan", "const", "continue", "default", "defer", "else", "fallthrough", "for", "func", "go", "goto", "if", "import",
            "interface", "map", "package", "range", "return", "select", "struct", "switch", "type", "var",
            "any", "bool", "byte", "comparable", "complex64", "complex128", "error", "float32", "float64", "int", "int8", "int16", "int32",
            "int64", "rune", "string", "uint", "uint8", "uint16", "uint32", "uint64", "uintptr", "true", "false", "iota", "nil", "append", "cap",
            "clear", "close", "complex", "copy", "delete", "imag", "len", "make", "max", "min", "new", "panic", "print", "println", "real",
            "recover", "_", "init", "main", "time", "uuid"
        ];

        Assert.All(names, x => Assert.False(Json2Sharp.GetLanguageRules(GoTestUtils.ToOptions()).IsValidTypeName(x)));
    }
}
