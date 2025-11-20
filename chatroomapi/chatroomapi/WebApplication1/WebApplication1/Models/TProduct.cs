using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class TProduct
{
    public int FProductId { get; set; }

    public string? FProductType { get; set; }

    public string? FProductCode { get; set; }

    public string? FName { get; set; }

    public string? FDescription { get; set; }

    public int? FPrice { get; set; }

    public DateTime? FReleaseAt { get; set; }

    public DateTime? FRetireAt { get; set; }

    public string? FImagesUrl { get; set; }

    public string? FIsActive { get; set; }
}
