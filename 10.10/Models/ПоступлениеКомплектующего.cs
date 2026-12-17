using System;
using System.Collections.Generic;

namespace App10.Models;

public partial class ПоступлениеКомплектующего
{
    public int Код { get; set; }

    public DateOnly ДатаПоступления { get; set; }

    public int КодКомплектующего { get; set; }

    public int Количество { get; set; }

    public virtual Комплектующее КодКомплектующегоNavigation { get; set; } = null!;
}
