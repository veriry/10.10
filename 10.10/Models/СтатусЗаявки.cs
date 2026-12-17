using System;
using System.Collections.Generic;

namespace App10.Models;

public partial class СтатусЗаявки
{
    public int Код { get; set; }

    public string Наименование { get; set; } = null!;

    public virtual ICollection<Заявка> Заявкаs { get; set; } = new List<Заявка>();
}
