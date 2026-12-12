using System.ComponentModel;

namespace CsvLINQPadDriver;

public enum WhitespaceTrimOptions
{
    [Description("Around fields and inside quotes around fields")]
    All,

    [Description("Around fields")]
    Trim,

    [Description("Inside quotes around fields")]
    InsideQuotes,

    [Description("Around fields and inside quotes around fields, including the separator")]
    AllIncludingSeparator,

    [Description("Inside quotes around fields, including the separator")]
    InsideQuotesIncludingSeparator
}
