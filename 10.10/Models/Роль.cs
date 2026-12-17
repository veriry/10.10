using System;
using System.Collections.Generic;

namespace App10.Models;

public partial class Роль
{
    public int Код { get; set; }

    public string Наименование { get; set; } = null!;

    public virtual ICollection<Пользователь> Пользовательs { get; set; } = new List<Пользователь>();
}
