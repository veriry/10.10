using System;
using System.Collections.Generic;

namespace App10.Models;

public partial class ПроизводительУстрВа
{
    public int Код { get; set; }

    public string Наименование { get; set; } = null!;

    public virtual ICollection<МодельУстрВа> МодельУстрВаs { get; set; } = new List<МодельУстрВа>();
}
