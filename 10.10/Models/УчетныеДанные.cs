using System;
using System.Collections.Generic;

namespace App10.Models;

public partial class УчетныеДанные
{
    public int КодПользователя { get; set; }

    public string Логин { get; set; } = null!;

    public string Пароль { get; set; } = null!;

    public virtual Пользователь КодПользователяNavigation { get; set; } = null!;
}
