using System;
using System.Collections.Generic;

namespace App10.Models;

public partial class КатегорияУстройства
{
    public int Код { get; set; }

    public string Наименование { get; set; } = null!;

    public virtual ICollection<УстройстваКлиента> УстройстваКлиентаs { get; set; } = new List<УстройстваКлиента>();
}
