using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace NorthwindRestApi.Models;

[Keyless]
public partial class ProductsDailySale
{
    [Column("rowid")]
    public long? Rowid { get; set; }

    public DateOnly? OrderDate { get; set; }

    [StringLength(40)]
    public string ProductName { get; set; } = null!;

    public double? DailySales { get; set; }
}
