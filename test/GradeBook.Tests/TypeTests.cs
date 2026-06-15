// Copyright (c) iXluda-Tech. All rights reserved.

namespace GradeBook.Tests;

public delegate string WriteLogDelegate(string message);

public class TypeTests
{
    [Fact]
    public void WriteLogDelegateTest()
    {
        WriteLogDelegate log = LogMessage;

        var result = log("Works");
        Assert.Equal("Works", result);
    }

    private string LogMessage(string message) => message;

    [Fact]
    public void StringsBehaveLikeValueTypes()
    {
        string x = "Scott";
        var upper = MakeUppercase(x);

        Assert.Equal("Scott", x);
        Assert.Equal("SCOTT", upper);
    }

    private string MakeUppercase(string x) => x.ToUpper();

    [Fact]
    public void ValueTypeIsAlwaysPassByValue()
    {
        var x = GetInt();

        Assert.Equal(3, x);

        SetInt(ref x);
        Assert.Equal(10, x);
    }

    private int GetInt() => 3;

    private void SetInt(ref int x) => x = 10;

    [Fact]
    public void CSharpCanPassByReference()
    {
        var book = GetBook("book");
        GetSetNameByRef(ref book, "New name");

        Assert.Equal("New name", book.Name);
    }

    private void GetSetNameByRef(ref InMemoryBook book, string newName)
    {
        book = new InMemoryBook(newName);
    }

    [Fact]
    public void CSharpIsPassByValueByDefault()
    {
        var book = GetBook("book");
        GetSetName(book, "New name");

        Assert.NotEqual("New name", book.Name);
    }

    private void GetSetName(InMemoryBook book, string newName)
    {
        book = new InMemoryBook(newName);
    }

    [Fact]
    public void CanChangeNameFromReference()
    {
        var book = GetBook("book");
        SetName(book, "New name");

        Assert.Equal("New name", book.Name);
    }

    private void SetName(InMemoryBook book, string newName)
    {
        book.Name = newName;
    }

    [Fact]
    public void GetBookReturnsDifferentObjects()
    {
        var book1 = GetBook("book1");
        var book2 = GetBook("book2");

        Assert.Equal("book1", book1.Name);
        Assert.Equal("book2", book2.Name);
        Assert.NotSame(book1, book2);
    }

    [Fact]
    public void TwoVariablesCanRefSameObjects()
    {
        var book1 = GetBook("book1");
        var book2 = book1;

        Assert.Same(book1, book2);
        Assert.True(ReferenceEquals(book1, book2));
    }

    private InMemoryBook GetBook(string name) => new(name);
}
