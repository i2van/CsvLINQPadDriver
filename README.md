# CsvLINQPadDriver for LINQPad

[![Latest build](https://github.com/i2van/CsvLINQPadDriver/workflows/build/badge.svg)](https://github.com/i2van/CsvLINQPadDriver/actions)
[![NuGet](https://img.shields.io/nuget/v/CsvLINQPadDriver)](https://www.nuget.org/packages/CsvLINQPadDriver)
[![Downloads](https://img.shields.io/nuget/dt/CsvLINQPadDriver)](https://www.nuget.org/packages/CsvLINQPadDriver)
[![License](https://img.shields.io/badge/license-MIT-yellow)](https://opensource.org/licenses/MIT)

## Table of Contents

* [Description](#description)
* [Website](#website)
* [Download](#download)
* [Example](#example)
* [Prerequisites](#prerequisites)
* [Installation](#installation)
  * [LINQPad](#linqpad)
    * [NuGet](#nuget)
    * [Manual](#manual)
  * [LINQPad 5](#linqpad-5)
* [Usage](#usage)
* [Configuration Options](#configuration-options)
  * [CSV Files](#csv-files)
  * [Format](#format)
  * [Memory](#memory)
  * [Generation](#generation)
  * [Relations](#relations)
  * [Misc](#misc)
* [Relations Detection](#relations-detection)
* [Performance](#performance)
* [Data Types](#data-types)
* [Generated Data Object](#generated-data-object)
  * [Methods](#methods)
    * [ToString](#tostring)
    * [GetHashCode](#gethashcode)
    * [Equals](#equals)
    * [Overloaded Operators](#overloaded-operators)
    * [Indexers](#indexers)
  * [Properties Access](#properties-access)
  * [Extension Methods](#extension-methods)
* [Known Issues](#known-issues)
* [Troubleshooting](#troubleshooting)
* [Authors](#authors)
* [Credits](#credits)
  * [Tools](#tools)
  * [Libraries](#libraries)
* [License](#license)

## Description

**CsvLINQPadDriver** is the LINQPad data context dynamic driver for querying [CSV](https://en.wikipedia.org/wiki/Comma-separated_values) files.

* You can query data in CSV files with LINQ, just like you would in a regular database. No need to write a custom data model, mappings, etc.
* The driver automatically generates new data types for every CSV file with corresponding properties and mappings for all the columns. Every column is a `string`; no data type detection is provided.
* Based on column and file names, possible relations between CSV tables are detected and generated.
* Single class generation allows you to join similar files and query over them. It might not work well for files with relations.

## Website

* [This project](https://github.com/i2van/CsvLINQPadDriver)
* [Original project](https://github.com/dobrou/CsvLINQPadDriver)

## Download

Latest [CsvLINQPadDriver.\*.lpx6/CsvLINQPadDriver.\*.lpx](https://github.com/i2van/CsvLINQPadDriver/releases) for LINQPad manual installation.

## Example

Let's have 2 CSV files:

`Authors.csv`

```text
Id,Name
1,Author 1
2,Author 2
3,Author 3
```

`Books.csv`

```text
Id,Title,AuthorId
11,Author 1 Book 1,1
12,Author 1 Book 2,1
21,Author 2 Book 1,2
```

**CsvLINQPadDriver** will generate a data context similar to the following (simplified) example if [relations](#relations) detection is enabled:

```csharp
public class CsvDataContext
{
    public CsvTableBase<RAuthor> Authors { get; private set; }
    public CsvTableBase<RBook> Books { get; private set; }
}

// record/class for LINQPad, class for LINQPad 5.
public sealed record RAuthor
{
    public string? Id { get; set; }
    public string? Name { get; set; }

    public IEnumerable<RBook>? Books { get; set; }
}

public sealed record RBook
{
    public string? Id { get; set; }
    public string? Title { get; set; }
    public string? AuthorId { get; set; }

    public IEnumerable<RAuthor>? Authors { get; set; }
}
```

And you can query data with LINQ like this:

```csharp
from book in Books
join author in Authors on book.AuthorId equals author.Id
select new { author.Name, book.Title }
```

## Prerequisites

* [LINQPad](https://www.linqpad.net): [.NET 11](https://dotnet.microsoft.com/download/dotnet/11.0)
* [LINQPad 5](https://www.linqpad.net/LINQPad5.aspx): [.NET Framework 4.8.1](https://dotnet.microsoft.com/en-us/download/dotnet-framework/net481)

## Installation

### LINQPad

#### NuGet

[![NuGet](https://img.shields.io/nuget/v/CsvLINQPadDriver)](https://www.nuget.org/packages/CsvLINQPadDriver)

* Open LINQPad.
* Click the `Add connection` link.
* Click the `View more drivers...` button.
* Click the `Show all drivers` radio button and type `CsvLINQPadDriver`.
* Install.

#### Manual

Get the latest [CsvLINQPadDriver.\*.lpx6](https://github.com/i2van/CsvLINQPadDriver/releases) file.

* Open LINQPad.
* Click the `Add connection` link.
* Click the `View more drivers...` button.
* Click the `Install driver from .LPX6 file...` button and select the downloaded `lpx6` file.

### LINQPad 5

Get the latest [CsvLINQPadDriver.\*.lpx](https://github.com/i2van/CsvLINQPadDriver/releases) file.

* Open LINQPad 5.
* Click the `Add connection` link.
* Click the `View more drivers...` button.
* Click the `Browse...` button and select the downloaded `lpx` file.

## Usage

A CSV files connection can be added to LINQPad the same way as any other connection.

* Click `Add connection`.
* Select `CSV Context Driver` and click `Next`.
* Enter CSV file names or drag and drop files (`Ctrl` adds files) from Explorer. Optionally configure other options.
* Query your data.

## Configuration Options

### CSV Files

* CSV files: list of CSV files and folders. Files and folders can be added via the file/folder dialogs, the context menu or hotkeys, by typing one file/folder per line or by drag and drop (`Ctrl` adds files; `Alt` toggles the `*` and `**` masks). Wildcards `?` and `*` are supported; `**.csv` searches in the folder and its sub-folders.
  * `c:\Books\Books?.csv`: files in the folder `c:\Books` (`Books.csv`, `Books1.csv`, etc.).
  * `c:\Books\*.csv`: all `*.csv` files in the folder `c:\Books`.
  * `c:\Books\**.csv`: all `*.csv` files in the folder `c:\Books` and its sub-folders.
* Order files by: file sort order. Affects the order of similar files.
* Fallback encoding: [encoding](https://docs.microsoft.com/en-us/windows/win32/intl/code-page-identifiers) to use if the file encoding could not be detected. `UTF-8` is used by default.
* Auto-detect file encodings: try to detect file encodings.
* Validate file paths: checks if file paths are valid.
* Ignore files with an invalid format: files with content which does not resemble CSV will be ignored.
* Do not lock files being read: allow other processes to modify files being read.

> [!NOTE]
> The driver does not track file changes.

### Format

* Separator: characters used to separate columns in files. Can be `,`, `\t`, etc. Auto-detected if empty.
* Use [CsvHelper](https://joshclose.github.io/CsvHelper) library separator auto-detection: use CsvHelper library separator auto-detection instead of the internal one.
* Ignore bad data: ignore malformed files.
* Ignore blank lines: do not process blank lines.
* Parsing mode:
  * Use [RFC 4180](https://datatracker.ietf.org/doc/html/rfc4180) format: if a field contains a `Separator` or `NewLine` character, it is wrapped in `Quote` characters. If a quoted field contains a `Quote` character, it is preceded by an `Escape` character.
  * Use escapes: if a field contains a `Separator`, `NewLine` or `Escape` character, it should be preceded by an `Escape` character.
  * Do not use quotes or escapes: ignore quoting and escape characters. This means a field cannot contain `Separator`, `Quote` or `NewLine` characters as they cannot be escaped.
* Escape: the character used to escape characters. `"` if empty.
* Quote: the character used to quote fields. `"` if empty.
* Skip leading rows: allow skipping the specified number of leading rows.
* Trim spaces: allow trimming spaces around fields and/or inside quotes around fields. Optionally trim the separator inside quotes too, e.g., `\t` for tab-separated files.
* Allow comments: allow single-line comments - lines starting with `#` (which is used by default) will be ignored.
* Header detection: detect or add a header with a specific column fallback name format if the header could not be detected.
  * Header detection approach: specify whether a header is present or not, or how to detect it by the symbols it consists of.
  * Header column fallback name format: define generated column names if there is no header.

### Memory

* Cache data in memory:
  * if checked: parsed rows are cached in memory. The cache survives multiple query runs, even when the query is changed. The cache is cleared as soon as LINQPad clears query data. **May significantly increase** memory usage.
  * if unchecked: disable the cache. Multiple enumerations of file content result in multiple reads and parsing of the file. Can be significantly slower for complex queries. **Significantly reduces** memory usage. Useful when reading very large files.
* Intern strings: intern strings. **May significantly reduce** memory consumption when CSV contains repeated values; **may significantly increase** memory usage otherwise.
  * Use [generation](#generation) string comparison: compare interned strings using generation string comparison. `Ordinal` is used by default.

### Generation

* Use [record](https://docs.microsoft.com/en-us/dotnet/csharp/whats-new/tutorials/records) type: generate records instead of classes (LINQPad 6+).
* Generate a single type for similar files: a single type will be generated for similar files, which allows you to join similar files and query over them. Relations support is limited.
  * Also show similar files non-grouped: show similar files non-grouped in addition to groups of similar files.
* Rename table:
  * if checked: the table name will be renamed according to the selected table name format.
  * if unchecked: the table name is the file name.
* String comparison: string comparison for the `Equals` and `GetHashCode` methods.

### Relations

* Detect relations: the driver will try to detect and generate relations between files.
  * Hide relations from `Dump()`: LINQPad will not show the content of relations when `Dump()`ed. This prevents loading too much data.

### Misc

* Debug info: show additional driver debug info, e.g. generated data context source, and enable logging.
* Remember this connection: the connection will be available on the next run.
* Contains production data: files contain production data.

## Relations Detection

There is no definition of relations between CSV files, but we can guess some relations from file and column names.
Relations between `fileName.columnName` pairs are detected in cases similar to the following examples:

```text
Books.AuthorId  <-> Authors.Id
Books.AuthorsId <-> Authors.Id
Books.AuthorId  <-> Authors.AuthorId
Books.Id        <-> Authors.BookId
```

## Performance

When executing a LINQ query for a CSV connection:

* Only files used in the query are loaded from disk.
* As soon as any record from a file is accessed, the whole file is loaded into memory.
* Relations are lazily evaluated and retrieved using cached lookup tables.

Don't expect performance comparable with that of a SQL server. But for reasonably sized CSV files, there should not be any problem.

## Data Types

Everything is a `string`. Because there is no data type info in CSV files, this is the best we can do - see conversion [extension methods](#extension-methods).

## Generated Data Object

The generated data object is a sealed mutable class or [record](https://docs.microsoft.com/en-us/dotnet/csharp/whats-new/tutorials/records) (LINQPad 6+). You can create a shallow copy of a record using a [with](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/operators/with-expression) expression.

### Methods

```csharp
string? ToString();

bool Equals(T? obj);
bool Equals(object? obj);

static bool operator == (T? obj1, T? obj2);
static bool operator != (T? obj1, T? obj2);

int GetHashCode();

string? this[int index] { get; set; }
string? this[string index] { get; set; }
```

#### ToString

```csharp
string? ToString();
```

Formats the object the way PowerShell [Format-List](https://docs.microsoft.com/en-us/powershell/module/microsoft.powershell.utility/format-list) does.

> [!NOTE]
> Relations do not participate.

#### GetHashCode

```csharp
int GetHashCode();
```

Returns the object's hash code.

> [!IMPORTANT]
> * The generated data object is mutable.
> * The hash code is not cached and is recalculated each time the method is called.
> * Each time the driver is reloaded, string hash codes will be [different](https://andrewlock.net/why-is-string-gethashcode-different-each-time-i-run-my-program-in-net-core/).

> [!NOTE]
> Depends on the string comparison driver setting. Relations do not participate.

#### Equals

```csharp
bool Equals(T? obj);
bool Equals(object? obj);
```

> [!NOTE]
> Depends on the string comparison driver setting. Relations do not participate.

#### Overloaded Operators

```csharp
static bool operator == (T? obj1, T? obj2);
static bool operator != (T? obj1, T? obj2);
```

> [!NOTE]
> Depends on the string comparison driver setting. Relations do not participate.

#### Indexers

```csharp
string? this[int index] { get; set; }
string? this[string index] { get; set; }
```

See [properties access](#properties-access) below.

> [!NOTE]
> Relations do not participate.

### Properties Access

* Generated data objects are mutable; however, saving changes is not supported.
* Generated data object properties can be accessed either by case-sensitive name or via an indexer.
* The index can be an integer (zero-based property index) or a string (case-sensitive property name). If there is no index, an `IndexOutOfRangeException` will be thrown.
* Relations cannot be accessed via indexers.

```csharp
var author = Authors.First();

// Property (preferable).
var name = author.Name;
author.Name = name;

// Integer indexer.
var name = author[0];
author[0] = name;

// String indexer.
var name = author["Name"];
author["Name"] = name;
```

The property index can be found by hovering over the property name in the connection pane or by using the code below:

```csharp
Authors.First()
    .GetType().GetProperties()
    .Where(p => !p.GetCustomAttributes().Any())
    .Select((p, i) => new { Index = i, p.Name })
```

### Extension Methods

* The driver provides extension methods for converting `string` (and `ReadOnlySpan<char>` for .NET Core/.NET) to `T?`.
* `CultureInfo.InvariantCulture` is used for `provider` by default.
* `null` is returned for `null` or empty input.
* `CsvLINQPadDriver.ConvertException` is thrown for non-`Safe` methods.
* **These methods are much (~3-5 times) slower than .NET methods due to a round trip to the driver.**

```csharp
public static class Styles
{
    public const NumberStyles Integer          =
        NumberStyles.Integer |
        NumberStyles.AllowThousands;

    public const NumberStyles Float            =
        NumberStyles.Float   |
        NumberStyles.AllowThousands;

    public const NumberStyles Decimal          =
        NumberStyles.Number;

    public const DateTimeStyles DateTimeOffset =
        DateTimeStyles.None;

    public const DateTimeStyles DateTime       =
        DateTimeStyles.None;

    public const DateTimeStyles UtcDateTime    =
        DateTimeStyles.AdjustToUniversal |
        DateTimeStyles.AssumeUniversal;

    public const TimeSpanStyles TimeSpan       =
        TimeSpanStyles.None;

    // .NET 6+
    public const DateTimeStyles DateOnly       =
        DateTimeStyles.None;

    // .NET 6+
    public const DateTimeStyles TimeOnly       =
        DateTimeStyles.None;
}

// Bool
bool? ToBool(
    NumberStyles style = Styles.Integer,
    IFormatProvider? provider = null);

bool? ToBoolSafe(
    NumberStyles style = Styles.Integer,
    IFormatProvider? provider = null);

// SByte
sbyte? ToSByte(
    NumberStyles style = Styles.Integer,
    IFormatProvider? provider = null);

sbyte? ToSByteSafe(
    NumberStyles style = Styles.Integer,
    IFormatProvider? provider = null);

// Byte
byte? ToByte(
    NumberStyles style = Styles.Integer,
    IFormatProvider? provider = null);

byte? ToByteSafe(
    NumberStyles style = Styles.Integer,
    IFormatProvider? provider = null);

// Short
short? ToShort(
    NumberStyles style = Styles.Integer,
    IFormatProvider? provider = null);

short? ToShortSafe(
    NumberStyles style = Styles.Integer,
    IFormatProvider? provider = null);

// UShort
ushort? ToUShort(
    NumberStyles style = Styles.Integer,
    IFormatProvider? provider = null);

ushort? ToUShortSafe(
    NumberStyles style = Styles.Integer,
    IFormatProvider? provider = null);

// Int
int? ToInt(
    NumberStyles style = Styles.Integer,
    IFormatProvider? provider = null);

int? ToIntSafe(
    NumberStyles style = Styles.Integer,
    IFormatProvider? provider = null);

// UInt
uint? ToUInt(
    NumberStyles style = Styles.Integer,
    IFormatProvider? provider = null);

uint? ToUIntSafe(
    NumberStyles style = Styles.Integer,
    IFormatProvider? provider = null);

// Long
long? ToLong(
    NumberStyles style = Styles.Integer,
    IFormatProvider? provider = null);

long? ToLongSafe(
    NumberStyles style = Styles.Integer,
    IFormatProvider? provider = null);

// ULong
ulong? ToULong(
    NumberStyles style = Styles.Integer,
    IFormatProvider? provider = null);

ulong? ToULongSafe(
    NumberStyles style = Styles.Integer,
    IFormatProvider? provider = null);

// NInt: .NET 5+
nint? ToNInt(
    NumberStyles style = Styles.Integer,
    IFormatProvider? provider = null);

nint? ToNIntSafe(
    NumberStyles style = Styles.Integer,
    IFormatProvider? provider = null);

// NUInt: .NET 5+
nuint? ToNUInt(
    NumberStyles style = Styles.Integer,
    IFormatProvider? provider = null);

nuint? ToNUIntSafe(
    NumberStyles style = Styles.Integer,
    IFormatProvider? provider = null);

// BigInteger
BigInteger? ToBigInteger(
    NumberStyles style = Styles.Integer,
    IFormatProvider? provider = null);

BigInteger? ToBigIntegerSafe(
    NumberStyles style = Styles.Integer,
    IFormatProvider? provider = null);

// Float
float? ToFloat(
    NumberStyles style = Styles.Float,
    IFormatProvider? provider = null);

float? ToFloatSafe(
    NumberStyles style = Styles.Float,
    IFormatProvider? provider = null);

// Double
double? ToDouble(
    NumberStyles style = Styles.Float,
    IFormatProvider? provider = null);

double? ToDoubleSafe(
    NumberStyles style = Styles.Float,
    IFormatProvider? provider = null);

// Decimal
decimal? ToDecimal(
    NumberStyles style = Styles.Decimal,
    IFormatProvider? provider = null);

decimal? ToDecimalSafe(
    NumberStyles style = Styles.Decimal,
    IFormatProvider? provider = null);

// Half: .NET 5+
Half? ToHalf(
    NumberStyles style = Styles.Float,
    IFormatProvider? provider = null);

Half? ToHalfSafe(
    NumberStyles style = Styles.Float,
    IFormatProvider? provider = null);

// Int128: .NET 7+
static Int128? ToInt128(
    NumberStyles style = Styles.Integer,
    IFormatProvider? provider = null);

static Int128? ToInt128Safe(
    NumberStyles style = Styles.Integer,
    IFormatProvider? provider = null);

// UInt128: .NET 7+
static UInt128? ToUInt128(
    NumberStyles style = Styles.Integer,
    IFormatProvider? provider = null);

static UInt128? ToUInt128Safe(
    NumberStyles style = Styles.Integer,
    IFormatProvider? provider = null);

// Complex
Complex? ToComplex(
    NumberStyles style = Styles.Float,
    IFormatProvider? provider = null);

Complex? ToComplexSafe(
    NumberStyles style = Styles.Float,
    IFormatProvider? provider = null);

// Guid
Guid? ToGuid();
Guid? ToGuidSafe();

Guid? ToGuid(string format);
Guid? ToGuidSafe(string format);

Guid? ToGuid(ReadOnlySpan<char> format);
Guid? ToGuidSafe(ReadOnlySpan<char> format);

Guid? ToGuid(string[] formats);
Guid? ToGuidSafe(string[] formats);

// DateTime
DateTime? ToDateTime(
    DateTimeStyles style = Styles.DateTime,
    IFormatProvider? provider = null);

DateTime? ToDateTimeSafe(
    DateTimeStyles style = Styles.DateTime,
    IFormatProvider? provider = null);

DateTime? ToDateTime(
    string format,
    DateTimeStyles style = Styles.DateTime,
    IFormatProvider? provider = null);

DateTime? ToDateTimeSafe(
    string format,
    DateTimeStyles style = Styles.DateTime,
    IFormatProvider? provider = null);

// .NET Core/.NET
DateTime? ToDateTime(
    ReadOnlySpan<char> format,
    DateTimeStyles style = Styles.DateTime,
    IFormatProvider? provider = null);

DateTime? ToDateTimeSafe(
    ReadOnlySpan<char> format,
    DateTimeStyles style = Styles.DateTime,
    IFormatProvider? provider = null);

DateTime? ToDateTime(
    string[] formats,
    DateTimeStyles style = Styles.DateTime,
    IFormatProvider? provider = null);

DateTime? ToDateTimeSafe(
    string[] formats,
    DateTimeStyles style = Styles.DateTime,
    IFormatProvider? provider = null);

DateTime? ToUtcDateTime(
    DateTimeStyles style = Styles.UtcDateTime,
    IFormatProvider? provider = null);

DateTime? ToUtcDateTimeSafe(
    DateTimeStyles style = Styles.UtcDateTime,
    IFormatProvider? provider = null);

DateTime? ToUtcDateTimeFromUnixTimeSeconds(
    NumberStyles style = Styles.Integer,
    IFormatProvider? provider = null);

DateTime? ToUtcDateTimeFromUnixTimeSecondsSafe(
    NumberStyles style = Styles.Integer,
    IFormatProvider? provider = null);

DateTime? ToUtcDateTimeFromUnixTimeMilliseconds(
    NumberStyles style = Styles.Integer,
    IFormatProvider? provider = null);

DateTime? ToUtcDateTimeFromUnixTimeMillisecondsSafe(
    NumberStyles style = Styles.Integer,
    IFormatProvider? provider = null);

// DateTimeOffset
DateTimeOffset? ToDateTimeOffset(
    DateTimeStyles style = Styles.DateTimeOffset,
    IFormatProvider? provider = null);

DateTimeOffset? ToDateTimeOffsetSafe(
    DateTimeStyles style = Styles.DateTimeOffset,
    IFormatProvider? provider = null);

DateTimeOffset? ToDateTimeOffset(
    string format,
    DateTimeStyles style = Styles.DateTimeOffset,
    IFormatProvider? provider = null);

DateTimeOffset? ToDateTimeOffsetSafe(
    string format,
    DateTimeStyles style = Styles.DateTimeOffset,
    IFormatProvider? provider = null);

// .NET Core/.NET
DateTimeOffset? ToDateTimeOffset(
    ReadOnlySpan<char> format,
    DateTimeStyles style = Styles.DateTimeOffset,
    IFormatProvider? provider = null);

DateTimeOffset? ToDateTimeOffsetSafe(
    ReadOnlySpan<char> format,
    DateTimeStyles style = Styles.DateTimeOffset,
    IFormatProvider? provider = null);

DateTimeOffset? ToDateTimeOffset(
    string[] formats,
    DateTimeStyles style = Styles.DateTimeOffset,
    IFormatProvider? provider = null);

DateTimeOffset? ToDateTimeOffsetSafe(
    string[] formats,
    DateTimeStyles style = Styles.DateTimeOffset,
    IFormatProvider? provider = null);

DateTimeOffset? ToDateTimeOffsetFromUnixTimeSeconds(
    NumberStyles style = Styles.Integer,
    IFormatProvider? provider = null);

DateTimeOffset? ToDateTimeOffsetFromUnixTimeSecondsSafe(
    NumberStyles style = Styles.Integer,
    IFormatProvider? provider = null);

DateTimeOffset? ToDateTimeOffsetFromUnixTimeMilliseconds(
    NumberStyles style = Styles.Integer,
    IFormatProvider? provider = null);

DateTimeOffset? ToDateTimeOffsetFromUnixTimeMillisecondsSafe(
    NumberStyles style = Styles.Integer,
    IFormatProvider? provider = null);

// TimeSpan
TimeSpan? ToTimeSpan(
    IFormatProvider? provider = null);

TimeSpan? ToTimeSpanSafe(
    IFormatProvider? provider = null);

TimeSpan? ToTimeSpan(
    string format,
    TimeSpanStyles style = Styles.TimeSpan,
    IFormatProvider? provider = null);

TimeSpan? ToTimeSpanSafe(
    string format,
    TimeSpanStyles style = Styles.TimeSpan,
    IFormatProvider? provider = null);

// .NET Core/.NET
TimeSpan? ToTimeSpan(
    ReadOnlySpan<char> format,
    TimeSpanStyles style = Styles.TimeSpan,
    IFormatProvider? provider = null);

TimeSpan? ToTimeSpanSafe(
    ReadOnlySpan<char> format,
    TimeSpanStyles style = Styles.TimeSpan,
    IFormatProvider? provider = null);

TimeSpan? ToTimeSpan(
    string[] formats,
    TimeSpanStyles style = Styles.TimeSpan,
    IFormatProvider? provider = null);

TimeSpan? ToTimeSpanSafe(
    string[] formats,
    TimeSpanStyles style = Styles.TimeSpan,
    IFormatProvider? provider = null);

// DateOnly: .NET 6+
DateOnly? ToDateOnly(
    DateTimeStyles style = Styles.DateOnly,
    IFormatProvider? provider = null);

DateOnly? ToDateOnlySafe(
    DateTimeStyles style = Styles.DateOnly,
    IFormatProvider? provider = null);

DateOnly? ToDateOnly(
    string format,
    DateTimeStyles style = Styles.DateOnly,
    IFormatProvider? provider = null);

DateOnly? ToDateOnlySafe(
    string format,
    DateTimeStyles style = Styles.DateOnly,
    IFormatProvider? provider = null);

// .NET Core/.NET
DateOnly? ToDateOnly(
    ReadOnlySpan<char> format,
    DateTimeStyles style = Styles.DateOnly,
    IFormatProvider? provider = null);

DateOnly? ToDateOnlySafe(
    ReadOnlySpan<char> format,
    DateTimeStyles style = Styles.DateOnly,
    IFormatProvider? provider = null);

DateOnly? ToDateOnly(
    string[] formats,
    DateTimeStyles style = Styles.DateOnly,
    IFormatProvider? provider = null);

DateOnly? ToDateOnlySafe(
    string[] formats,
    DateTimeStyles style = Styles.DateOnly,
    IFormatProvider? provider = null);

// TimeOnly: .NET 6+
TimeOnly? ToTimeOnly(
    DateTimeStyles style = Styles.TimeOnly,
    IFormatProvider? provider = null);

TimeOnly? ToTimeOnlySafe(
    DateTimeStyles style = Styles.TimeOnly,
    IFormatProvider? provider = null);

TimeOnly? ToTimeOnly(
    string format,
    DateTimeStyles style = Styles.TimeOnly,
    IFormatProvider? provider = null);

TimeOnly? ToTimeOnlySafe(
    string format,
    DateTimeStyles style = Styles.TimeOnly,
    IFormatProvider? provider = null);

// .NET Core/.NET
TimeOnly? ToTimeOnly(
    ReadOnlySpan<char> format,
    DateTimeStyles style = Styles.TimeOnly,
    IFormatProvider? provider = null);

TimeOnly? ToTimeOnlySafe(
    ReadOnlySpan<char> format,
    DateTimeStyles style = Styles.TimeOnly,
    IFormatProvider? provider = null);

TimeOnly? ToTimeOnly(
    string[] formats,
    DateTimeStyles style = Styles.TimeOnly,
    IFormatProvider? provider = null);

TimeOnly? ToTimeOnlySafe(
    string[] formats,
    DateTimeStyles style = Styles.TimeOnly,
    IFormatProvider? provider = null);
```

## Known Issues

* The default encoding for files without a BOM is UTF-8.
* Some strange Unicode characters in column names may cause errors in generated data context source code.
* Writing changed objects back to CSV is not directly supported; there is no `SubmitChanges()`. But you can use LINQPad's `Util.WriteCsv`.
* Relations detection does not work well when generating a single class for similar files. However, you can query over multiple related files.
* Relations detection with file sorting might produce broken source code when generating a single class for similar files.

## Troubleshooting

* In case of the `Cannot load type 'LINQPad.User.***' from cache` error, use **Close all connections** on the connection context menu.
* In case of the `BadDataException: You can ignore bad data by setting BadDataFound to null` error, check `Ignore bad data` in the [Format](#format) section.
* **CsvLINQPadDriver** writes the `CsvLINQPadDriver.txt` log file to the `%LOCALAPPDATA%\LINQPad\Logs` folder for [LINQPad 5](https://www.linqpad.net/LINQPad5.aspx) or to the corresponding `%LOCALAPPDATA%\LINQPad\Logs.*` [LINQPad](https://www.linqpad.net) folders. This file is never truncated.

## Authors

* [Martin Dobroucký](https://github.com/dobrou)
* [Ivan Ivon](https://github.com/i2van)

## Credits

### Tools

* [LINQPad](https://www.linqpad.net)
* [LINQPad 5](https://www.linqpad.net/LINQPad5.aspx)
* [LINQPad Command-Line and Scripting (LPRun)](https://www.linqpad.net/lprun.aspx)

### Libraries

* [AwesomeAssertions](https://github.com/AwesomeAssertions/AwesomeAssertions)
* [CsvHelper](https://github.com/JoshClose/CsvHelper)
* [Humanizer](https://github.com/Humanizr/Humanizer)
* [IsExternalInit](https://github.com/manuelroemer/IsExternalInit) (for LINQPad 5 only)
* [Microsoft.Bcl.HashCode](https://www.nuget.org/packages/Microsoft.Bcl.HashCode) (for LINQPad 5 only)
* [Moq](https://github.com/moq/moq4)
* [Nullable](https://github.com/manuelroemer/Nullable) (for LINQPad 5 only)
* [NUnit](https://github.com/nunit/nunit)
* [UnicodeCharsetDetector](https://github.com/i2van/UnicodeCharsetDetector)
* [UTF.Unknown](https://www.nuget.org/packages/UTF.Unknown)
* [Windows API Code Pack](https://github.com/samypr100/Windows-API-Code-Pack-1.1)
* [Windows API Code Pack Shell](https://github.com/samypr100/Windows-API-Code-Pack-1.1)

## License

* [LICENSE](https://github.com/i2van/CsvLINQPadDriver/blob/master/LICENSE) ([MIT](https://opensource.org/licenses/MIT))
