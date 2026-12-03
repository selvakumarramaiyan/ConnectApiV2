using System;
using System.Collections.Generic;
using System.Text;

namespace Connect.Application.DTOs.Common;

public sealed class DropdownItemDto
{
    public int Id { get; set; }

    public string Item { get; set; } = string.Empty;
}

