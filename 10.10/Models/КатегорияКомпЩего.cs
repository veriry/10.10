using System;
using System.Collections.Generic;

namespace App10.Models;

public partial class КатегорияКомпЩего
{
    public int Код { get; set; }

    public string Наименование { get; set; } = null!;

    public virtual ICollection<Комплектующее> Комплектующееs { get; set; } = new List<Комплектующее>();
}
