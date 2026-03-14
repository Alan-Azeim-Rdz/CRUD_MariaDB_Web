using System;
using System.Collections.Generic;

namespace CRUD_MariaDB_Web.Models;

public partial class Roysched
{
    public string TitleId { get; set; } = null!;

    public int? Lorange { get; set; }

    public int? Hirange { get; set; }

    public int? Royalty { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedAt { get; set; }

    public string? UpdatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public string? DeletedBy { get; set; }

    public DateTime? DeletedAt { get; set; }

    public bool? IsActive { get; set; }

    public virtual Title Title { get; set; } = null!;
}
