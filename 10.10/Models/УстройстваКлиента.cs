using System;
using System.Collections.Generic;

namespace App10.Models;

public partial class УстройстваКлиента
{
    public string СерийныйНомер { get; set; } = null!;

    public int КодКлиента { get; set; }

    public int КодМодели { get; set; }

    public int КодКатегории { get; set; }

    public virtual ICollection<Заявка> Заявкаs { get; set; } = new List<Заявка>();

    public virtual КатегорияУстройства КодКатегорииNavigation { get; set; } = null!;

    public virtual Пользователь КодКлиентаNavigation { get; set; } = null!;

    public virtual МодельУстрВа КодМоделиNavigation { get; set; } = null!;
}
