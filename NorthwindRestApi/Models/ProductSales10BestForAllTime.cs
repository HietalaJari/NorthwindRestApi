using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace NorthwindRestApi.Models;

[Keyless]
public partial class ProductSales10BestForAllTime
{
    [Column("rowid")]
    public long Rowid { get; set; }

    [StringLength(40)]
    public string ProductName { get; set; } = null!;

    public int? ProductSales { get; set; }
}
